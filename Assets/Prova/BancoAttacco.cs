using System;
using UnityEngine;
using UnityEngine.Playables;
using B = UnityEngine.HumanBodyBones;

namespace Nove.Prova
{
    public sealed partial class BancoAnimazioni
    {
        [Serializable]
        public class Ripresa
        {
            public AnimationClip registrazione;
            [Range(1,4)] public int passi = 4;
            public int stacco, colpo, atterraggio;
            public bool mancina;
            [Tooltip("Punto di contatto misurato nello spazio locale della mano")]
            public Vector3 palmoLocale;
            public bool palmoCalibrato;
        }

        public Ripresa[] attacchi = Array.Empty<Ripresa>();
        public float secondiAlTocco = 2.5f;
        [Tooltip("Centro palla in coordinate Partita. Marcatore statico di prova.")]
        public Vector3 centroPalla;
        public bool mostraBersaglio;
        PianoAttacco piano;
        Ripresa scelta;
        GameObject bersaglio;
        double orologio;
        bool misurato;
        string esito = "";
        bool InAttacco => !classico && attiva == nomi.Length;
        AnimationClip Corrente => InAttacco ? scelta.registrazione : clip[attiva];

        void PannelloAttacco()
        {
            if (classico || !atleta) return;
            if (attacchi == null || attacchi.Length == 0)
            {
                GUILayout.Label("Schiacciata · manca la ripresa");
                return;
            }
            if (GUILayout.Button("Schiacciata completa"))
            {
                PianoAttacco candidato = default;
                for (int i = 0; i < attacchi.Length; i++)
                {
                    var r = attacchi[i];
                    var a = r?.registrazione;
                    if (!a || !a.isHumanMotion || a.isLooping || !(a.hasMotionCurves || a.hasRootCurves)) continue;
                    PianoAttacco.Considera(ref candidato,i,r.passi,0,secondiAlTocco,
                        a.frameRate,a.length,r.stacco,r.colpo,r.atterraggio);
                }
                if (candidato.Passi == 0) esito = "Nessuna ripresa intera compatibile";
                else
                {
                    piano = candidato;
                    scelta = attacchi[piano.Indice];
                    if (mostraBersaglio)
                    {
                        if (!bersaglio)
                        {
                            bersaglio = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                            bersaglio.name = "Centro palla al tocco";
                            Destroy(bersaglio.GetComponent<Collider>());
                            bersaglio.GetComponent<Renderer>().sharedMaterial = Colore(Color.yellow);
                            bersaglio.transform.localScale = Vector3.one * .21f;
                        }
                        bersaglio.transform.position = new Vector3(-centroPalla.x,centroPalla.y,centroPalla.z);
                    }
                    pausa = false;
                    Riparti(nomi.Length);
                }
            }
            if (InAttacco)
                GUILayout.Label($"{piano.Passi} passi · via {piano.Inizio:F3} s · tocco {piano.Tocco:F3} s");
            if (esito.Length > 0) GUILayout.Label(esito);
        }

        // Il grafo parte dal campione zero. Si divide il passo che attraversa il tocco
        // per misurare la mano prima di consumare il tempo rimanente.
        void AvanzaAttacco(double dt)
        {
            double fine = Math.Min(piano.Fine, orologio + dt);
            double da = Math.Max(orologio,piano.Inizio);
            if (!misurato && fine >= piano.Tocco)
            {
                grafo.Evaluate((float)(piano.Tocco - da));
                da = piano.Tocco;
                misurato = true;
                esito = "Tocco campionato · palmo o palla da calibrare";
                if (scelta.palmoCalibrato && bersaglio && bersaglio.activeSelf)
                {
                    var mano = atleta.GetBoneTransform(scelta.mancina ? B.LeftHand : B.RightHand);
                    float scarto = Vector3.Distance(mano.TransformPoint(scelta.palmoLocale),
                        bersaglio.transform.position) - .105f;
                    string verifica = piano.ConsenteIK(piano.Tocco,Math.Abs(scarto))
                        ? "entro 5 cm" : "cambia ripresa o partenza";
                    esito = $"Scarto radiale {scarto * 100:F1} cm · {verifica}";
                }
            }
            if (fine > da) grafo.Evaluate((float)(fine - da));
            orologio = fine;
            tempo = (float)fine;
            if (fine >= piano.Fine) pausa = true;
        }
    }
}
