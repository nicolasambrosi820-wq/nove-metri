using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using B = UnityEngine.HumanBodyBones;
using Obj = UnityEngine.Object;

namespace Nove
{
    // Prova dedicata. Si campiona una volta la root motion Humanoid, poi si usa
    // lo stesso buffer per i passi logici a 120 Hz e per il rendering.
    internal sealed class AttaccoInCampo
    {
        const int Ultimo = 165, Tocco = 105;
        public readonly Giocatore giocatore;
        readonly Transform[] ossa;
        readonly Vector3[,] pos;
        readonly Quaternion[,] rot;
        readonly int bacino, piedeS, piedeD;
        readonly Vector3 origine;
        readonly float inizio;

        internal static bool Valida(AnimationClip clip) =>
            clip && clip.isHumanMotion && !clip.isLooping &&
            (clip.hasRootCurves || clip.hasMotionCurves) &&
            Mathf.Abs(clip.frameRate-60)<.01f && Mathf.Abs(clip.length-2.75f)<.001f;

#if UNITY_EDITOR
        internal static AnimationClip Leggi(string nome = "QuattroPassi")
        {
            foreach (var obj in UnityEditor.AssetDatabase.LoadAllAssetsAtPath("Assets/Prova/Attacchi/" + nome + ".fbx"))
                if (obj is AnimationClip a && !a.name.StartsWith("__preview__") && Valida(a)) return a;
            return null;
        }

