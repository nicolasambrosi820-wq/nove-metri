// legge i movimenti professionali nati per questo scheletro e li scrive nel formato del gioco
using System.Collections.Generic; using System.IO; using System.Linq; using UnityEditor; using UnityEngine; using Nove;
public static class Cattura {
  public static void Vai() {
    Dati.Load(File.ReadAllBytes("Assets/Resources/dati.bytes")); var o = new BinaryWriter(File.Create("/home/claude/prova/rbanim.bin")); var L = Directory.GetFiles("Assets/Sorgenti/Anim", "*.fbx").OrderBy(x => x).ToList(); var mancanti = 0; o.Write(L.Count);
    foreach (var f in L) {
      var pf = AssetDatabase.LoadAssetAtPath<GameObject>(f); var cl = AssetDatabase.LoadAllAssetsAtPath(f).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__")).ToArray(); var nome = Path.GetFileNameWithoutExtension(f); if (cl.Length == 0) { mancanti++; o.Write(nome); o.Write(0); continue; }
      var c0 = cl[0]; var a = new Atleta(Resources.Load<GameObject>("Atleti/Corpo"), 1, false); a.go.transform.localScale = Vector3.one; var src = Object.Instantiate(pf); src.transform.position = Vector3.zero; var T = src.GetComponentsInChildren<Transform>().GroupBy(t => t.name.Replace("Bip01 ", "")).ToDictionary(g => g.Key, g => g.First()); int n = Mathf.FloorToInt(c0.length * 60) + 1; o.Write(nome); o.Write(n); var mp = a.Mappa();
      for (int i = 0; i < n; i++) { c0.SampleAnimation(src, i / 60f); foreach (var m in mp) { if (!T.TryGetValue(m.rb, out var t)) { o.Write(0f); o.Write(0f); o.Write(0f); o.Write(1f); continue; } var g = t.rotation * Quaternion.Inverse(m.q); o.Write(g.x); o.Write(-g.y); o.Write(-g.z); o.Write(g.w); } var p = T["Pelvis"].position; o.Write(-p.x); o.Write(p.y); o.Write(p.z); }
      if (nome == "m_idle_neutral_01" || nome == "m_run_neutral") Debug.Log($"NOVE {nome} clip={c0.name} dur={c0.length} pel={T["Pelvis"].position} testa={T["Head"].position} rot={src.transform.eulerAngles}"); Object.DestroyImmediate(src); Object.DestroyImmediate(a.go);
    } o.Close(); Debug.Log("NOVE catturati " + L.Count + " senza clip " + mancanti);
  }
}
