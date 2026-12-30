// lo scambio di riferimento rifatto nel gioco: serve solo a misurare quanto i movimenti somigliano a quelli veri
using System.Linq; using static System.MathF; namespace Nove {
public static class AzioneVera {
  static Club Cl(string c, string s, params string[] k) => new Club { citta = c, sigla = s, forza = 80, casa = k, fuori = k };
  public static readonly Club Bianchi = Cl("Bianchi", "BIA", "#ffffff", "#eef1f4", "#1b2a4d", "#111827", "#141f3c"), Blu = Cl("Azzurri", "AZZ", "#1d3f86", "#17336d", "#e8c53a", "#e8c53a", "#152a58");
  static readonly int[] TA = { 0, 2, 3, 0, 2, 0, 3 }, TB = { 3, 6, 0, 2, 3, 6, 2 };
  public static Mondo Crea(UnityEngine.Camera cam) {
    var RA = Squadre.Rosa(Bianchi); var RB = Squadre.Rosa(Blu); int[] na = { 11, 17, 24, 20, 1, 8, 22 }, nb = { 6, 16, 26, 12, 5, 15, 7 }; for (int i = 0; i < 7; i++) { RA[i].num = na[i]; RB[i].num = nb[i]; RA[i].mancino = RB[i].mancino = false; RA[i].testa = TA[i]; RB[i].testa = TB[i]; }
    var reg = new Registro(UnityEngine.Resources.Load<UnityEngine.TextAsset>("scambio").text); reg.Riprese(UnityEngine.Resources.Load<UnityEngine.TextAsset>("scambio_mov").bytes);
    Mondo.LiberoK = new[] { new Colori { a = Mondo.Hx("#c4222f"), a2 = Mondo.Hx("#a31c28"), b = Mondo.Hx("#c4222f"), n = UnityEngine.Color.white, s = Mondo.Hx("#c4222f"), scritta = "BIA" }, new Colori { a = Mondo.Hx("#d3c79a"), a2 = Mondo.Hx("#c2b484"), b = Mondo.Hx("#d3c79a"), n = Mondo.Hx("#1d2c52"), s = Mondo.Hx("#d3c79a"), scritta = "AZZ" } };
    var w = new Mondo(Bianchi, Blu, new Opz { squadre = new[] { RA, RB }, nomi = new[] { "BIA", "AZZ" }, punti = 25, set = 1 }, cam, true); Mondo.LiberoK = null; w.m.Rivivi(reg); foreach (var a in w.attori) if (a.p != null) { a.a.A.first = true; if (reg.mov.TryGetValue(a.p, out var r)) a.a.Scala(r.S, false); } return w;
  }
}
}
