using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using B = UnityEngine.HumanBodyBones;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Nove.Prova
{
    // Banco per Play Mode. Il gioco continua a usare l'animatore originale.
    public sealed partial class BancoAnimazioni : MonoBehaviour
    {
        const string Modello = "Assets/Sorgenti/Sports_Male_02.fbx";
        readonly string[] nomi = { "Fermo", "Cammina", "Corre", "Partenza", "Arresto", "Svolta", "Passo DX", "Passo SX", "Transizioni", "Laterali" };
        public AnimationClip[] clip = new AnimationClip[10];
#if UNITY_EDITOR
        public static readonly string[] Codici = { "ID","FW","FR","START","STOP","TURN","DX","SX","TR1","SW" };

        public static AnimationClip Leggi(string id)
        {
            string path = "Assets/Sorgenti/Anim/Prova100STYLE/" + id + ".fbx";
            if (!System.IO.File.Exists(path)) return null;
            AnimationClip scelta = null;
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (asset is AnimationClip a && !a.name.StartsWith("__preview__") &&
                    a.isHumanMotion && a.length > .1f && (id == "ID" || a.hasRootCurves || a.hasMotionCurves)
                    && (!scelta || a.length > scelta.length)) scelta = a;
            }
            return scelta;
        }
#endif
        readonly List<Material> materiali = new List<Material>();
        readonly List<LineRenderer> ossa = new List<LineRenderer>();
        readonly List<Transform> estremi = new List<Transform>();
        readonly LineRenderer[] tracce = new LineRenderer[2];
        readonly Transform[] piedi = new Transform[2];
        readonly Camera[] camere = new Camera[3];
        Animator atleta;
        PlayableGraph grafo;
        AnimationClipPlayable lettore;
        Atleta vecchio;
        int vista, attiva = -1;
        float velocita = 1, tempo;
        bool pausa, passo, mostraOssa, mostraPiedi = true, classico;
        string stato = "Caricamento";
        Material bianco;
        Vector2 scroll;

        Material Colore(Color c, bool lit = false)
        {
            var m = new Material(Shader.Find(lit ? "Universal Render Pipeline/Lit" : "Universal Render Pipeline/Unlit"));
            m.color = c;
            materiali.Add(m);
            return m;
        }

        void Rettangolo(float x, float z, float w, float h, Material mat, float y = 0)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(g.GetComponent<Collider>());
            g.transform.position = new Vector3(x, y - .025f, z);
            g.transform.localScale = new Vector3(w, .05f, h);
            g.GetComponent<Renderer>().sharedMaterial = mat;
        }

        LineRenderer Linea(Material mat, float larghezza)
        {
            var r = new GameObject("Diagnostica").AddComponent<LineRenderer>();
            r.sharedMaterial = mat;
            r.widthMultiplier = larghezza;
            r.positionCount = 0;
            r.useWorldSpace = true;
            return r;
        }

        void Start()
        {
            bianco = Colore(Color.white);
            Rettangolo(0, 0, 28, 36, Colore(new Color(.05f,.23f,.27f)), -.008f);
            Rettangolo(0, 0, 9, 18, Colore(new Color(.73f,.39f,.21f)));
            foreach (float z in new float[] { -9,-3,0,3,9 }) Rettangolo(0,z,9,.05f,bianco,.001f);
            foreach (float x in new float[] { -4.5f,4.5f }) Rettangolo(x,0,.05f,18,bianco,.001f);
            var sole = new GameObject("Luce").AddComponent<Light>();
            sole.type = LightType.Directional;
            sole.intensity = 1.35f;
            sole.transform.rotation = Quaternion.Euler(48, -32, 0);
            for (int i = 0; i < 3; i++)
            {
                var c = camere[i] = new GameObject(new[] {"Laterale","Dietro","TV"}[i]).AddComponent<Camera>();
                c.enabled = i == 0;
                c.clearFlags = CameraClearFlags.SolidColor;
                c.backgroundColor = new Color(.05f,.08f,.13f);
                c.fieldOfView = 40;
                c.nearClipPlane = .05f;
            }
            tracce[0] = Linea(Colore(Color.cyan), .018f);
            tracce[1] = Linea(Colore(Color.yellow), .018f);
#if UNITY_EDITOR
            var modello = AssetDatabase.LoadAssetAtPath<GameObject>(Modello);
            if (!modello) { Errore("FBX mancante: " + Modello); return; }
            var go = Instantiate(modello);
            atleta = go.GetComponent<Animator>();
            if (!atleta) atleta = go.AddComponent<Animator>();
            if (!atleta.avatar) atleta.avatar = AssetDatabase.LoadAssetAtPath<Avatar>(Modello);
            if (!atleta.avatar || !atleta.avatar.isValid || !atleta.avatar.isHuman)
            { Errore("Avatar non valido. Rig > Configure su Sports_Male_02."); return; }
            atleta.applyRootMotion = true;
            atleta.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            atleta.Rebind();
            var tinta = Colore(new Color(.72f,.81f,.94f), true);
            foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                var m = r.sharedMaterials;
                for (int i = 0; i < m.Length; i++) m[i] = tinta;
                r.sharedMaterials = m;
                r.updateWhenOffscreen = true;
            }
            var elenco = new HashSet<Transform>();
            for (int i = 0; i < HumanTrait.BoneCount; i++)
            {
                var t = atleta.GetBoneTransform((B)i);
                if (t) elenco.Add(t);
                else if (HumanTrait.RequiredBone(i)) { Errore("Osso obbligatorio assente: " + (B)i); return; }
            }
            var verde = Colore(Color.green);
            foreach (var t in elenco)
            {
                var p = t.parent;
                while (p && !elenco.Contains(p)) p = p.parent;
                if (!p) continue;
                estremi.Add(p);
                estremi.Add(t);
                var linea = Linea(verde,.015f);
                linea.positionCount = 2;
                ossa.Add(linea);
            }
            piedi[0] = atleta.GetBoneTransform(B.LeftFoot);
            piedi[1] = atleta.GetBoneTransform(B.RightFoot);
            stato = "Avatar valido · " + elenco.Count + " ossa · controlla la T-pose in Rig > Configure";
            Debug.Log(stato);
            foreach (B osso in new[]{B.LeftUpperArm,B.RightUpperArm,B.LeftHand,B.RightHand,
                B.LeftLowerLeg,B.RightLowerLeg,B.LeftFoot,B.RightFoot,B.LeftToes,B.RightToes})
            {
                var t = atleta.GetBoneTransform(osso);
                Debug.Log(osso + " → " + (t ? t.name : "assente"));
            }
            foreach (var coppia in new[] { (B.LeftUpperArm,B.LeftHand), (B.RightUpperArm,B.RightHand) })
            {
                var asse = atleta.GetBoneTransform(coppia.Item2).position - atleta.GetBoneTransform(coppia.Item1).position;
                float gradi = Mathf.Abs(90 - Vector3.Angle(asse,Vector3.up));
                if (gradi > 8) Debug.LogWarning($"Posa iniziale {coppia.Item1}: braccio a {gradi:F1}° dall'orizzontale. Controlla la T-pose in Configure.");
            }
            if (attacchi == null || attacchi.Length == 0)
            {
                var manuale = Nove.AttaccoInCampo.Leggi();
                if (manuale)
                {
                    attacchi = new[] { new Ripresa { registrazione = manuale, passi = 4,
                        stacco = 84, colpo = 105, atterraggio = 126 } };
                    stato += " · attacco manuale di prova";
                }
            }
            esterno = Nove.AttaccoInCampo.Leggi("MuroEsterno");
            centrale = Nove.AttaccoInCampo.Leggi("MuroCentrale");
            attaccoManuale = Nove.AttaccoInCampo.Leggi();
            Array.Resize(ref clip,Codici.Length);
            for (int i = 0; i < Codici.Length; i++) clip[i] = Leggi(Codici[i]);
            Riparti(clip[0] ? 0 : -1);
