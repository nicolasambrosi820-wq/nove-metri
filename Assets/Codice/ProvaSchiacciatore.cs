using UnityEngine;

namespace Nove
{
    // Interruttore solo per questa prova. Nessuna modifica alle risorse condivise.
    public static class ProvaSchiacciatore
    {
        public static bool Attiva = Application.isEditor;
#if UNITY_EDITOR
        const string Voce = "Nove Metri/Partita/Prova schiacciatore";
        [UnityEditor.MenuItem(Voce)]
        static void Cambia() => Attiva = !Attiva;
        [UnityEditor.MenuItem(Voce, true)]
        static bool Stato()
        {
            UnityEditor.Menu.SetChecked(Voce, Attiva);
            return true;
        }
#endif
        internal static Mesh Profilo(SkinnedMeshRenderer renderer, Mesh fonte)
        {
            if (!fonte || !fonte.isReadable) return null;
            var ossa = renderer.bones;
            var bind = fonte.bindposes;
            bool Centro(string nome, out Vector3 punto)
            {
                for (int i = 0; i < ossa.Length && i < bind.Length; i++)
                    if (ossa[i] && (ossa[i].name == nome || ossa[i].name == "Bip01 " + nome))
                    {
                        punto = bind[i].inverse.MultiplyPoint3x4(Vector3.zero);
                        return true;
                    }
                punto = default;
                return false;
            }
            if (!Centro("Pelvis", out var bacino) || !Centro("Neck", out var collo)
                || !Centro("L UpperArm", out var sx) || !Centro("R UpperArm", out var dx)) return null;
            var su = (collo-bacino).normalized;
            var lato = Vector3.ProjectOnPlane(sx-dx,su).normalized;
            var prof = Vector3.Cross(su,lato);
            float h = (collo-bacino).magnitude;
            if (h < 1e-5f || prof.sqrMagnitude < .9f) return null;
            var v = fonte.vertices;
            for (int i = 0; i < v.Length; i++)
            {
                Vector3 p = v[i]-bacino;
                float y = Vector3.Dot(p,su)/h, x = Vector3.Dot(p,lato), z = Vector3.Dot(p,prof);
                float fascia = 1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.32f,.54f,Mathf.Abs(x)/h));
                float torace = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.33f,.76f,y))
                             * Mathf.SmoothStep(1,0,Mathf.InverseLerp(.84f,1f,y));
                float vita = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.02f,.24f,y))
                           * Mathf.SmoothStep(1,0,Mathf.InverseLerp(.24f,.54f,y));
                v[i] += fascia * (lato*x*(.067f*torace-.055f*vita) + prof*z*(.035f*torace-.045f*vita));
            }
            var m = Object.Instantiate(fonte);
            m.name = fonte.name + "_laterale";
            m.vertices = v;
            m.RecalculateBounds();
            return m;
        }
    }
}
