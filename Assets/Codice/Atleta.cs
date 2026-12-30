// Collega l'animatore allo scheletro dell'atleta: ossa vere, dita, sguardo.
using System.Collections.Generic; using UnityEngine;
namespace Nove {
public class Atleta {
  public const float K = 1.09f; public readonly Animatore A; public readonly GameObject go; public SkinnedMeshRenderer[] R; public readonly Muscoli M;
  struct Osso { public Transform t; public int i; public Quaternion q; public bool terza; public int i1; public Vector3 local; } readonly List<Osso> ossa = new List<Osso>(); readonly Dictionary<string, Transform> T = new Dictionary<string, Transform>(); Transform eyeL, eyeR, jaw; Quaternion eL0, eR0; float blink = 2, bk;
  static readonly string[] F = { "thumb", "index", "middle", "ring", "pinky" };
  static Vector3 C(float x, float y, float z) => new Vector3(-x, y, z); public static Quaternion Cq(float[] q, int i) => new Quaternion(q[i], -q[i + 1], -q[i + 2], q[i + 3]);
  static Vector3 Off(string a) { int i = Dati.B[a] * 3; return C(Dati.Off[i], Dati.Off[i + 1], Dati.Off[i + 2]); }
  internal readonly DitaPartita dita;
  public Atleta(GameObject prefab, float scala, bool mancino) : this(prefab, scala, mancino, false) {}
  internal Atleta(GameObject prefab, float scala, bool mancino, bool prova) {
    A = new Animatore(scala, mancino); go = Object.Instantiate(prefab); go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); go.transform.localScale = Vector3.one; foreach (var t in go.GetComponentsInChildren<Transform>()) T[t.name.Replace("Bip01 ", "")] = t; R = go.GetComponentsInChildren<SkinnedMeshRenderer>(); foreach (var r in R) { r.updateWhenOffscreen = true; r.quality = SkinQuality.Bone4; }
    void Add(string mine, string rb, Quaternion al) { var t = T[rb]; ossa.Add(new Osso { t = t, i = Dati.B[mine], q = al * t.rotation }); }
    Quaternion Dir(string rb, string child, string myChild) => Quaternion.FromToRotation(T[child].position - T[rb].position, Off(myChild)); var id = Quaternion.identity;
    Add("pelvis", "Pelvis", id); Add("spine_01", "Spine", id); Add("spine_02", "Spine1", id); Add("spine_03", "Spine2", id); Add("neck_01", "Neck", id); Add("head", "Head", id);
    foreach (var s in new[] { "l", "r" }) { string S = s == "l" ? "L " : "R "; Add("clavicle_" + s, S + "Clavicle", id); Add("upperarm_" + s, S + "UpperArm", Dir(S + "UpperArm", S + "Forearm", "lowerarm_" + s)); Add("lowerarm_" + s, S + "Forearm", Dir(S + "Forearm", S + "Hand", "hand_" + s)); Add("thigh_" + s, S + "Thigh", Dir(S + "Thigh", S + "Calf", "calf_" + s)); Add("calf_" + s, S + "Calf", Dir(S + "Calf", S + "Foot", "foot_" + s)); Add("foot_" + s, S + "Foot", id); Add("ball_" + s, S + "Toe0", id);
      Quaternion Fr(Vector3 d, Vector3 i, Vector3 p) => Quaternion.LookRotation(d, Vector3.Cross(d, i - p)); var h = T[S + "Hand"].position; var ha = Fr(Off("middle_01_" + s), Off("index_01_" + s), Off("pinky_01_" + s)) * Quaternion.Inverse(Fr(T[S + "Finger2"].position - h, T[S + "Finger1"].position - h, T[S + "Finger4"].position - h)); Add("hand_" + s, S + "Hand", ha);
      for (int f = 0; f < 5; f++) { string b = S + "Finger" + f; var al = Quaternion.FromToRotation(ha * (T[b + "1"].position - T[b].position), Off(F[f] + "_02_" + s)) * ha; Add(F[f] + "_01_" + s, b, al); Add(F[f] + "_02_" + s, b + "1", al); var t3 = T[b + "2"]; ossa.Add(new Osso { t = t3, i = Dati.B[F[f] + "_02_" + s], i1 = Dati.B[F[f] + "_01_" + s], terza = true, q = al * t3.rotation, local = T[b + "1"].InverseTransformPoint(t3.position) }); } }
    if (prova) dita = new DitaPartita(T);
    T.TryGetValue("LEye", out eyeL); T.TryGetValue("REye", out eyeR); if (eyeL) { eL0 = eyeL.localRotation; eR0 = eyeR.localRotation; } if (prefab.name == "Corpo") M = new Muscoli(go, R); go.transform.localScale = Vector3.one * (K * scala);
  }
  public IEnumerable<(string rb, int i, Quaternion q)> Mappa() { var L = new (string, int, Quaternion)[Dati.NB]; foreach (var o in ossa) if (!o.terza && o.i < Dati.NB) L[o.i] = (o.t.name.Replace("Bip01 ", ""), o.i, o.q); return L; }
  public void Scala(float s, bool mancino) { A.s = s; A.mir = mancino; go.transform.localScale = Vector3.one * (K * s); }
  // come Applica, ma spostato e girato (arbitro sul seggiolone)
  public void ApplicaA(Vector3 o, float yaw) { var P = A.P; var G = A.G; var q = Quaternion.Euler(0, yaw, 0); for (int n = 0; n < ossa.Count; n++) { var b = ossa[n]; int i = b.i * 3; if (b.terza) { var g2 = Cq(G, b.i * 4); b.t.rotation = q * (g2 * (Quaternion.Inverse(Cq(G, b.i1 * 4)) * g2)) * b.q; } else b.t.SetPositionAndRotation(o + q * C(P[i], P[i + 1], P[i + 2]), q * Cq(G, b.i * 4) * b.q); } }
  public Vector3 Pos(string b) { int i = Dati.B[b] * 3; return C(A.P[i], A.P[i + 1], A.P[i + 2]); }
  public float Colpo;
  public void Applica() { var P = A.P; var G = A.G; for (int n = 0; n < ossa.Count; n++) { var o = ossa[n]; int i = o.i * 3; if (o.terza) { var g2 = Cq(G, o.i * 4); var g = g2 * (Quaternion.Inverse(Cq(G, o.i1 * 4)) * g2); o.t.rotation = g * o.q; } else o.t.SetPositionAndRotation(C(P[i], P[i + 1], P[i + 2]), Cq(G, o.i * 4) * o.q); } if (M != null) { bool volo = Mathf.Min(P[Dati.B["foot_l"] * 3 + 1], P[Dati.B["foot_r"] * 3 + 1]) > .22f; M.Applica(volo, Colpo); } }
}
}