#else
            Errore("Usa Play Mode nell’Editor.");
#endif
        }

        void Errore(string motivo)
        {
            stato = motivo;
            Debug.LogError(motivo);
            enabled = false;
        }

        // TR1 parte dal campione 3580. START e STOP coprono insieme 3840–3963.
        // La finestra contiene entrambi i gesti e tutti gli appoggi originali.
        const int Sequenza = 8, Primo = 3840 - 3580, Ultimo = 3963 - 3580;
        bool raccordo;
        float DurataProva => raccordo ? (Ultimo - Primo) / Corrente.frameRate : Corrente.length;

        AnimationClip esterno, centrale, attaccoManuale;
        readonly Animator[] muro = new Animator[2];
        bool conMuro, dietroMuro;
        bool MuroAttivo => InAttacco && conMuro && scelta.registrazione == attaccoManuale && esterno && centrale;

        // Un solo grafo, tre uscite. Anche pausa, frame singolo e replay restano sincronizzati.
        void CollegaMuro(int id, AnimationClip presa, float x, float z)
        {
            if (!muro[id])
            {
                var a = muro[id] = Instantiate(atleta);
                a.name = id == 0 ? "Esterno" : "Centrale";
                var tinta = Colore(new Color(.96f,.71f,.31f),true);
                foreach (var r in a.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    var m = r.sharedMaterials;
                    for (int i=0;i<m.Length;i++) m[i] = tinta;
                    r.sharedMaterials = m;
                }
            }
            var anim = muro[id];
            anim.gameObject.SetActive(true);
            anim.applyRootMotion = true;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            anim.Rebind();
            anim.transform.SetPositionAndRotation(new Vector3(x,0,z),Quaternion.identity);
            var lettura = AnimationClipPlayable.Create(grafo,presa);
            lettura.SetApplyFootIK(false);
            lettura.SetApplyPlayableIK(false);
            var uscita = AnimationPlayableOutput.Create(grafo,anim.name,anim);
            uscita.SetSourcePlayable(lettura);
        }

        void Riparti(int indice, bool provaRaccordo = false)
        {
            if (grafo.IsValid()) grafo.Destroy();
            foreach (var a in muro) if (a) a.gameObject.SetActive(false);
            attiva = indice;
            raccordo = provaRaccordo && !classico && indice == Sequenza;
            if (bersaglio) bersaglio.SetActive(InAttacco && mostraBersaglio);
            orologio = 0;
            misurato = false;
            esito = "";
            tempo = 0;
            passo = false;
            foreach (var r in tracce) r.positionCount = 0;
            atleta.gameObject.SetActive(!classico);
            if (vecchio != null) vecchio.go.SetActive(classico);
            if (classico)
            {
                if (vecchio == null)
                {
                    if (!Dati.Ready) Dati.Load(Resources.Load<TextAsset>("dati").bytes);
                    vecchio = new Atleta(Resources.Load<GameObject>("Atleti/Corpo"),1,false);
                    foreach (var r in vecchio.R) r.sharedMaterial = bianco;
                }
                vecchio.A.at = 0;
                vecchio.A.stance = "ready";
                Classico(0);
                return;
            }
            atleta.Rebind();
            // Solo reset esplicito tra prove indipendenti.
            bool postoQuattro = InAttacco && attaccoManuale && scelta.registrazione == attaccoManuale;
            // Solo la posizione iniziale. Gli appoggi e la curva sono nella clip.
            var partenza = postoQuattro ? new Vector3(4.79f,0,4.13f) : new Vector3(0,0,4);
            atleta.transform.SetPositionAndRotation(partenza,Quaternion.Euler(0,180,0));
            if (postoQuattro && bersaglio && mostraBersaglio)
                bersaglio.transform.position = new Vector3(3.4f,2.74f,.85f);
            if (indice < 0) return;
            grafo = PlayableGraph.Create("Prova singola");
            grafo.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            if (MuroAttivo)
            {
                // Inizio dei due percorsi, espresso rispetto alla rincorsa sul lato +Z.
                CollegaMuro(0,esterno,3.765f-1.262f,-.565f);
                CollegaMuro(1,centrale,2.925f-1.642f,-.59f);
            }
            var uscita = AnimationPlayableOutput.Create(grafo,"Atleta",atleta);
            lettore = AnimationClipPlayable.Create(grafo,Corrente);
            lettore.SetApplyFootIK(false);
            lettore.SetApplyPlayableIK(false);
            uscita.SetSourcePlayable(lettore);
            if (raccordo) lettore.SetTime((double)Primo / Corrente.frameRate);
            grafo.Play();
            grafo.Evaluate(0);
        }

        void Classico(float dt)
        {
            vecchio.A.Update(dt,0,4,Mathf.PI,0,null);
            vecchio.Applica();
        }

        void Update()
        {
            if (!atleta || (pausa && !passo)) return;
            float dt = passo ? (classico || attiva < 0 ? 1f/60 : 1f/Corrente.frameRate) : Time.unscaledDeltaTime * velocita;
            passo = false;
            if (classico) Classico(dt);
            else if (grafo.IsValid())
            {
                if (InAttacco) { AvanzaAttacco(dt); return; }
                dt = Mathf.Min(dt,DurataProva-tempo);
                if (dt <= 0) { pausa = true; return; }
                grafo.Evaluate(dt);
            }
            else return;
            tempo += dt;
            if (!classico && grafo.IsValid() && tempo >= DurataProva - .000001f) pausa = true;
        }

        void LateUpdate()
        {
            if (!atleta) return;
            var centro = classico ? new Vector3(0,0,4) : atleta.transform.position;
            var rot = classico ? Quaternion.Euler(0,180,0) : atleta.transform.rotation;
            var c = camere[vista];
            var mira = centro + Vector3.up * (InAttacco ? 1.8f : 1f);
            c.transform.position = vista == 2 ? new Vector3(8,6,11) :
                mira + rot * (vista == 0 ? Vector3.right : Vector3.back) * (InAttacco ? 6.5f : 4.5f);
            if (MuroAttivo)
            {
                mira = new Vector3(3.85f,1.56f,1.38f);
                if (vista == 0) c.transform.position = mira + Vector3.left * 8f;
                if (vista == 1) c.transform.position = new Vector3(3.85f,2.4f,dietroMuro ? -7 : 9);
            }
            c.transform.LookAt(mira);
            for (int i = 0; i < ossa.Count; i++)
            {
                var r = ossa[i];
                r.enabled = mostraOssa && !classico;
                if (!r.enabled) continue;
                for (int k = 0; k < 2; k++)
                {
                    var p = estremi[i*2+k].position;
                    r.SetPosition(k, Vector3.Lerp(p,c.transform.position,.16f));
                }
            }
            for (int i = 0; i < 2; i++)
            {
                var r = tracce[i];
                r.enabled = mostraPiedi;
                var p = classico ? vecchio.Pos(i == 0 ? "foot_l" : "foot_r") : piedi[i].position;
                p.y = .012f;
                int n = r.positionCount;
                if (n >= 4096 || (n > 0 && (r.GetPosition(n-1)-p).sqrMagnitude < .000001f)) continue;
                r.positionCount = n+1;
                r.SetPosition(n,p);
            }
        }

        void OnGUI()
        {
            float s = Mathf.Clamp(Screen.width/1050f,.68f,1.4f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(s,s,1));
            GUILayout.BeginArea(new Rect(8,8,265,Mathf.Min(485,Screen.height/s-16)),GUI.skin.box);
            scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label("NOVE METRI   /   PROVA   " + tempo.ToString("F3") + " s");
            GUILayout.Label(classico ? "Animatore originale · ready" : stato);
            if (!classico && attiva >= 0) GUILayout.Label((InAttacco ? "Schiacciata" : raccordo ? "Partenza → arresto" : nomi[attiva]) + (MuroAttivo ? " · muro a due" : " · prova singola"));
            if (GUILayout.Button(classico ? "Torna a Humanoid" : "Confronta fermo originale"))
            { classico = !classico; Riparti(classico || !clip[0] ? -1 : 0); }
            if (!classico && attaccoManuale)
            {
                if (esterno && centrale)
                {
                    bool richiesta = GUILayout.Toggle(conMuro,"Muro a due con la schiacciata");
                    if (richiesta != conMuro)
                    {
                        conMuro = richiesta;
                        if (InAttacco) Riparti(attiva);
                    }
                    if (conMuro) dietroMuro = GUILayout.Toggle(dietroMuro,"Vista Dietro dal lato del muro");
                }
                else GUILayout.Label("Muro non disponibile · controllare i due FBX");
            }
            PannelloAttacco();
            GUI.enabled = !classico && clip.Length > Sequenza && clip[Sequenza]
                && clip[Sequenza].isHumanMotion && Mathf.RoundToInt(clip[Sequenza].length
                    * clip[Sequenza].frameRate) == 747;
            if (GUILayout.Button("Partenza → arresto")) { pausa = false; Riparti(Sequenza,true); }
            GUI.enabled = true;
            int v = GUILayout.Toolbar(vista,new[]{"Lato","Dietro","TV"});
            if (v != vista) { camere[vista].enabled = false; camere[v].enabled = true; vista = v; }
            for (int i = 0; i < nomi.Length; i++)
            {
                if (i%2 == 0) GUILayout.BeginHorizontal();
                GUI.enabled = !classico && i < clip.Length && clip[i] && clip[i].isHumanMotion;
                if (GUILayout.Button(nomi[i],GUILayout.Width(108))) { pausa = false; Riparti(i); }
                GUI.enabled = true;
                if (i%2 == 1) GUILayout.EndHorizontal();
            }
            GUILayout.BeginHorizontal();
            foreach (float x in new[]{1f,.5f,.25f})
                if (GUILayout.Button((velocita == x ? "• " : "") + x + "x")) velocita = x;
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(pausa ? "Riprendi" : "Pausa")) pausa = !pausa;
            if (GUILayout.Button("+1 frame")) { pausa = true; passo = true; }
            if (GUILayout.Button("Reset")) Riparti(attiva,raccordo);
            GUILayout.EndHorizontal();
            mostraOssa = GUILayout.Toggle(mostraOssa,"Scheletro Humanoid");
            mostraPiedi = GUILayout.Toggle(mostraPiedi,"Tracce SX ciano / DX giallo");
            if (!classico && attiva < 0) GUILayout.Label("Posa iniziale · grigio = clip assente");
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        void OnDestroy()
        {
            if (grafo.IsValid()) grafo.Destroy();
            foreach (var a in muro) if (a) Destroy(a.gameObject);
            foreach (var m in materiali) Destroy(m);
        }
    }
}