        public static AttaccoInCampo Prepara(Partita m, Atleta atleta)
        {
            var modello = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Sorgenti/Sports_Male_02.fbx");
            var clip = Leggi();
            if (!modello || !clip) throw new InvalidOperationException("Controlla import Humanoid e root motion di QuattroPassi.");
            var g = Obj.Instantiate(modello);
            var grafo = PlayableGraph.Create("Calibrazione attacco");
            try
            {
                foreach (var r in g.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
                var a = g.GetComponent<Animator>();
                if (!a || !a.avatar || !a.avatar.isHuman || !a.avatar.isValid)
                    throw new InvalidOperationException("Avatar Sports_Male_02 non valido.");
                a.applyRootMotion = true;
                a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                a.Rebind();
                g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0,180,0));
                grafo.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                var play = AnimationClipPlayable.Create(grafo,clip);
                play.SetApplyFootIK(false);
                play.SetApplyPlayableIK(false);
                var output = AnimationPlayableOutput.Create(grafo,"Schiacciata",a);
                output.SetSourcePlayable(play);
                grafo.Play();
                return new AttaccoInCampo(m,atleta,a,grafo);
            }
            finally
            {
                if (grafo.IsValid()) grafo.Destroy();
                Obj.Destroy(g);
            }
        }
#endif
        AttaccoInCampo(Partita m, Atleta atleta, Animator originale, PlayableGraph grafo)
        {
            giocatore = m.team[0].P[1];
            inizio = m.t;
            var sorgenti = new Dictionary<string,Transform>();
            foreach (var t in originale.GetComponentsInChildren<Transform>(true))
                sorgenti[t.name.Replace("Bip01 ","")] = t;
            var src = new List<Transform>();
            var dst = new List<Transform>();
            var nomi = new List<string>();
            // Solo la catena corporea comune alle due versioni di Rocketbox.
            foreach (var t in atleta.go.GetComponentsInChildren<Transform>(true))
            {
                string nome = t.name.Replace("Bip01 ","");
                if (!sorgenti.TryGetValue(nome,out Transform s)) continue;
                if (nome != "Pelvis" && nome != "Spine" && nome != "Spine1" &&
                    nome != "Spine2" && nome != "Neck" && nome != "Head" &&
                    !nome.StartsWith("L ") && !nome.StartsWith("R ")) continue;
                src.Add(s); dst.Add(t); nomi.Add(nome);
            }
            ossa = dst.ToArray();
            uscitaP = new Vector3[ossa.Length]; uscitaQ = new Quaternion[ossa.Length];
            bacino = nomi.IndexOf("Pelvis");
            piedeS = nomi.IndexOf("L Toe0");
            piedeD = nomi.IndexOf("R Toe0");
            int polso = nomi.IndexOf("R Hand"), dito = nomi.IndexOf("R Finger2");
            if (bacino < 0 || piedeS < 0 || piedeD < 0 || polso < 0 || dito < 0 ||
                src[polso] != originale.GetBoneTransform(B.RightHand))
                throw new InvalidOperationException("Mappatura Rocketbox incompleta.");
            pos = new Vector3[Ultimo+1,ossa.Length];
            rot = new Quaternion[Ultimo+1,ossa.Length];
            float scala = Atleta.K * giocatore.s;
            float superficie = float.PositiveInfinity;
            Vector3 contatto = Vector3.zero;
            for (int i=0;i<=Ultimo;i++)
            {
                grafo.Evaluate(i == 0 ? 0f : 1f/60);
                for (int k=0;k<ossa.Length;k++)
                {
                    pos[i,k] = src[k].position * scala;
                    rot[i,k] = src[k].rotation;
                }
                if (i == Tocco)
                {
                    // Prima tangenza per una sfera che arriva dalla rete (+Z).
                    var tmp = new Mesh();
                    try
                    {
                        // Il centro del palmo è sul segmento fra polso e base del medio.
                        contatto = Vector3.Lerp(pos[i,polso],pos[i,dito],.68f);
                        foreach (var r in originale.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                        {
                            if (!r.sharedMesh) continue;
                            r.BakeMesh(tmp);
                            foreach (var vertice in tmp.vertices)
                            {
                                Vector3 d = r.transform.TransformPoint(vertice)*scala - contatto;
                                float resto = Partita.R*Partita.R-d.x*d.x-d.y*d.y;
                                if (resto >= 0 && Mathf.Abs(d.z)<.13f)
                                    superficie = Mathf.Min(superficie,d.z-Mathf.Sqrt(resto));
                            }
                        }
                    }
                    finally { Obj.Destroy(tmp); }
                }
            }
            // L'alzata di laboratorio è costruita sul punto di contatto, mai in partita libera.
            if (float.IsInfinity(superficie) || Mathf.Abs(superficie+Partita.R) > .05f)
                throw new InvalidOperationException("La superficie della mano non è calibrabile.");
            Vector3 palla = new Vector3(3.4f,contatto.y,.85f);
            origine = palla - Vector3.forward*superficie - contatto;
            Vector3 via = origine + pos[0,bacino];
            if (via.z - (origine+pos[Tocco,bacino]).z < 1.8f ||
                via.x <= 4.5f || via.x >= 6f || via.x <= (origine+pos[Tocco,bacino]).x || via.y < .45f || via.y > 1.4f)
                throw new InvalidOperationException("Direzione, scala o spostamento della clip incompatibili.");
            m.AlzataAlta(-via.x,via.z,-palla.x,palla.y,palla.z);
        }

        Vector3 LeggiPos(int osso,float t)
        {
            float f = Mathf.Clamp((t-inizio)*60,0,Ultimo);
            int i = Mathf.Min(Ultimo-1,(int)f);
            return origine+Vector3.Lerp(pos[i,osso],pos[i+1,osso],f-i);
        }

        public Vector3 Piede(int lato,float t) => LeggiPos(lato==0?piedeS:piedeD,t);
        public bool Concluso(float t) => t-inizio >= Ultimo/60f;

        public void Restituisci(float t)
        {
            var q = LeggiPos(bacino,t);
            var p = giocatore;
            p.cx = p.x = -q.x;
            p.cz = p.z = q.z;
            p.cyaw = p.yaw = Mathf.PI;
        }

        public void Disegna(float t)
        {
            float f = Mathf.Clamp((t-inizio)*60,0,Ultimo);
            int i = Mathf.Min(Ultimo-1,(int)f);
            float peso = Mathf.SmoothStep(1,0,Mathf.InverseLerp(150,Ultimo,f));
            // Salva prima la posa di uscita. Spostare un genitore cambia i figli.
            if (peso < 1)
                for (int k=0;k<ossa.Length;k++)
                {
                    uscitaP[k] = ossa[k].position;
                    uscitaQ[k] = ossa[k].rotation;
                }
            for (int k=0;k<ossa.Length;k++)
            {
                Vector3 p = LeggiPos(k,t);
                Quaternion q = Quaternion.Slerp(rot[i,k],rot[i+1,k],f-i);
                if (peso < 1)
                {
                    p = Vector3.Lerp(uscitaP[k],p,peso);
                    q = Quaternion.Slerp(uscitaQ[k],q,peso);
                }
                ossa[k].SetPositionAndRotation(p,q);
            }
        }
        readonly Vector3[] uscitaP;
        readonly Quaternion[] uscitaQ;
    }
}
