// Mette in scena la partita: atleti, pallone, telecamere, segnali a terra. Si puo' far avanzare a mano anche dall'editor.
using System.Collections.Generic; using System.Linq; using UnityEngine; using UnityEngine.Rendering; using UnityEngine.Rendering.Universal;
namespace Nove {
public class Mondo {
  public class Panchina { public Attore a; public float x, z, yaw, vx, vz, tx, tz, casaX, casaZ, casaY, quando; public int fa; public bool palla; public float[] tr = new float[9]; public int side; }
  public readonly Panchina[] panca = new Panchina[2]; public class Attore { public Giocatore p; public Atleta a; public Scheda vista; public float aria, prec, blink; public int stile; public string posa; public int lato5 = -1; }
  public readonly List<Panchina> ragazzi = new List<Panchina>(); readonly List<Vector2> tuffi = new List<Vector2>(); float tPalla = -1, pX, pY, pZ, mano2, hx, hy, hz; string modoP = "";
  public readonly Partita m; public readonly Arena arena; public readonly List<Attore> attori = new List<Attore>(); public readonly Camera cam; public readonly GameObject palla; readonly Colori[] kit = new Colori[2], kitL = new Colori[2]; readonly Club[] club; Material mPalla, mCerchio, mCaduta, mCaduta2, mMira, mOmbra; GameObject gCerchio, gCaduta, gCaduta2, gMira, gOmbra, gFreccia; LineRenderer arco; TrailRenderer scia; Material mScia; public Atleta arbitro;
  public float ora, lerp, extra, scossa, rallenta, fermo; float acc, ts = 1, eroeT; public Giocatore eroe; float eroeS = 1; string modo = "main"; bool taglio = true; Vector3 cp, ct; float fov = 50; public bool demo; public System.Action<Evento> suEvento; Vector3 sqN = Vector3.up; float sqA, sqV, sqT0; Vector3 sqPV; float spin; readonly bool gioca = Application.isPlaying; public float altezzaUI;
  public static Color Hx(string s) { ColorUtility.TryParseHtmlString(s, out var c); return c; } static Vector3 C(float x, float y, float z) => new Vector3(-x, y, z); static float Cl(float v, float a, float b) => Mathf.Clamp(v, a, b); static float L(float a, float b, float t) => a + (b - a) * t;
  static Colori K(string[] c, string scritta) => new Colori { a = Hx(c[0]), a2 = Hx(c[1]), b = Hx(c[2]), n = Hx(c[3]), s = Hx(c[4]), scritta = scritta };
  static float Dis(string x, string y) { Color a = Hx(x), b = Hx(y); return Mathf.Sqrt((a.r - b.r) * (a.r - b.r) + (a.g - b.g) * (a.g - b.g) + (a.b - b.b) * (a.b - b.b)); }
  public static Colori[] LiberoK; static Colori Libero(Colori k) { bool chiara = k.a.grayscale > .5f; Color a = chiara ? Hx("#14171f") : Hx("#f2f3f5"); return new Colori { a = a, a2 = chiara ? Hx("#2a303c") : Hx("#d5d9e0"), b = k.a, n = chiara ? Color.white : Hx("#14171d"), s = k.s, scritta = k.scritta }; }
  public Mondo(Club A, Club B, Opz o, Camera c, bool demo = false) {
    this.demo = demo; cam = c; club = new[] { A, B }; if (!Dati.Ready) Dati.Load(Resources.Load<TextAsset>("dati").bytes); { var mv = Resources.Load<TextAsset>("mm_vere"); if (mv) Animatore.Vere(mv.text); } m = new Partita(o); arena = new Arena(A); kit[0] = K(A.casa, A.sigla); kit[1] = K(Dis(A.casa[0], B.casa[0]) > .66f || Dis(A.casa[0], B.casa[0]) > Dis(A.casa[0], B.fuori[0]) ? B.casa : B.fuori, B.sigla); kitL[0] = LiberoK?[0] ?? Libero(kit[0]); kitL[1] = LiberoK?[1] ?? Libero(kit[1]);
    var pf = Resources.Load<GameObject>("Atleti/Corpo"); foreach (var p in m.P) { var at = new Attore { p = p, a = new Atleta(pf, p.d.scala, p.d.mancino, !demo && p.side == 0 && p.slot == 1), stile = p.slot * 5 + p.side * 3, blink = Random.value * 3 }; attori.Add(at); Vesti(at); }
    for (int s = 0; s < 2; s++) { var T = m.team[s]; if (T.lib == null) continue; var dentro = T.P.FirstOrDefault(q => q.lib); var d0 = dentro != null ? dentro.bas : T.lib; var at = new Attore { a = new Atleta(pf, d0.scala, d0.mancino), stile = 2 + s }; panca[s] = new Panchina { a = at, side = s, x = Partita.Sg(s) * Partita.PANX, z = Partita.Sg(s) * Partita.PANZ, yaw = s == 0 ? Mathf.PI / 2 : -Mathf.PI / 2 }; Vesti(at, d0, s, d0 == T.lib); }
    arbitro = new Atleta(pf, .93f, false); { var k = new Colori { a = Hx("#f4f6f8"), a2 = Hx("#dfe4ea"), b = Hx("#1c2a4a"), n = new Color(0, 0, 0, 0), s = Hx("#161c28"), scritta = " " }; foreach (var r in arbitro.R) { r.sharedMesh = Divisa.Corpo(4); r.sharedMaterials = Divisa.Materiali(4, k, " ", " "); } arbitro.A.stance = "stand"; }
    for (int i = 0; i < 2; i++) { float sg = i == 0 ? 1 : -1; var at = new Attore { a = new Atleta(pf, .88f, false), stile = 3 + i }; var k = new Colori { a = Hx("#1a56c4"), a2 = Hx("#174bab"), b = Hx("#10131b"), n = new Color(0, 0, 0, 0), s = Hx("#e8eaee"), scritta = " " }; int te = i == 0 ? 3 : 5; foreach (var r in at.a.R) { r.sharedMesh = Divisa.Corpo(te); r.sharedMaterials = Divisa.Materiali(te, k, " ", " "); } at.a.A.stance = "stand"; var g = new Panchina { a = at, side = i, x = sg * 6.9f, z = sg * 10.6f, yaw = i == 0 ? -PIg * .75f : PIg * .25f }; g.casaX = g.tx = g.x; g.casaZ = g.tz = g.z; g.casaY = g.yaw; ragazzi.Add(g); }
    // pallone
    palla = new GameObject("palla"); palla.AddComponent<MeshFilter>().sharedMesh = Sfera(48, 32); mPalla = Arena.Base(Color.white, .42f, 0, null, "palla"); mPalla.SetTexture("_BumpMap", Resources.Load<Texture2D>("Arena/palla_normal")); mPalla.SetFloat("_Rim", .25f); var mr = palla.AddComponent<MeshRenderer>(); mr.sharedMaterial = mPalla; palla.transform.localScale = Vector3.one * .21f;
    scia = palla.AddComponent<TrailRenderer>(); scia.time = .16f; scia.minVertexDistance = .05f; scia.widthCurve = AnimationCurve.Linear(0, .17f, 1, 0); mScia = Arena.Segno(null, new Color(1, .95f, .8f, 0), true); scia.sharedMaterial = mScia; scia.colorGradient = new Gradient { colorKeys = new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(new Color(1, .85f, .5f), 1) }, alphaKeys = new[] { new GradientAlphaKey(.6f, 0), new GradientAlphaKey(0, 1) } }; scia.shadowCastingMode = ShadowCastingMode.Off;
    GameObject Piano(string t, Color q, out Material mt, bool somma = false) { var g = new GameObject("segno"); g.AddComponent<MeshFilter>().sharedMesh = Quadro(); mt = Arena.Segno(t, q, somma); g.AddComponent<MeshRenderer>().sharedMaterial = mt; g.layer = 1; return g; }
    gCerchio = Piano("anello_fine", new Color(1, 1, 1, .95f), out mCerchio); gCaduta = Piano("disco", Hx("#ffe14a"), out mCaduta); gCaduta2 = Piano("anello_fine", Hx("#ffe14a"), out mCaduta2); gMira = Piano("anello", Hx("#ff3b2f"), out mMira); gOmbra = Piano("alone", new Color(0, 0, 0, .6f), out mOmbra);
    gFreccia = new GameObject("freccia"); { var f = new Mesh(); f.vertices = new[] { new Vector3(-.10f, .10f, 0), new Vector3(.10f, .10f, 0), new Vector3(0, -.06f, 0) }; f.uv = new[] { Vector2.one * .5f, Vector2.one * .5f, Vector2.one * .5f }; f.colors = new[] { Color.white, Color.white, Color.white }; f.triangles = new[] { 0, 1, 2 }; gFreccia.AddComponent<MeshFilter>().sharedMesh = f; gFreccia.AddComponent<MeshRenderer>().sharedMaterial = Arena.Segno(null, Color.white); }
    arco = new GameObject("arco").AddComponent<LineRenderer>(); arco.sharedMaterial = Arena.Segno(null, new Color(1, 1, 1, .85f)); arco.widthCurve = AnimationCurve.Linear(0, .035f, 1, .075f); arco.positionCount = 24; arco.enabled = false; arco.shadowCastingMode = ShadowCastingMode.Off;
    Attori(1 / 60f); Tabella(); arena.Frame(.016f, 0); if (gioca) arena.Riflessi(); Camera2(1); Applica();
  }
  void Vesti(Attore a) => Vesti(a, a.p.d, a.p.side, a.p.lib);
  void Vesti(Attore a, Scheda d, int side, bool lib) { a.vista = d; var k = lib ? kitL[side] : kit[side]; foreach (var r in a.a.R) { foreach (var q in r.sharedMaterials) if (q && a.vista != null && q.name.StartsWith("Nove/")) Libera(q); r.sharedMesh = Divisa.Corpo(d.testa); r.sharedMaterials = Divisa.Materiali(d.testa, k, d.num.ToString(), d.nome); r.shadowCastingMode = ShadowCastingMode.On; } a.a.Scala(d.scala, d.mancino); }
  static void Libera(Object o) { if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o); }
  static Mesh quadro; static Mesh Quadro() { if (quadro) return quadro; quadro = new Mesh { vertices = new[] { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, 1), new Vector3(1, 0, -1) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, colors = new[] { Color.white, Color.white, Color.white, Color.white }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; return quadro; }
  static Mesh Sfera(int nu, int nv) { var v = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>(); var c = new List<Color>(); for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) { float a = i * 2 * Mathf.PI / nu, b = j * Mathf.PI / nv; v.Add(new Vector3(Mathf.Sin(b) * Mathf.Cos(a), Mathf.Cos(b), Mathf.Sin(b) * Mathf.Sin(a)) * .5f); u.Add(new Vector2((float)i / nu, 1 - (float)j / nv)); c.Add(Color.white); if (i < nu && j < nv) { int k = j * (nu + 1) + i; t.AddRange(new[] { k, k + 1, k + nu + 1, k + 1, k + nu + 2, k + nu + 1 }); } } var m = new Mesh(); m.SetVertices(v); m.SetUVs(0, u); m.SetColors(c); m.SetNormals(v.Select(x => x.normalized).ToList()); m.SetTriangles(t, 0); m.RecalculateTangents(); m.RecalculateBounds(); return m; }
  public void Tabella() { arena.MostraTab(!demo); var t = m.team; arena.Tabellone(club[0].sigla, club[1].sigla, t[0].score, t[1].score, t[0].sets, t[1].sets); }

  // ---------- un fotogramma
  public void Frame(float dt) {
    var p = m.prompt; float w = 1; bool mio = !demo; if (mio && p != null) { if (p.tipo == "set" && m.pick == null) w = .5f; else if (p.tipo == "first" && p.hard) w = .62f; else if (p.tipo == "att") w = .82f; } else if (mio && m.carriera && m.Io == null && m.state != "point") w = 1.7f; if (rallenta > 0) { rallenta -= dt; w = .28f; } ts += (w - ts) * (1 - Mathf.Exp(-dt * 14)); float d = dt * ts; if (fermo > 0) { fermo -= dt; d *= .06f; } Muscoli.Dt = Mathf.Max(d, 1e-3f);
    acc += d; const float H = 1 / 120f; int g = 0; while (acc >= H && g++ < 30) { acc -= H; m.Step(H); allenamento?.Restituisci(m.t); } if (g >= 30) acc = 0; lerp = acc / H; extra = acc; Eventi(); Attori(d); ora += d; Camera2(dt); arena.Frame(d, ora); Segnali(); Applica(d);
  }
  void Eventi() {
    var L2 = m.ev.ToArray(); m.ev.Clear(); foreach (var e in L2) { switch (e.tipo) {
      case "cambio": { var a = attori.First(x => x.p == e.p); if (a.vista == e.p.d) break; var b = panca[e.p.side]; if (b == null) { Vesti(a); break; } a.a.A.Radice(out var ex, out var ez, out var ey); if (a.a.dita != null) RipristinaProva(); var corpo = a.a; var vis = a.vista; a.a = b.a.a; a.vista = b.a.vista; b.a.a = corpo; b.a.vista = vis; b.x = float.IsNaN(ex) ? b.x : ex; b.z = float.IsNaN(ex) ? b.z : ez; b.yaw = ey; b.vx = b.vz = 0; corpo.A.Stop(); if (a.vista != e.p.d) Vesti(a); e.p.actNew = false; break; } case "battuta": arena.Esulta(.2f); break; case "colpo": arena.Esulta(.25f); break; case "botta": fermo = !demo && m.Mine(e.p) ? .055f : .03f; if (!demo && m.Mine(e.p)) { rallenta = .2f; scossa = 1; } else scossa = .4f; break;
      case "muro": if (e.stuff) { fermo = .06f; arena.Esulta(.6f); } arena.ColpoRete(e.x, e.y, .10f); scossa = .7f; break; case "contesa": fermo = .08f; scossa = .5f; break; case "rete": arena.ColpoRete(e.x, e.y, .16f); break; case "tuffo": arena.Esulta(.3f); if (e.p != null) tuffi.Add(new Vector2(e.p.x, e.p.z)); break; case "salvata": arena.Esulta(.5f); break;
      case "punto": { arena.Esulta(e.w == 0 ? 1.15f : .5f); Tabella(); bool ok = e.p != null && e.p.side == e.w && (e.why == "ace" || e.why == "muro" || e.why == "kill"); eroe = ok && (m.team[0].score + m.team[1].score) % 7 == 0 ? e.p : null; eroeT = m.t + 1.2f; foreach (var g in ragazzi) if (tuffi.Count > 0) { int n = -1; for (int i = 0; i < tuffi.Count; i++) if ((tuffi[i].y > 0) == (g.side == 0) && new Vector2(tuffi[i].x, Mathf.Abs(tuffi[i].y) - Partita.CZ).magnitude > 1.9f) n = i; if (n >= 0) { g.fa = 1; g.quando = m.t + .7f + Random.value * .4f; g.tx = tuffi[n].x; g.tz = tuffi[n].y; } } tuffi.Clear(); eroeS = Random.value < .5f ? -1 : 1; arbitro.A.Play(Partita.Emo(e.w == 0 ? "refR" : "refL")); arbT = 1.75f; break; } case "pre": eroe = null; Tabella(); { var S = m.Server; int s = S.side; tPalla = m.t; modoP = "ragazzo"; foreach (var g in ragazzi) g.palla = g.side == s; } break; }
      suEvento?.Invoke(e); }
  }
  const float PIg = Mathf.PI; float arbT; readonly float[] arbTr = new float[9];
  static float Anca(string s) => s == "stand" ? 1.09f : s == "rete" ? 1.01f : s == "low" ? .855f : .94f;
  void Attori(float dt) {
    var b = m.ball; float tm = m.t + (extra > 0 ? extra - 1 / 120f : 0); var tg = new[] { b.x, b.y, b.z }; var at = m.att?.act != null && m.att.act.n == "spike" && m.t < m.att.act.tc - .02f && m.att.act.tc - m.t < .42f ? attori.First(a => a.p == m.att) : null; int np = 0;
    foreach (var A in attori) {
      var p = A.p; var a = A.a.A; var k = p.act; if (p.actNew && k == null) p.actNew = false; if (p.actNew) { a.Play(k.v, k.off, 0); p.actNew = false; a.hl = k.off > .15f ? 15 : 11; } else if (k == null && a.action != null) { a.Stop(); a.hl = 9; } if (k != null) { a.at = tm - k.t0; a.rate = 0; }
      a.stance = p.stance == "stand" ? "stand" : p.stance == "low" ? "low" : "ready"; a.traj = p.tr; a.live = m.state == "rally" || m.state == "serve" || m.state == "toss" ? 1 : .4f; if (p.hop) { p.hop = false; a.hop = .34f + Random.value * .08f; } a.due = k != null && k.bp != null ? k.tc - m.t : .5f; { float ve = Mathf.Sqrt(p.vx * p.vx + p.vz * p.vz), av = ve > .1f ? (p.vx * Mathf.Sin(p.yaw) + p.vz * Mathf.Cos(p.yaw)) / ve : 0, su = Cl((ve - .7f) / .9f, 0, 1) * (.55f + .45f * Cl(Mathf.Abs(av) * 1.6f, 0, 1)); a.hip = L((p.anca > 0 ? p.anca : Anca(p.stance)) - (p.stance == "low" && m.state == "rally" && m.side != p.side && p.anca == 0 ? .055f : 0), 1.06f, su) + (A.stile % 5 - 2) * .014f; } a.curlT = k == null ? .16f : p.curl; if (k != null && (k.v == "tip" || k.v == "tip2")) { float d = m.t - k.tc; if (d > -.16f && d < .14f) a.curlT = .72f; } if (k != null && (k.n == "set" || k.n == "jset") && k.bp != null) { float d = m.t - k.tc; a.curlT = d < -.2f ? .2f : d < .015f ? .40f : -.04f; } a.spreadT = p.spread; a.pyaw = k != null ? k.y1 : p.yaw; a.lookW = m.state == "point" ? .35f : 1; a.hand = null;
      if (k != null && k.bp != null && !k.miss && Gesti.KIND.TryGetValue(k.v, out var kd)) { float d = m.t - k.tc, w = d < 0 ? Cl(1 + d / .24f, 0, 1) : Cl(1 - d / .13f, 0, 1); if (w > 0) { float y = k.y1, dz = Partita.DZ(k.n); bool colpo = k.n == "spike" || k.n == "serve" || k.n == "tip"; a.hand = new Mano { dir = colpo ? k.dir ?? new[] { Mathf.Sin(y) * .97f, -.22f, Mathf.Cos(y) * .97f } : null, kind = kd, w = w * w * (3 - 2 * w), p = new[] { k.bp[0] - Mathf.Sin(y) * dz, k.bp[1] - Partita.DY(k.n), k.bp[2] - Mathf.Cos(y) * dz } }; } }
      Posa_(A, a, p, k, b);
      if (p.imp != null) { a.Hit(p.imp.Value); p.imp = null; } if (A.aria > 0 && a.lift < .005f) a.Hit(new Urto { kind = "land", y = -1.3f * Mathf.Min(1, A.aria), soft = .15f }); A.aria = a.lift > .005f ? Mathf.Max(A.aria, a.lift) : 0;
      float u = float.IsNaN(p.px) || Mathf.Abs(p.x - p.px) + Mathf.Abs(p.z - p.pz) > .5f ? 1 : lerp, X = L(float.IsNaN(p.px) ? p.x : p.px, p.x, u), Z = L(p.pz, p.z, u), dY = Mathf.DeltaAngle(p.pyw * 57.29578f, p.yaw * 57.29578f) / 57.29578f; bool cieco = k != null && (k.n == "dive" || k.v.StartsWith("collapse")); if (m.reg != null && m.reg.mov.TryGetValue(p, out var rip)) { a.vero = rip; a.vt = m.Vero - m.reg.t0 + u / 60f; } else a.vero = null; a.Update(Mathf.Max(dt, 1e-4f), X, Z, p.yaw - dY * (1 - u), k?.H ?? 0, cieco ? null : at != null && at.p.side != p.side ? new[] { at.a.A.P[33], at.a.A.P[34], at.a.A.P[35] } : tg); { if (allenamento?.giocatore != p) a.Radice(out p.cx, out p.cz, out p.cyaw); }
      for (int f = 0; f < 2; f++) { var q = allenamento?.giocatore == p ? allenamento.Piede(f,tm) : A.a.Pos(f == 0 ? "ball_l" : "ball_r"); arena.Piede(np++, q, .55f * Mathf.Clamp01(1 - (q.y - .03f) * 2.4f)); }
    }
    foreach (var B in panca) if (B != null) { float sg = Partita.Sg(B.side); Cammina(B, sg * Partita.PANX, sg * Partita.PANZ, sg * Mathf.PI / 2, 3.1f, dt, tg); }
    foreach (var B in ragazzi) Ragazzo(B, dt, tg);
    arbT -= dt; if (arbT <= 0 && arbitro.A.action != null) arbitro.A.Stop(); arbitro.A.curlT = .2f; arbitro.A.hip = 1.09f; arbitro.A.live = .15f; arbitro.A.traj = arbTr; arbitro.A.Update(Mathf.Max(dt, 1e-4f), 0, 0, 0, 0, null);
    if (b.held != null) PallaInMano(b, dt);
    float bx = b.x, by = b.y, bz = b.z; if (b.held == null && !b.free && b.t0 < tm && tm > 0) { var q = m.At(tm); bx = q[0]; by = Mathf.Max(.105f, q[1]); bz = q[2]; if (b.wob > 0) { float w = Cl((tm - b.t0) / b.tl, 0, 1); bx += Mathf.Sin(w * 9) * b.wob * Mathf.Sin(w * Mathf.PI); } } palla.transform.position = C(bx, by, bz); scia.emitting = b.held == null && !b.free && b.speed > 14; arena.Piede(24, palla.transform.position, .55f * Mathf.Clamp01(1.1f - by * 1.6f));
    // rotazione e schiacciamento del pallone
    var v = new Vector3(-b.v[0], 0, b.v[2]); if (b.held == null && v.sqrMagnitude > .01f) palla.transform.rotation = Quaternion.AngleAxis(b.spin * dt * 126, Vector3.Cross(Vector3.up, v.normalized)) * palla.transform.rotation; var nv = new Vector3(-b.v[0], b.v[1], b.v[2]); if (b.t0 != sqT0 && b.held == null) { sqT0 = b.t0; if (b.kind != "toss") { var d = nv - sqPV; if (d.magnitude > 3) { sqN = d.normalized; sqV = -Mathf.Min(15, d.magnitude * .42f); } } } sqPV = new Vector3(-b.v[0], b.v[1] + b.a[1] * Mathf.Min(b.tl, m.t - b.t0), b.v[2]); if (b.held != null) sqA = sqV = 0; { int n = Mathf.Max(1, Mathf.CeilToInt(dt * 480)); float h = dt / n; for (int i = 0; i < n; i++) { sqV += (-3600 * sqA - 26 * sqV) * h; sqA += sqV * h; } sqA = Cl(sqA, -.26f, .16f); var nl = Quaternion.Inverse(palla.transform.rotation) * sqN; mPalla.SetVector("_Sch", new Vector4(nl.x, nl.y, nl.z, sqA)); }
    float al = b.held == null && !b.free ? Cl((b.speed - 13) / 9, 0, 1) : 0; mScia.SetColor("_Color", new Color(1, .95f, .8f, al * .8f));
  }
  // cammina fino al posto e poi guarda verso y0
  void Cammina(Panchina B, float tx, float tz, float y0, float vm, float dt, float[] tg) {
    float sx = B.x, sz = B.z, svx = B.vx, svz = B.vz, sy = B.yaw; void Va(float h) { float dx = tx - sx, dz = tz - sz, d = Mathf.Sqrt(dx * dx + dz * dz), v = d < .05f ? 0 : Mathf.Min(vm, d * 2.6f), q = 1 - Mathf.Exp(-h * 5); svx += ((d > 0 ? dx / d * v : 0) - svx) * q; svz += ((d > 0 ? dz / d * v : 0) - svz) * q; sx += svx * h; sz += svz * h; float y = v > .8f ? Mathf.Atan2(svx, svz) : y0; sy += Mathf.DeltaAngle(sy * 57.29578f, y * 57.29578f) / 57.29578f * (1 - Mathf.Exp(-h * 6)); }
    Va(dt); B.x = sx; B.z = sz; B.vx = svx; B.vz = svz; B.yaw = sy; for (int i = 0; i < 3; i++) { for (int j = 0; j < 4; j++) Va(.0833f); B.tr[i * 3] = sx; B.tr[i * 3 + 1] = sz; B.tr[i * 3 + 2] = sy; } var a = B.a.a.A; a.stance = "stand"; a.traj = B.tr; a.live = .4f; a.hip = 1.09f; a.curlT = .16f; a.spreadT = 0; a.hand = null; a.lookW = B.fa == 2 ? 0 : .8f; a.Update(Mathf.Max(dt, 1e-4f), B.x, B.z, B.yaw, 0, tg);
  }
  // i due ragazzi: danno la palla a chi batte e asciugano il punto del tuffo
  void Ragazzo(Panchina B, float dt, float[] tg) {
    var a = B.a.a.A; float d = Mathf.Sqrt((B.tx - B.x) * (B.tx - B.x) + (B.tz - B.z) * (B.tz - B.z)); for (int k = 0; k < 2; k++) a.presa[k].wt = 0; bool tempo = m.state == "point" || m.state == "pre";
    if (B.fa == 1 && m.t > B.quando && d < .7f) { B.fa = 2; B.quando = m.t + Dati.Clips["pAsciuga#0"].dur; a.Play("pAsciuga#0"); } else if (B.fa == 2) { a.at = a.at; if (m.t > B.quando || !tempo) { a.Stop(); B.fa = 0; } } if (B.fa == 1 && !tempo) B.fa = 0;
    bool va = B.fa == 1 && m.t > B.quando; bool pt = B.palla && modoP == "ragazzo" && B.fa == 0; Posa2(B.a, a, pt ? "palla" : null); if (pt) Tieni(a, B.yaw, out _, out _, out _);
    if (B.fa == 2) Cammina(B, B.x, B.z, B.yaw, 1, dt, null); else if (va) Cammina(B, B.tx, B.tz, B.yaw, 4.6f, dt, tg); else { var s = m.Server; Cammina(B, B.casaX, B.casaZ, pt ? Mathf.Atan2(s.x - B.x, s.z - B.z) : B.casaY, B.fa == 0 ? 4.2f : 3, dt, tg); }
  }
  static readonly Dictionary<string, string> PO = new Dictionary<string, string> { { "palla", "pTiene#0" }, { "rimb", "pPalleggia#0" }, { "cosce", "pCosce#0" }, { "nuca", "pNuca#0" }, { "fianchi", "pFianchi#0" }, { "centro", "pCentro#0" }, { "alto", "pCinque#0" }, { "basso", "pCinqueB#0" } };
  void Posa2(Attore A, Animatore a, string q) { if (A.posa == q) return; if (q == null) a.Molla(); else a.Sovra(PO[q], .85f); A.posa = q; }
  // palla davanti alla pancia, una mano per lato
  void Tieni(Animatore a, float y, out float bx, out float by, out float bz) {
    var P = a.P; float s = a.s, fx = Mathf.Sin(y), fz = Mathf.Cos(y), lx = fz, lz = -fx; bx = P[0] + fx * .335f * s; by = P[1] + .17f * s; bz = P[2] + fz * .335f * s;
    for (int k = 0; k < 2; k++) { float g = k == 0 ? 1 : -1, ix = -lx * g, iz = -lz * g; a.Prendi(k, bx + lx * g * .101f, by - .022f, bz + lz * g * .101f, ix, .18f, iz, fx * .8f + ix * .1f, -.18f, fz * .8f + iz * .1f, 1, 11); } a.curlT = .42f; a.spreadT = .5f;
  }
  readonly float[] pm = new float[6];
  void Posa_(Attore A, Animatore a, Giocatore p, Azione k, Palla b) {
    a.vicino = p.vic != null && m.state == "point" && (p.x - p.tx) * (p.x - p.tx) + (p.z - p.tz) * (p.z - p.tz) < .5f;
    for (int i = 0; i < 2; i++) a.presa[i].wt = 0; if (k != null) { A.posa = null; a.Molla(); return; }
    if (p.sov != null) { a.Sovra(p.sov); A.posa = null; p.sov = null; }
    var P = a.P; float s = a.s, y = p.yaw, fx = Mathf.Sin(y), fz = Mathf.Cos(y), lx = fz, lz = -fx, tm = m.t; string q = p.posa; bool ha = b.held == p && modoP != "ragazzo" && modoP != "vola"; if (m.state == "pre" && b.held == p) q = ha || modoP == "vola" ? "palla" : null; else if (q == "palla" && b.held != p) q = null;
    // palleggi a terra prima di battere
    float u = 0; bool rim = false; if (q == "palla" && m.state == "serve") { float c = (tm - m.t1 - .55f) % 4.2f; if (tm - m.t1 > .55f && c < 1.86f) { rim = true; u = (c % .62f) / .62f; q = "rimb"; } }
    if (q == "cosce") a.hip = .80f;
    float ft = tm - p.fiveT; if (p.five != null && ft > .68f) p.five = null; bool cin = p.five != null && ft > 0; if (cin) q = "basso";
    Posa2(A, a, q); if (a.sovra == null && q != null) A.posa = null;
    int DX = A.a.A.mir ? 0 : 1; if (q == "palla") Tieni(a, y, out hx, out hy, out hz);
    else if (rim) { float g = DX == 0 ? 1 : -1, X = P[0] + fx * .36f * s + lx * g * .16f, Z = P[2] + fz * .36f * s + lz * g * .16f, al = P[1] + .06f * s, d = Cl((u - .16f) / .68f, 0, 1), h = d < .5f ? d * 2 : 2 - d * 2, yb = L(al, .105f, h * (.55f + .45f * h)); hx = X; hy = yb; hz = Z; float ym = u < .16f ? al : u > .84f ? al : al + .07f - .05f * Mathf.Cos(d * 6.283f); a.Prendi(DX, X, ym + .108f, Z, 0, -1, 0, fx, -.12f, fz, 1, 20); a.curlT = .3f; a.spreadT = .5f; }
    else if (q == "cosce") for (int i = 0; i < 2; i++) { int T = Dati.B[i == 0 ? "thigh_l" : "thigh_r"] * 3, C1 = Dati.B[i == 0 ? "calf_l" : "calf_r"] * 3; float g = i == 0 ? 1 : -1, w = .72f; a.Prendi(i, L(P[T], P[C1], w) + fx * .055f + lx * g * .02f, L(P[T + 1], P[C1 + 1], w) + .070f, L(P[T + 2], P[C1 + 2], w) + fz * .055f + lz * g * .02f, -fx * .35f, -1, -fz * .35f, fx * .7f - lx * g * .6f, -.45f, fz * .7f - lz * g * .6f, .95f, 8); a.curlT = .30f; }
    else if (q == "nuca") a.curlT = .3f;
    else if (q == "centro" && p.vic != null) {
      float sg = Partita.Sg(p.side), cz = sg * Partita.CZ, dx = p.x, dz = p.z - cz, d = Mathf.Max(.01f, Mathf.Sqrt(dx * dx + dz * dz)); dx /= d; dz /= d; float ta = tm - m.t1 + .9f, su = ta > 0 && ta < .55f ? Mathf.Sin(ta / .55f * PIg) : 0, bob = Mathf.Sin(tm * 9 + p.side) * .018f; bool vin = m.lastPoint.w == p.side; float y0 = (vin ? 1.16f : 1.02f) + (p.slot % 3) * .028f + bob + (vin ? su * .55f : -su * .10f); a.Prendi(DX, dx * .11f, y0, cz + dz * .11f, 0, -1, 0, -dx, .1f + su * .5f, -dz, 1, 8);
      int SX = 1 - DX, S3 = Dati.B["spine_03"] * 3; float gs = SX == 0 ? 1 : -1, bd = 1.0f; Attore V = null; foreach (var o in attori) if (o.p != p && o.p.side == p.side && o.p.posa == "centro") { var Q0 = o.a.A.P; float ex = Q0[0] - P[0], ez = Q0[2] - P[2], e = Mathf.Sqrt(ex * ex + ez * ez); if (e < bd && (ex * lx + ez * lz) * gs > .35f * e) { bd = e; V = o; } }
      if (V != null && su <= 0) { var Q = V.a.A.P; float vy = V.p.yaw, bx = Mathf.Sin(vy), bz = Mathf.Cos(vy), X = Q[S3] - bx * .13f, Z = Q[S3 + 2] - bz * .13f; a.Prendi(SX, X, Q[S3 + 1] + .05f, Z, bx, 0, bz, X - P[0], .1f, Z - P[2], .95f, 7); } a.curlT = .16f;
    }
    if (!cin) A.lato5 = -1; else { var o = p.five; float X = (p.x + o.x) / 2, Z = (p.z + o.z) / 2, dx = o.x - p.x, dz = o.z - p.z, d = Mathf.Max(.01f, Mathf.Sqrt(dx * dx + dz * dz)); dx /= d; dz /= d; float w = ft < .24f ? ft / .24f : ft < .40f ? 1 : Mathf.Max(0, 1 - (ft - .40f) / .25f); bool alto = (p.slot + o.slot) % 2 == 0; if (A.lato5 < 0) A.lato5 = dx * lx + dz * lz > .25f ? 0 : dx * lx + dz * lz < -.25f ? 1 : DX; int i = A.lato5; if (d < 1.5f) a.Prendi(i, X - dx * .012f, alto ? 1.52f : 1.05f, Z - dz * .012f, dx, 0, dz, alto ? 0 : fx * .5f, alto ? 1 : .35f, alto ? 0 : fz * .5f, w, 15); a.curlT = .05f; }
  }
  // dove sta la palla quando qualcuno ce l'ha
  void PallaInMano(Palla b, float dt) {
    var S = b.held; var A = attori.First(x => x.p == S); var a = A.a.A; float X, Y, Z; var g = ragazzi[S.side];
    if (m.state != "pre" && modoP != "vola") modoP = "mano"; if (modoP == "") modoP = "mano";
    if (modoP == "ragazzo") { if (g.fa != 0) { X = pX; Y = pY; Z = pZ; g.fa = 0; g.a.a.A.Stop(); } Tieni(g.a.a.A, g.yaw, out X, out Y, out Z); float d = Mathf.Sqrt((S.x - S.tx) * (S.x - S.tx) + (S.z - S.tz) * (S.z - S.tz)); if (m.t - tPalla > .5f && d < 1.7f) { modoP = "vola"; tPalla = m.t; pX = X; pY = Y; pZ = Z; } b.x = X; b.y = Y; b.z = Z; return; }
    if (modoP == "vola") { float u = Cl((m.t - tPalla) / .72f, 0, 1); var P = a.P; float y = S.yaw; X = P[0] + Mathf.Sin(y) * .335f * a.s; Y = P[1] + .17f * a.s; Z = P[2] + Mathf.Cos(y) * .335f * a.s; b.x = L(pX, X, u); b.z = L(pZ, Z, u); b.y = L(pY, Y, u) + 4 * .75f * u * (1 - u); if (u >= 1) { modoP = "mano"; mano2 = 1; } return; }
    if (m.sv != null && m.sv.p == S && m.state == "toss" && S.act != null) { bool destra = m.sv.hand == "r"; int k = a.mir != destra ? 1 : 0; a.Palmo(k, pm); float w = mano2 = Mathf.Max(0, mano2 - dt * 5); X = pm[0] + pm[3] * .105f; Y = pm[1] + pm[4] * .105f; Z = pm[2] + pm[5] * .105f; w = w * w * (3 - 2 * w); b.x = L(X, hx, w); b.y = L(Y, hy, w); b.z = L(Z, hz, w); hx = b.x; hy = b.y; hz = b.z; return; }
    { if (m.state == "toss" && S.act == null) { Tieni(a, S.yaw, out hx, out hy, out hz); } mano2 = 1; float f = 1 - Mathf.Exp(-dt * 40); if (Mathf.Abs(b.x - hx) + Mathf.Abs(b.z - hz) > .8f) f = 1; b.x += (hx - b.x) * f; b.y += (hy - b.y) * f; b.z += (hz - b.z) * f; }
  }
  void Libera2() { bool er = modo == "eroe"; var o = cam.transform.position; foreach (var A in attori) { bool via = !er && (A.a.Pos("spine_03") - o).magnitude < 1.4f; if (er && A.p != eroe) { var q = A.a.Pos("spine_03"); var h = attori.First(x => x.p == eroe).a.Pos("spine_03"); var d = (h - o); float L0 = d.magnitude; d /= L0; float t = Vector3.Dot(q - o, d); via = t < L0 - .3f && ((q - o) - d * t).magnitude < .95f || (q - o).magnitude < 1.3f; } foreach (var r in A.a.R) if (r.enabled == via) r.enabled = !via; } }
  AttaccoInCampo allenamento;
