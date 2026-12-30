using System.Collections.Generic;
using UnityEngine;

namespace Nove
{
    // Prova su un solo schiacciatore. Il polso rimane sotto il controllo di Atleta.
    // Parametri delle pose manuali del prototipo, misurati rispetto al tocco a 60 Hz.
    internal sealed class DitaPartita
    {
        readonly Transform[] ossa = new Transform[30];
        readonly Vector3[] riposo = new Vector3[30];
        readonly Vector3[] direzioni = new Vector3[30];
        readonly Quaternion[] orientamenti = new Quaternion[30];
        readonly Transform[] mani = new Transform[2];
        readonly Vector3[] avanti = new Vector3[2], indice = new Vector3[2], palmo = new Vector3[2];
        readonly bool valida;
        float peso;
        string gesto;
        float tc;
        bool specchio;

        public DitaPartita(Dictionary<string, Transform> scheletro)
        {
            for (int j = 0; j < 2; j++)
            {
                string lato = j == 0 ? "L " : "R ";
                Transform mano = mani[j] = scheletro[lato + "Hand"];
                Vector3 f = (scheletro[lato+"Finger2"].position - mano.position).normalized;
                Vector3 r = scheletro[lato+"Finger1"].position - scheletro[lato+"Finger4"].position;
                Vector3 u = Vector3.ProjectOnPlane(r, f).normalized;
                if (f.sqrMagnitude < .9f || u.sqrMagnitude < .9f) return;
                Vector3 n = Vector3.Cross(f, u);
                // Il pollice sporge dal lato palmare. Evita ipotesi sugli assi dell'FBX.
                if (Vector3.Dot(n, scheletro[lato+"Finger0"].position - mano.position) < 0) n = -n;
                avanti[j] = mano.InverseTransformDirection(f);
                indice[j] = mano.InverseTransformDirection(u);
                palmo[j] = mano.InverseTransformDirection(n);
                for (int d = 0; d < 5; d++)
                {
                    string nome = lato + "Finger" + d;
                    Transform a = scheletro[nome], b = scheletro[nome+"1"], c = scheletro[nome+"2"];
                    for (int p = 0; p < 3; p++)
                    {
                        int k = j*15+d*3+p;
                        Transform t = ossa[k] = p == 0 ? a : p == 1 ? b : c;
                        riposo[k] = t.localPosition;
                        direzioni[k] = mano.InverseTransformDirection((p == 0 ? b.position-a.position : c.position-b.position).normalized);
                        orientamenti[k] = Quaternion.Inverse(mano.rotation) * t.rotation;
                    }
                }
            }
            valida = true;
        }

        static float Finestra(float f, float a, float b, float c, float d) =>
            Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a,b,f)) * Mathf.SmoothStep(1, 0, Mathf.InverseLerp(c,d,f));

        public void Applica(Azione azione, float tempo, float dt, bool mancino)
        {
            if (!valida) return;
            string tipo = azione?.n;
            bool attiva = tipo == "bump" || tipo == "dig" || tipo == "set" || tipo == "jset"
                       || tipo == "block" || tipo == "spike" || tipo == "serve" || tipo == "dive";
            if (attiva)
            {
                gesto = tipo;
                tc = azione.tc;
                specchio = mancino;
            }
            peso = Mathf.MoveTowards(peso, attiva ? 1f : 0f, Mathf.Max(0, dt)*10f);
            if (peso <= 0) return;
            float f = (tempo-tc)*60;
            for (int j = 0; j < 2; j++)
            {
                bool dx = (j == 1) != specchio;
                float apertura = .28f, curva = 21f, presa = 0, w;
                switch (gesto)
                {
                    case "dig":
                    case "bump":
                        float t = f + (gesto == "dig" ? 61 : 60);
                        w = Finestra(t,14,39,77,101);
                        presa = Finestra(t,37,49,78,99);
                        apertura += .64f*w-.88f*presa;
                        curva += (dx ? 61 : 81)*presa-16*w;
                        break;
                    case "set":
                    case "jset":
                        w = Finestra(f,-50,-20,21,44);
                        apertura += .69f*w;
                        curva += 12*Finestra(f,-15,-2,0,7)-16*w;
                        break;
                    case "block":
                        w = Finestra(f,-63,-24,15,42);
                        apertura += .72f*w;
                        curva -= 18*w;
                        break;
                    case "dive":
                        w = Finestra(f,-34,-10,34,62);
                        apertura += .55f*w;
                        curva -= 17*w;
                        break;
                    default:
                        w = dx ? Finestra(f,-37,-12,5,27) : Finestra(f,-36,-20,-9,7);
                        apertura += .67f*w;
                        curva -= 18*w;
                        if (dx) curva += 15*Finestra(f,-1,6,8,22);
                        break;
                }
                for (int d = 0; d < 5; d++)
                {
                    float gradi = d == 0 ? 12 + 33*apertura : (d == 1 ? 15 : d == 2 ? -1 : d == 3 ? -15 : -31)*apertura;
                    if (d == 0 && (gesto == "dig" || gesto == "bump")) gradi = 36-37*presa;
                    float a = gradi*Mathf.Deg2Rad;
                    Vector3 piano = avanti[j]*Mathf.Cos(a) + indice[j]*Mathf.Sin(a);
                    for (int p = 0; p < 3; p++)
                    {
                        int k = j*15+d*3+p;
                        float angolo = curva*(p == 0 ? .67f : p == 1 ? 1.52f : 2.1f);
                        if (d == 0) angolo = gesto == "dig" || gesto == "bump" ? 18-5*presa : 14+.45f*curva;
                        float rad = angolo*Mathf.Deg2Rad;
                        Vector3 dir = piano*Mathf.Cos(rad) + palmo[j]*Mathf.Sin(rad);
                        Quaternion q = mani[j].rotation * Quaternion.FromToRotation(direzioni[k],dir) * orientamenti[k];
                        Transform osso = ossa[k];
                        osso.localPosition = Vector3.Lerp(osso.localPosition,riposo[k],peso);
                        osso.rotation = Quaternion.Slerp(osso.rotation,q,peso);
                    }
                }
            }
        }
    }
}