#if UNITY_EDITOR
  internal void AvviaAlzataAlta() {
    var a = attori.First(x => x.p.side == 0 && x.p.slot == 1);
    allenamento = AttaccoInCampo.Prepara(m,a.a);
    allenamento.Restituisci(m.t);
    Attori(1f/60f);
    Camera2(1);
    Applica();
  }
#endif
  Mesh sorgenteProva, profiloProva;
  SkinnedMeshRenderer modelloProva;
  void RipristinaProva() {
    if (modelloProva && profiloProva && modelloProva.sharedMesh == profiloProva)
      modelloProva.sharedMesh = sorgenteProva;
    if (profiloProva) Libera(profiloProva);
    profiloProva = null;
    modelloProva = null;
    sorgenteProva = null;
  }
  void Prova(Attore attore, float dt) {
    var atleta = attore.a;
    if (atleta.dita == null) return;
    if (!ProvaSchiacciatore.Attiva || m.reg != null || attore.p.side != 0 || attore.p.slot != 1) {
      RipristinaProva();
      return;
    }
    float tempo = m.t + (extra > 0 ? extra - 1 / 120f : 0);
    atleta.dita.Applica(attore.p.act, tempo, dt, atleta.A.mir);
    if (atleta.R.Length == 0) return;
    var r = atleta.R[0];
    if (r == modelloProva && r.sharedMesh == (profiloProva ? profiloProva : sorgenteProva)) return;
    RipristinaProva();
    modelloProva = r;
    sorgenteProva = r.sharedMesh;
    profiloProva = ProvaSchiacciatore.Profilo(r, sorgenteProva);
    if (profiloProva) r.sharedMesh = profiloProva;
  }
  void Applica(float dt = 1f/60f) { Libera2(); foreach (var A in attori) { var a = A.p?.act; float c = 0; if (a != null && (a.n == "spike" || a.n == "serve" || a.n == "block" || a.n == "dive" || a.n == "jset")) { float dt = m.t - a.tc; c = dt < 0 ? Mathf.Clamp01(1 + dt / .30f) : Mathf.Clamp01(1 - dt / .35f); } A.a.Colpo = c; if (A.a.M != null) { A.a.M.sforzo = a != null && (a.n == "spike" || a.n == "serve" || a.n == "dive") ? c : c * .35f; float f0 = m.state == "rally" ? .5f : 1; A.a.M.fiato += (f0 - A.a.M.fiato) * .01f; } A.a.Applica(); Prova(A, dt);
      if (allenamento?.giocatore == A.p) {
        float tempo = m.t + (extra > 0 ? extra - 1 / 120f : 0);
        allenamento.Disegna(tempo);
        if (allenamento.Concluso(tempo)) allenamento = null;
      } } foreach (var B in panca) B?.a.a.Applica(); foreach (var B in ragazzi) B.a.a.Applica(); arbitro.go.transform.position = Vector3.zero; arbitro.ApplicaA(new Vector3(6.35f, 1.22f, 0), -90); }

  // ---------- telecamera
  void Camera2(float dt) {
    var b = m.ball; float asp = cam.aspect; bool port = asp < 1; float f, k, wide = port ? Cl(asp / .46f, .8f, 1.7f) : 1; Vector3 p, t; var me = m.Io; string mo = "main"; if (m.state == "point" && eroe != null && m.t - eroeT > .75f) mo = "eroe"; else if ((m.state == "serve" || m.state == "toss") && !demo && m.Mine(m.state == "toss" ? m.sv.p : m.Server)) mo = "serve"; else if (m.carriera && me != null) mo = "me";
    if (m.reg != null || mo == "main" && !port) { Tv(b.x); arena.Specchio(cam, .33f); modo = "tv"; taglio = true; return; } if (modo == "tv") { RenderSettings.fogStartDistance = 24; RenderSettings.fogEndDistance = 78; arena.Vicini(true); cam.ResetProjectionMatrix(); cam.nearClipPlane = .1f; cam.farClipPlane = 90; taglio = true; }
    if (mo == "eroe") { var h = eroe; float a = h.yaw + .35f * eroeS, d = port ? 2.9f : 3.1f, e = Mathf.Min(1, (m.t - eroeT - .75f) / 2.4f); p = new Vector3(h.x + Mathf.Sin(a) * d, 1.55f + e * .2f, h.z + Mathf.Cos(a) * d); float lt = h.side == 0 ? 1 : -1; if (p.z * lt < .9f) p.z = .9f * lt; t = new Vector3(h.x, 1.42f * h.s + .08f, h.z); f = port ? 46 : 34; k = 9; if (modo != "eroe") taglio = true; }
    else if (mo == "serve") { var s = m.state == "toss" ? m.sv.p : m.Server; p = port ? new Vector3(s.x + .8f, 3.35f, Mathf.Min(s.z + 4.5f, 15.6f)) : new Vector3(s.x + 1.3f, 3.5f, Mathf.Min(s.z + 4.1f, 15.8f)); t = port ? new Vector3(s.x * .25f + .3f, 1.35f, -3.5f) : new Vector3(s.x * .5f, .1f, 2.5f); f = port ? 64 : 58; k = 3.4f; if (modo != "serve") taglio = true; }
    else if (mo == "me") { var pr = m.prompt; float hx = pr?.bp != null ? pr.bp[0] : b.x, bz = Mathf.Max(0, b.z), mw = pr != null ? .5f : .32f, cx = L(hx, me.x, mw), hw = Mathf.Abs(hx - me.x) * (1 - mw) + 1.15f, tn = Mathf.Tan((port ? 62 : 46) * Mathf.PI / 360) * asp, d = Mathf.Max(port ? 6.2f : 5.8f, Mathf.Min(12, hw / tn)), z = Cl(Mathf.Max(pr != null || Mathf.Abs(hx - me.x) < 3 ? me.z : 0, bz - .3f) + d, 9, 17.2f); p = new Vector3(cx * .97f, (port ? 3.5f : 3.2f) + (d - 6) * .22f, z); t = new Vector3(cx * .93f, port ? .85f : 1.3f, Mathf.Min(z - 9, -.2f)); f = port ? 62 : 46; k = 5; }
    else { var pr = m.prompt; float[] k0 = m.state == "rally" ? pr?.bp ?? (b.z > 0 && !b.free && b.held == null && b.land != null ? new[] { b.land[0], 0, b.land[1] } : null) : null; float ax = k0 != null ? Cl(k0[0], -5.5f, 5.5f) : b.x, az = k0 != null ? Mathf.Max(0, k0[2]) : Mathf.Max(0, b.z), fx = k0 != null ? L(b.x, ax, .72f) : b.x, near = Cl(az / 9, 0, 1), z = Cl(Mathf.Max(5.2f, az) + 7.4f, 11.4f, 17); p = port ? new Vector3(fx * L(.62f, .9f, near), 5.3f + (z - 11.4f) * .26f, z - (wide - 1) * 1.1f) : new Vector3(fx * .06f, 6.1f, 20.6f); t = port ? new Vector3(fx * L(.6f, .82f, near), .95f, 0) : new Vector3(fx * .12f, .95f, 0); f = port ? 58 / Mathf.Pow(wide, .4f) : 27; k = 5.2f; }
    if (modo == "eroe" && mo != "eroe") taglio = true; if (modo == "serve" && mo != "serve") k = 2.6f; modo = mo; float c = taglio ? 1 : 1 - Mathf.Exp(-dt * k); cp = Vector3.Lerp(cp, p, c); ct = Vector3.Lerp(ct, t, c); fov = L(fov, f, c); taglio = false; scossa *= Mathf.Exp(-dt * 7); var q = C(cp.x + Mathf.Sin(ora * 71) * scossa * .05f, cp.y + Mathf.Cos(ora * 83) * scossa * .05f, cp.z); cam.transform.position = q; cam.transform.rotation = Quaternion.LookRotation(C(ct.x, ct.y, ct.z) - q); cam.fieldOfView = fov; arena.Specchio(cam, .33f);
  }
  // ripresa televisiva misurata sulla partita vera: 36 m dietro la linea di fondo, 7.5 m di quota, teleobiettivo
  float tvX = 1.585f; public void Tv(float bx) {
    float asp = cam.aspect, n = 30.5f, q = n / 2112f, hw = 166.3f * asp, u = 295.65f; if (asp < 1.6f) { tvX += (Mathf.Clamp(bx, -5.5f, 5.5f) - tvX) * .04f; u = Mathf.Lerp(295.65f, 375 + (tvX - 1.585f) * 2112 / 42f, Cl((1.6f - asp) * 1.6f, 0, 1)); }
    RenderSettings.fogStartDistance = 54; RenderSettings.fogEndDistance = 74; arena.Vicini(false); cam.transform.position = C(1.585f, 7.52f, 45); cam.transform.rotation = Quaternion.LookRotation(Vector3.back); cam.nearClipPlane = n; cam.farClipPlane = 140; cam.projectionMatrix = Matrix4x4.Frustum((u - hw - 375) * q, (u + hw - 375) * q, -455.1f * q, -122.5f * q, n, 140);
  }
  public string Modo => modo; public void Taglia() => taglio = true;
  // ---------- segnali
  void Segnali() {
    var pr = m.prompt; var p = m.Io; bool su = !demo && p != null && m.state != "point" && m.state != "over" && modo != "eroe"; gCerchio.SetActive(su); gFreccia.SetActive(su); if (su) { var A = attori.First(x => x.p == p); var pv = A.a.Pos("pelvis"); gCerchio.transform.position = new Vector3(pv.x, .013f, pv.z); gCerchio.transform.localScale = Vector3.one * .48f; gFreccia.transform.position = A.a.Pos("head") + Vector3.up * (.42f + Mathf.Sin(ora * 5) * .03f); gFreccia.transform.rotation = cam.transform.rotation; }
    bool g = !demo && pr != null && pr.bp != null; gCaduta.SetActive(g && pr.tipo != "att"); gCaduta2.SetActive(g && pr.tipo != "att"); if (g) { float e = Cl((pr.tc - m.t) / .9f, 0, 1); bool caldo = pr.tc - m.t < .24f; var c = caldo ? Hx("#5dff8f") : Hx("#ffe14a"); mCaduta.SetColor("_Color", c); mCaduta2.SetColor("_Color", c); gCaduta.transform.position = gCaduta2.transform.position = C(pr.bp[0], .014f, pr.bp[2]); gCaduta.transform.localScale = Vector3.one * .13f; gCaduta2.transform.localScale = Vector3.one * (.3f + e * 1.25f); }
    var G = m.gest; float[] aim = !demo && pr != null && G != null && G.on && (pr.tipo == "serve" || pr.tipo == "att") ? m.MiraDi(G, pr.tipo == "serve") : null; gMira.SetActive(aim != null); arco.enabled = aim != null && pr.tipo == "att"; if (aim != null) { bool dentro = Mathf.Abs(aim[0]) <= 4.55f && aim[1] <= 9.05f; var c = dentro ? Hx("#ff3b2f") : Hx("#ffd23a"); mMira.SetColor("_Color", c); gMira.transform.position = C(-aim[0], .016f, -aim[1]); gMira.transform.localScale = Vector3.one * (.42f + Mathf.Sin(ora * 12) * .03f); if (arco.enabled) { float h = G.colpo == "tocco" ? 1.5f : G.colpo == "piazzata" ? .5f : .12f; for (int i = 0; i < 24; i++) { float u = i / 23f; arco.SetPosition(i, C(L(pr.bp[0], -aim[0], u), L(pr.bp[1], .05f, u) + h * 4 * u * (1 - u), L(pr.bp[2], -aim[1], u))); } arco.sharedMaterial.SetColor("_Color", c); } }
    var bp = palla.transform.position; gOmbra.SetActive(m.ball.held == null); gOmbra.transform.position = new Vector3(bp.x, .011f, bp.z); gOmbra.transform.localScale = Vector3.one * (.16f + bp.y * .035f); mOmbra.SetColor("_Color", new Color(0, 0, 0, Cl(.75f - bp.y * .06f, .25f, .75f)));
  }
  public Vector3 Schermo(float x, float y, float z) => cam.WorldToScreenPoint(C(x, y, z));
  public void Distruggi() { RipristinaProva(); foreach (var a in attori) Libera(a.a.go); foreach (var b in panca) if (b != null) Libera(b.a.a.go); Libera(arbitro.go); Libera(palla); foreach (var g in new[] { gCerchio, gCaduta, gCaduta2, gMira, gOmbra, gFreccia, arco.gameObject }) Libera(g); Libera(arena.radice); }
}
}
