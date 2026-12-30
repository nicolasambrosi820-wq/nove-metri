// Animatore: movimenti catturati da persone vere, scelti di continuo (motion matching), senza scatti, piedi fermi a terra, mani sulla palla.
using System; using System.Collections.Generic; using static System.MathF; using static Nove.Dati;
namespace Nove {
public static class Rng { public static Random R = new Random(); public static float N() => (float)R.NextDouble(); }
public class Posa { public float[] q = new float[NB * 4], pel = new float[3], rp = new float[2]; public float lift; public int con; }
public class Mano { public string kind; public float[] p = new float[3]; public float w; public float[] dir; }
public class Piede { public bool lock_; public float st, sx, sz; public float[] p = new float[3], off = new float[3], v = new float[3]; public float up; }
public struct Urto { public string kind; public float x, y, z, soft; }
class Tratto { public int i, e; public float w, z, lag, max, body, arms, arm, land; public int[] sub; }
class Dito { public int i; public float[] ax, pn; public float k, spread; public bool second; }

public class Animatore {
  // ---------- quaternioni su array
  static float Hyp(float a, float b) => Sqrt(a * a + b * b); static float Hyp(float a, float b, float c) => Sqrt(a * a + b * b + c * c); static float Hyp(float a, float b, float c, float d) => Sqrt(a * a + b * b + c * c + d * d);
  static float Cl(float v, float a, float b) => v < a ? a : v > b ? b : v;
  public static void Mul(float[] o, int oi, float[] a, int ai, float[] b, int bi) { float ax = a[ai], ay = a[ai + 1], az = a[ai + 2], aw = a[ai + 3], bx = b[bi], by = b[bi + 1], bz = b[bi + 2], bw = b[bi + 3]; o[oi] = aw * bx + ax * bw + ay * bz - az * by; o[oi + 1] = aw * by - ax * bz + ay * bw + az * bx; o[oi + 2] = aw * bz + ax * by - ay * bx + az * bw; o[oi + 3] = aw * bw - ax * bx - ay * by - az * bz; }
  public static void Rot(float[] o, int oi, float[] q, int qi, float x, float y, float z) { float a = q[qi], b = q[qi + 1], c = q[qi + 2], w = q[qi + 3], tx = 2 * (b * z - c * y), ty = 2 * (c * x - a * z), tz = 2 * (a * y - b * x); o[oi] = x + w * tx + b * tz - c * ty; o[oi + 1] = y + w * ty + c * tx - a * tz; o[oi + 2] = z + w * tz + a * ty - b * tx; }
  static float[] Axq(float[] o, float x, float y, float z, float a) { float s = Sin(a / 2); o[0] = x * s; o[1] = y * s; o[2] = z * s; o[3] = Cos(a / 2); return o; }
  static void Between(float[] o, float ax, float ay, float az, float bx, float by, float bz) { float la = Max(Hyp(ax, ay, az), 1e-9f), lb = Max(Hyp(bx, by, bz), 1e-9f); ax /= la; ay /= la; az /= la; bx /= lb; by /= lb; bz /= lb; float w = 1 + ax * bx + ay * by + az * bz; if (w < 1e-5f) { o[0] = 1; o[1] = o[2] = o[3] = 0; return; } float x = ay * bz - az * by, y = az * bx - ax * bz, z = ax * by - ay * bx, l = Hyp(x, y, z, w); o[0] = x / l; o[1] = y / l; o[2] = z / l; o[3] = w / l; }
  readonly float[] t4 = new float[4], u4 = new float[4], v3 = new float[3], a4 = new float[4], b4 = new float[4], c4 = new float[4], d4 = new float[4], e4 = new float[4], h4 = new float[4], qA = new float[28], qB = new float[28], raw = new float[28], tmp3 = new float[3], F6 = new float[6];
  void Pre(int i, float[] r) { Mul(u4, 0, r, 0, G, i * 4); int k = i * 4; G[k] = u4[0]; G[k + 1] = u4[1]; G[k + 2] = u4[2]; G[k + 3] = u4[3]; }
  // ---------- ricerca del movimento
  const float QS = 2500; static readonly int[] ORD = { 0, 1, 4, 5, 8, 9, 2, 6, 10, 27, 18, 19, 20, 21, 22, 23, 24, 26, 12, 13, 14, 15, 16, 17, 3, 7, 11, 25 };
  static float Costo(int i, float[] q, float lim) { float c = 0; int o = i * 28; for (int k = 0; k < 28; k++) { int j = ORD[k]; float d = MF[o + j] - q[j]; c += d * d; if (c > lim) return 1e18f; } return c; }
  // i passi dei giocatori veri, in fondo all'archivio, passano davanti a parita'
  static int MV = 1 << 30; public static void Vere(string t) { if (int.TryParse(t, out var k)) MV = k; }
  bool Cerca(int cur, bool curMir, out int bi, out bool bm) { float best = 1e18f; bi = -1; bm = false; if (cur >= 0 && cur < MN && MEnd[cur] - cur > 8) best = Costo(cur, curMir ? qB : qA, 1e18f) * .72f; for (int m = 0; m < 2; m++) { var q = m == 1 ? qB : qA; for (int i = 0; i < MN; i++) { if (MEnd[i] - i < 14) { i = MEnd[i] - 1; continue; } float c = i >= MV ? Costo(i, q, best * 1.2f) / 1.2f : Costo(i, q, best); if (c < best) { best = c; bi = i; bm = m == 1; } } } return !(bi < 0 || (cur >= 0 && Math.Abs(bi - cur) < 7 && bm == curMir)); }
  static readonly int[] MIR = { 0, 1, 2, 3, 4, 5, 10, 11, 12, 13, 6, 7, 8, 9, 18, 19, 20, 21, 14, 15, 16, 17 };
  static float Sg(short[] Q, int q, float x, float y, float z, float v) => Q[q] * x + Q[q + 1] * y + Q[q + 2] * z + Q[q + 3] * v < 0 ? -1 : 1;
  static void Cub(short[] Q, int a, int b, int c, int d, float w, bool mir, float[] o) { float w2 = w * w, w3 = w2 * w, k0 = -.5f * w3 + w2 - .5f * w, k1 = 1.5f * w3 - 2.5f * w2 + 1, k2 = -1.5f * w3 + 2 * w2 + .5f * w, k3 = .5f * w3 - .5f * w2;
    for (int k = 0; k < NB; k++) { int s = (mir ? MIR[k] : k) * 4, B0 = b + s, A = a + s, C = c + s, D = d + s; float x = Q[B0], y = Q[B0 + 1], z = Q[B0 + 2], v = Q[B0 + 3], g0 = k0 * Sg(Q, A, x, y, z, v), g2 = k2 * Sg(Q, C, x, y, z, v), g3 = k3 * Sg(Q, D, x, y, z, v); float X = Q[A] * g0 + x * k1 + Q[C] * g2 + Q[D] * g3, Y = Q[A + 1] * g0 + y * k1 + Q[C + 1] * g2 + Q[D + 1] * g3, Z = Q[A + 2] * g0 + z * k1 + Q[C + 2] * g2 + Q[D + 2] * g3, V = Q[A + 3] * g0 + v * k1 + Q[C + 3] * g2 + Q[D + 3] * g3, l = 1 / Hyp(X, Y, Z, V); if (mir) { Y = -Y; Z = -Z; } int e = k * 4; o[e] = X * l; o[e + 1] = Y * l; o[e + 2] = Z * l; o[e + 3] = V * l; } }
  public static void Campiona(Clip c, float t, Posa p, bool mir) {
    if (c.mirror) mir = !mir; float f = t * c.fps; int i, j, n = c.n; if (c.loop) { f = ((f % n) + n) % n; i = (int)f; if (i >= n) i = n - 1; j = (i + 1) % n; } else { f = Max(0, Min(n - 1.0001f, f)); i = (int)f; j = Math.Min(n - 1, i + 1); }
    float w = f - i; int R4 = NB * 4, pr = c.loop ? (i + n - 1) % n : Math.Max(0, i - 1), nx = c.loop ? (j + 1) % n : Math.Min(n - 1, j + 1); Cub(c.q, pr * R4, i * R4, j * R4, nx * R4, w, mir, p.q);
    var R = c.r; int ri = i * 6, rj = j * 6, sg = mir ? -1 : 1; float L(int k, float s) => (R[ri + k] * (1 - w) + R[rj + k] * w) / s; p.pel[0] = sg * L(0, 8000); p.pel[1] = L(1, 8000) * PK + PC; p.pel[2] = L(2, 8000); p.rp[0] = sg * L(3, 4000); p.rp[1] = L(4, 4000); p.lift = Max(0, L(5, 30000)); int cc = c.con[w < .5f ? i : j]; p.con = mir ? ((cc & 1) << 1) | (cc >> 1) : cc; }
  // ---------- tabelle
  static List<Dito> FING; public static readonly Dictionary<char, float[]> PALM = new Dictionary<char, float[]>(); static Tratto[] RD; static int PEL, HEAD, NECK, SP3; static readonly int[] TH = new int[2], CA = new int[2], FO = new int[2], BA = new int[2], UA = new int[2], LA = new int[2], HA = new int[2], M1 = new int[2]; static readonly string[] LR = { "l", "r" };
  static float[] J3(string n) { int i = B[n] * 3; return new[] { Jnt[i], Jnt[i + 1], Jnt[i + 2] }; } static float[] Sub(float[] a, float[] b) => new[] { a[0] - b[0], a[1] - b[1], a[2] - b[2] }; static float[] Cr(float[] p, float[] q) => new[] { p[1] * q[2] - p[2] * q[1], p[2] * q[0] - p[0] * q[2], p[0] * q[1] - p[1] * q[0] }; static float[] Nm(float[] p) { float l = Hyp(p[0], p[1], p[2]); return new[] { p[0] / l, p[1] / l, p[2] / l }; }
  public static void Tabelle() {
    PEL = B["pelvis"]; HEAD = B["head"]; NECK = B["neck_01"]; SP3 = B["spine_03"]; for (int s = 0; s < 2; s++) { TH[s] = B["thigh_" + LR[s]]; CA[s] = B["calf_" + LR[s]]; FO[s] = B["foot_" + LR[s]]; BA[s] = B["ball_" + LR[s]]; UA[s] = B["upperarm_" + LR[s]]; LA[s] = B["lowerarm_" + LR[s]]; HA[s] = B["hand_" + LR[s]]; M1[s] = B["middle_01_" + LR[s]]; }
    FING = new List<Dito>(); for (int i = NB; i < NBF; i++) { string n = Bones[i], s = n.EndsWith("_l") ? "l" : "r", f = n.Split('_')[0]; var a = J3(f + "_01_" + s); var b = J3(f + "_02_" + s); var pn = Nm(Cr(Sub(J3("middle_01_" + s), J3("hand_" + s)), Sub(J3("index_01_" + s), J3("pinky_01_" + s)))); if (pn[1] > 0) for (int k = 0; k < 3; k++) pn[k] = -pn[k]; bool th = f == "thumb"; var ax = Nm(Cr(Sub(b, a), pn)); if (th) { var e = Nm(Sub(J3("pinky_01_" + s), J3("index_01_" + s))); for (int k = 0; k < 3; k++) e[k] = e[k] * .7f + pn[k] * .7f; ax = Nm(Cr(Sub(b, a), e)); } var d = new Dito { i = i, ax = ax, pn = pn, k = th ? .55f : 1, second = n.Contains("_02_"), spread = th ? .5f : f == "index" ? -.35f : f == "middle" ? -.08f : f == "ring" ? .16f : .4f }; FING.Add(d); if (n.StartsWith("middle_01")) PALM[s[0]] = pn; }
    int[] Sb(int i) { var L = new List<int>(); for (int k = i; k < 14; k++) { int u = k; while (u > i) u = Par[u]; if (u == i) L.Add(k); } return L.ToArray(); } Tratto T(string a, string e, float w, float z, float lag, float max, float body, float arms, float arm, float land) => new Tratto { i = B[a], e = B[e], w = w, z = z, lag = lag, max = max, body = body, arms = arms, arm = arm, land = land, sub = Sb(B[a]) };
    RD = new[] { T("spine_01", "neck_01", 17, .75f, .10f, .30f, 1, 0, 0, .9f), T("spine_03", "neck_01", 20, .7f, .10f, .25f, 1.1f, .15f, .1f, .5f), T("neck_01", "head", 18, .55f, .5f, .35f, .8f, .1f, .06f, .8f), T("upperarm_l", "lowerarm_l", 15, .5f, .55f, .55f, .5f, 1, 0, .5f), T("lowerarm_l", "hand_l", 17, .42f, .5f, .6f, .4f, .8f, 0, .7f), T("upperarm_r", "lowerarm_r", 15, .5f, .55f, .55f, .5f, 1, 1, .5f), T("lowerarm_r", "hand_r", 17, .42f, .5f, .6f, .4f, .8f, .8f, .7f) };
  }
  // ---------- stato
  public float s; public bool mir; readonly Posa pose = new Posa(), outp = new Posa(); public Posa Posa => pose; readonly float[] offR = new float[NB * 3], offV = new float[NB * 3], offP = new float[3], offPV = new float[3], prevQ = new float[NB * 4], prevP = new float[3], vR = new float[NB * 3]; public readonly float[] G = new float[NBF * 4], P = new float[NBF * 3];
  public Clip action; public float at, rate; bool needInert; public string stance = "ready"; readonly Piede[] foot = { new Piede(), new Piede() }; readonly float[] look = new float[2]; public float lookW = 1, curl = .35f, spread, curlT = .35f, spreadT, minA = float.NaN, hl = 13, due = .5f, hip = 1.02f, live = .5f, hop, pyaw; public bool first = true; public Mano hand; public float[] traj; public List<Urto> imp = new List<Urto>(); public float lift;
  public float mf; bool on, mm, haveR; float rx, rz, ry, next, ox, oz, oy, hv, hy, hyk, lt, lw, tone = 1, B0 = -1; float[] ft; readonly float[] fp = new float[9], pq = new float[9], rr, rv, seed = { Rng.N(), Rng.N(), Rng.N() }, pd = new float[3];
  public Animatore(float scale = 1, bool lefty = false) { s = scale; mir = lefty; for (int i = 0; i < NB; i++) prevQ[i * 4 + 3] = 1; rr = new float[RD.Length * 3]; rv = new float[RD.Length * 3]; }
  public void Play(string n, float t = 0, float r = 1) { action = Clips[n]; at = t; rate = r; needInert = true; }
  public void Stop() { if (action != null) { action = null; needInert = true; } }
  // gesti di braccia e busto sopra la camminata; prese = mano che tocca davvero un punto (palla, coscia, compagno)
  public bool vicino; public Clip sovra; public float sat, sw, stieni = float.NaN; public float svel = .24f; readonly float[] ssg = new float[14]; readonly Posa ps = new Posa(); public class Presa { public float w, wt, v = 9; public readonly float[] p = new float[3], n = new float[3], f = new float[3], o = new float[3]; public bool on; } public readonly Presa[] presa = { new Presa(), new Presa() };
  public void Sovra(string n, float tieni = float.NaN) { var c = Clips[n]; if (sovra != null && sw > .05f) needInert = true; if (sovra != c || sw <= .02f) Array.Clear(ssg, 0, 14); svel = float.IsNaN(tieni) ? .24f : n[1] == 'N' ? .55f : n[1] == 'T' || n[1] == 'P' ? .26f : n.StartsWith("pCinque") ? .22f : .40f; sovra = c; sat = 0; stieni = tieni; }
  public void Molla() => stieni = float.NaN;
  void Sopra(float dt) {
    if (sovra == null) return; sat += dt; if (!float.IsNaN(stieni) && sat > stieni) sat = stieni + .0001f; bool via = action != null || sat > sovra.dur - .28f; sw = Cl(sw + (via ? -dt / (action != null ? .12f : svel + .04f) : dt / svel), 0, 1); if (sw <= 0 && via) { sovra = null; return; } Campiona(sovra, sat, ps, mir); float w = sw * sw * (3 - 2 * sw); var q = pose.q; var r = ps.q;
    for (int i = 1; i < 14; i++) { float g = i < 4 ? .8f * w : i < 6 ? .35f * w : w; int a = i * 4; float dp = q[a] * r[a] + q[a + 1] * r[a + 1] + q[a + 2] * r[a + 2] + q[a + 3] * r[a + 3]; if (ssg[i] == 0 || dp * ssg[i] < -.35f || g > .99f) ssg[i] = dp < 0 ? -1 : 1; float d = ssg[i], l = 0; for (int k = 0; k < 4; k++) { q[a + k] = q[a + k] * (1 - g) + r[a + k] * d * g; l += q[a + k] * q[a + k]; } l = 1 / Sqrt(l); for (int k = 0; k < 4; k++) q[a + k] *= l; }
  }
  public void Prendi(int k, float x, float y, float z, float nx, float ny, float nz, float fx, float fy, float fz, float w = 1, float v = 9) { var q = presa[k]; q.p[0] = x; q.p[1] = y; q.p[2] = z; q.n[0] = nx; q.n[1] = ny; q.n[2] = nz; q.f[0] = fx; q.f[1] = fy; q.f[2] = fz; q.wt = w; q.v = v; }
  public void Palmo(int k, float[] o) { int h = HA[k] * 3, m = M1[k]; Pos(m); m *= 3; var pn = PALM[k == 0 ? 'l' : 'r']; Rot(v3, 0, G, HA[k] * 4, pn[0], pn[1], pn[2]); for (int j = 0; j < 3; j++) { o[j] = P[h + j] * .3f + P[m + j] * .7f + v3[j] * .022f; o[3 + j] = v3[j]; } }
  void Prese(float dt) {
    for (int k = 0; k < 2; k++) {
      var q = presa[k]; { float so = sovra != null && svel > .3f ? sw * sw * sw : 1; q.w += (q.wt * so - q.w) * (1 - Exp(-dt * q.v)); } if (q.w < .012f) { q.on = false; continue; } float w = q.w; int i = HA[k], e = LA[k], h = i * 3; string s_ = k == 0 ? "l" : "r"; var pn = PALM[s_[0]]; int m = M1[k] * 3; float ox = Off[m], oy = Off[m + 1], oz = Off[m + 2], ol = 1 / Hyp(ox, oy, oz);
      float fl = 1 / Max(1e-5f, Hyp(q.f[0], q.f[1], q.f[2])), Fx = q.f[0] * fl, Fy = q.f[1] * fl, Fz = q.f[2] * fl, dn = q.n[0] * Fx + q.n[1] * Fy + q.n[2] * Fz, Nx = q.n[0] - dn * Fx, Ny = q.n[1] - dn * Fy, Nz = q.n[2] - dn * Fz;
      Between(b4, ox, oy, oz, Fx, Fy, Fz); Rot(v3, 0, b4, 0, pn[0], pn[1], pn[2]); float cx = v3[1] * Nz - v3[2] * Ny, cy = v3[2] * Nx - v3[0] * Nz, cz = v3[0] * Ny - v3[1] * Nx, an = Atan2(cx * Fx + cy * Fy + cz * Fz, v3[0] * Nx + v3[1] * Ny + v3[2] * Nz); Axq(a4, Fx, Fy, Fz, an); Mul(c4, 0, a4, 0, b4, 0); int g = i * 4; float d = c4[0] * G[g] + c4[1] * G[g + 1] + c4[2] * G[g + 2] + c4[3] * G[g + 3] < 0 ? -1 : 1, l = 0; for (int j = 0; j < 4; j++) { qh[j] = G[g + j] * (1 - w) + c4[j] * d * w; l += qh[j] * qh[j]; } l = 1 / Sqrt(l); for (int j = 0; j < 4; j++) qh[j] *= l;
      Rot(v3, 0, qh, 0, (ox * .7f) * s + pn[0] * .022f, (oy * .7f) * s + pn[1] * .022f, (oz * .7f) * s + pn[2] * .022f); float tx = P[h] + (q.p[0] - v3[0] - P[h]) * w, ty = P[h + 1] + (q.p[1] - v3[1] - P[h + 1]) * w, tz = P[h + 2] + (q.p[2] - v3[2] - P[h + 2]) * w; IK(UA[k], e, i, tx, ty, tz);
      Mul(a4, 0, G, e * 4, outp.q, g); for (int j = 0; j < 3; j++) a4[j] = -a4[j]; Mul(t4, 0, qh, 0, a4, 0); if (t4[3] < 0) for (int j = 0; j < 4; j++) t4[j] = -t4[j]; float ax = P[h] - P[e * 3], ay = P[h + 1] - P[e * 3 + 1], az = P[h + 2] - P[e * 3 + 2], al = 1 / Max(1e-5f, Hyp(ax, ay, az)); ax *= al; ay *= al; az *= al; float tw = 2 * Atan2(t4[0] * ax + t4[1] * ay + t4[2] * az, t4[3]); tw = Wrap(tw); { float fu = Cl((Abs(tw) - 1.6f) / 1.3f, 0, 1); tw *= .5f * (1 - fu * fu * (3 - 2 * fu)); } Axq(b4, ax, ay, az, tw); Pre(e, b4); for (int j = 0; j < 4; j++) G[g + j] = qh[j]; Pos(M1[k]);
    }
  }
  readonly float[] qh = new float[4];
  public void Hit(Urto u) { imp.Add(u); tone = Min(tone, 1 - u.soft); }
  bool Act(string p) => action != null && action.name.StartsWith(p);
  static float Wrap(float a) => Atan2(Sin(a), Cos(a));
  void Q_(int d, int sr, float g) { qB[d] = (raw[sr] * g - Mean[d]) * Scale[d] * QS; }
  // movimento intero ripreso da una partita vera: 30 pose al secondo, interpolate alla frequenza dello schermo
  public class Ripresa { public float S; public int n; public short[] q; public float[] r; } public Ripresa vero; public float vt;
  void Vero(ref float x, ref float z, ref float yaw) {
    var p = pose; float f = Max(0, Min(vero.n - 1.001f, vt * 30)); int i = (int)f, j = i + 1; float w = f - i, w2 = w * w, w3 = w2 * w, k0 = -.5f * w3 + w2 - .5f * w, k1 = 1.5f * w3 - 2.5f * w2 + 1, k2 = -1.5f * w3 + 2 * w2 + .5f * w, k3 = .5f * w3 - .5f * w2; int h = Math.Max(0, i - 1), l = Math.Min(vero.n - 1, j + 1); Cub(vero.q, h * 88, i * 88, j * 88, l * 88, w, false, p.q);
    float C(int k) => vero.r[h * 7 + k] * k0 + vero.r[i * 7 + k] * k1 + vero.r[j * 7 + k] * k2 + vero.r[l * 7 + k] * k3; x = C(0); z = C(2); yaw = C(3); p.pel[0] = p.pel[2] = 0; p.pel[1] = C(1); p.lift = Max(0, C(4)); p.con = (int)vero.r[(w < .5f ? i : j) * 7 + 5]; on = false; rx = x; rz = z; ry = yaw; haveR = true;
  }
  void MM(float dt, float x, float z, float yaw) {
    float S = s; var p = pose; var T = traj; if (!on) { on = true; if (!haveR) { rx = x; rz = z; ry = yaw; haveR = true; } next = 0; mf = -1; } next -= dt; float cy = Cos(ry), sy = Sin(ry);
    if (next <= 0 || mf < 0 || MEnd[(int)mf] - mf < 9) {
      next = .12f + Rng.N() * .06f; if (ft == null) { ft = new float[15]; ft[0] = .12f; ft[1] = .02f; ft[3] = -.12f; ft[4] = .02f; } for (int k = 0; k < 3; k++) { float dx_ = T[k * 3] - rx, dz_ = T[k * 3 + 1] - rz, h = T[k * 3 + 2] - ry; raw[k * 4] = (dx_ * cy - dz_ * sy) / S; raw[k * 4 + 1] = (dx_ * sy + dz_ * cy) / S; raw[k * 4 + 2] = Sin(h); raw[k * 4 + 3] = Cos(h); }
      for (int k = 0; k < 15; k++) raw[12 + k] = ft[k]; raw[27] = hip; for (int k = 0; k < 28; k++) qA[k] = (raw[k] - Mean[k]) * Scale[k] * QS;
      for (int k = 0; k < 3; k++) { Q_(k * 4, k * 4, -1); Q_(k * 4 + 1, k * 4 + 1, 1); Q_(k * 4 + 2, k * 4 + 2, -1); Q_(k * 4 + 3, k * 4 + 3, 1); } for (int o = 12; o <= 18; o += 6) for (int k = 0; k < 3; k++) { Q_(o + k, o + 3 + k, k > 0 ? 1 : -1); Q_(o + 3 + k, o + k, k > 0 ? 1 : -1); } Q_(24, 24, -1); Q_(25, 25, 1); Q_(26, 26, 1); Q_(27, 27, 1);
      if (Cerca(mf < 0 ? -1 : (int)Round(mf), mm, out int bi, out bool bm)) { mf = bi; mm = bm; needInert = true; } else if (mf < 0) mf = SegA[0];
    }
    mf = Min(mf + dt * 30, MEnd[(int)mf] - 1.01f); int i = (int)mf, j = i + 1; float w = mf - i; Cub(MQ, (i - 1 >= MStart[i] ? i - 1 : i) * 88, i * 88, j * 88, (j + 1 < MEnd[i] ? j + 1 : j) * 88, w, mm, p.q);
    int A = i * 7, C = j * 7, sg = mm ? -1 : 1; float L(int k) => MX[A + k] * (1 - w) + MX[C + k] * w; p.pel[0] = sg * L(0) / 8000; p.pel[1] = L(1) / 8000 * PK + PC; p.pel[2] = L(2) / 8000; p.lift = 0; int cc = MX[A + 6]; p.con = mm ? ((cc & 1) << 1) | (cc >> 1) : cc;
    float vx = sg * L(3) / 60000 * 30 * S, vz = L(4) / 60000 * 30 * S, vy = sg * L(5) / 40000 * 30; rx += (vx * cy + vz * sy) * dt; rz += (-vx * sy + vz * cy) * dt; ry += vy * dt;
    float dx = x - rx, dz = z - rz, d = Hyp(dx, dz), sp = Hyp(vx, vz), c = Min(d * (1 - Exp(-dt * 4.5f)), (.12f + (vicino ? .45f : 0) + sp * .32f) * dt), lim = vicino ? .2f : .45f; if (d > lim) c = Max(c, Min(d - lim, d > 2.5f ? 99 : (vicino ? 1.3f : 5.5f) * dt)); if (d > 1e-5f) { rx += dx / d * c; rz += dz / d * c; }
    float e = Wrap(yaw - ry), ey = e * (1 - Exp(-dt * 4)), my = (.25f + sp * .6f + Abs(vy) * .4f) * dt; ey = Cl(ey, -my, my); if (Abs(e) > .8f) ey = Sign(e) * Max(Abs(ey), Abs(e) - .8f); ry += ey;
  }
  // x,z = punto a terra; yaw = direzione; H = altezza salto. Coordinate di gioco (destrorse)
  public void Update(float dt, float x, float z, float yaw, float H, float[] target) {
    var p = pose; var o = outp;
    if (vero != null) { Vero(ref x, ref z, ref yaw); H = 1; needInert = false; }
    else if (traj != null && action == null) { MM(dt, x, z, yaw); x = rx; z = rz; yaw = ry; }
    else if (action != null) { at += dt * rate; Campiona(action, at, p, mir); if (traj != null) { if (on) { on = false; ox = rx - x; oz = rz - z; oy = Wrap(ry - yaw); } float k = Exp(-dt * Max(5, Min(40, 4 / Max(.03f, due)))); ox *= k; oz *= k; oy *= Exp(-dt * 7); x += ox; z += oz; yaw += oy; rx = x; rz = z; ry = yaw; haveR = true; } }
    else Campiona(Clips[stance], at += dt, p, mir);
    if (vero == null) Sopra(dt); float inv = dt > 1e-4f ? 1 / dt : 0;
    if (needInert && !first) {
      for (int i = 0; i < NB; i++) { int a = i * 4, b = i * 3; t4[0] = -p.q[a]; t4[1] = -p.q[a + 1]; t4[2] = -p.q[a + 2]; t4[3] = p.q[a + 3]; Mul(u4, 0, t4, 0, prevQ, a); if (u4[3] < 0) for (int k = 0; k < 4; k++) u4[k] = -u4[k]; float n = Hyp(u4[0], u4[1], u4[2]), g = n > 1e-6f ? 2 * Atan2(n, u4[3]) / n : 2; for (int k = 0; k < 3; k++) { offR[b + k] = u4[k] * g; offV[b + k] = Cl(vR[b + k], -9, 9) * .6f; } }
      for (int k = 0; k < 3; k++) { offP[k] = prevP[k] - p.pel[k]; offPV[k] = 0; }
    }
    needInert = false; { float y = hl, e = Exp(-y * dt); for (int i = 0; i < NB * 3; i++) { float j1 = offV[i] + offR[i] * y; offR[i] = e * (offR[i] + j1 * dt); offV[i] = e * (offV[i] - j1 * y * dt); } for (int i = 0; i < 3; i++) { float j1 = offPV[i] + offP[i] * y; offP[i] = e * (offP[i] + j1 * dt); offPV[i] = e * (offPV[i] - j1 * y * dt); } }
    for (int i = 0; i < NB; i++) {
      int a = i * 4, b = i * 3; float qx = offR[b], qy = offR[b + 1], qz = offR[b + 2], an = Hyp(qx, qy, qz); if (an > 1e-5f) { Axq(t4, qx / an, qy / an, qz / an, an); Mul(o.q, a, p.q, a, t4, 0); } else for (int k = 0; k < 4; k++) o.q[a + k] = p.q[a + k];
      if (inv > 0 && !first) { t4[0] = -prevQ[a]; t4[1] = -prevQ[a + 1]; t4[2] = -prevQ[a + 2]; t4[3] = prevQ[a + 3]; Mul(u4, 0, t4, 0, o.q, a); float g = u4[3] < 0 ? -2 : 2; for (int k = 0; k < 3; k++) vR[b + k] = u4[k] * g * inv; }
      for (int k = 0; k < 4; k++) prevQ[a + k] = o.q[a + k];
    }
    for (int k = 0; k < 3; k++) prevP[k] = o.pel[k] = p.pel[k] + offP[k];
    float S = s, cy = Cos(yaw), sy = Sin(yaw); lift = p.lift * H; P[0] = x + S * (o.pel[0] * cy + o.pel[2] * sy);
    foreach (var q in imp) if (q.kind == "land") hv += q.y * .95f; { float h = dt / 4; for (int k = 0; k < 4; k++) { hv += (-190 * hy - 19 * hv) * h; hy += hv * h; } hy = Max(-.085f, Min(.012f, hy)); hyk = lift > .02f || Act("dive") ? 0 : hy; }
    P[1] = S * o.pel[1] + lift + hyk; P[2] = z + S * (-o.pel[0] * sy + o.pel[2] * cy); Axq(t4, 0, 1, 0, yaw); Mul(G, 0, t4, 0, o.q, 0); for (int i = 1; i < NB; i++) { Mul(G, i * 4, G, Par[i] * 4, o.q, i * 4); Pos(i); }
    if (traj != null && action == null && vero == null) Vita(dt, cy, sy, S);
    if (vero == null) Phys(dt); if (target != null) Look(target, dt); Palmo();
    if (hand != null && hand.w > .01f) {
      var h = hand; bool air = p.lift > .01f; if ((h.kind != "hit" || Act("backhand") || Act("hipsave")) && h.kind != "hitL" && h.kind != "foot" && !air) { Pos(M1[0]); Pos(M1[1]); Contatto(h.kind, tmp3); float w = h.w, lim = .5f, dx = (h.p[0] - tmp3[0]) * .8f, dy = (h.p[1] - tmp3[1]) * .85f, dz = (h.p[2] - tmp3[2]) * .8f, hd = Hyp(dx, dz); if (hd > lim) { dx *= lim / hd; dz *= lim / hd; } dy = Cl(dy, -.42f, .06f); dx *= w; dy *= w; dz *= w; SalvaPiedi(); if (Act("dive")) dy = Max(dy, -.08f); for (int i = 0; i < NB; i++) { P[i * 3] += dx; P[i * 3 + 1] += dy; P[i * 3 + 2] += dz; } if (!Act("dive")) RimettiPiedi(); }
      Mani();
    }
    for (int k = 0; k < 2; k++) Piedi(k, ((p.con >> k) & 1) != 0 && p.lift < .01f, dt);
    Prese(dt); { float k = 1 - Exp(-dt * 16); curl += (curlT - curl) * k; spread += (spreadT - spread) * k; }
    foreach (var f in FING) { int i = f.i, pi = Par[i]; Axq(t4, f.ax[0], f.ax[1], f.ax[2], curl * f.k * (f.second ? 1.7f : 1.15f)); if (!f.second && spread != 0) { float g = Bones[i].EndsWith("l") ? -1 : 1; Axq(a4, f.pn[0], f.pn[1], f.pn[2], g * f.spread * spread); Mul(u4, 0, a4, 0, t4, 0); for (int k = 0; k < 4; k++) t4[k] = u4[k]; } Mul(G, i * 4, G, pi * 4, t4, 0); Pos(i); }
    if (traj != null) { if (ft == null) ft = new float[15]; float c = Cos(yaw), n = Sin(yaw), k = 1 - Exp(-dt * 30); for (int i = 0; i < 3; i++) { int b = (i == 0 ? BA[0] : i == 1 ? BA[1] : 0) * 3; float X = P[b], Y = P[b + 1], Z = P[b + 2]; if (!first && dt > 1e-4f) { float a = (X - fp[i * 3]) / dt / S, u = (Y - fp[i * 3 + 1]) / dt / S, d = (Z - fp[i * 3 + 2]) / dt / S; int q = i < 2 ? 6 + i * 3 : 12; ft[q] += (Cl(a * c - d * n, -9, 9) - ft[q]) * k; ft[q + 1] += (Cl(u, -9, 9) - ft[q + 1]) * k; ft[q + 2] += (Cl(a * n + d * c, -9, 9) - ft[q + 2]) * k; } if (i < 2) { float a = X - x, d = Z - z; ft[i * 3] = (a * c - d * n) / S; ft[i * 3 + 1] = Y / S; ft[i * 3 + 2] = (a * n + d * c) / S; } fp[i * 3] = X; fp[i * 3 + 1] = Y; fp[i * 3 + 2] = Z; } }
    first = false;
  }
  void SalvaPiedi() { for (int k = 0; k < 2; k++) for (int j = 0; j < 3; j++) F6[k * 3 + j] = P[FO[k] * 3 + j]; }
  void RimettiPiedi() { for (int k = 0; k < 2; k++) { IK(TH[k], CA[k], FO[k], F6[k * 3], F6[k * 3 + 1], F6[k * 3 + 2]); Pos(BA[k]); } }
  void Pos(int i) { int pi = Par[i], k = i * 3, j = pi * 3; Rot(P, k, G, pi * 4, Off[k] * s, Off[k + 1] * s, Off[k + 2] * s); P[k] += P[j]; P[k + 1] += P[j + 1]; P[k + 2] += P[j + 2]; }
  // da fermo: molleggio, peso da un piede all'altro, respiro
  void Vita(float dt, float cy, float sy, float S) {
    float mo = ft != null ? Hyp(ft[12], ft[14]) : 0, w = Max(0, 1 - mo / .9f); if (lt == 0) lt = Rng.N() * 60; lt += dt; float T = lt, L = live; var q = seed; lw += (w - lw) * (1 - Exp(-dt * 5)); hop = Max(0, hop - dt); float k = lw * S; if (k <= .02f) return;
    float f = 1.5f + q[0] * .7f, sh = (Sin(T * (1.1f + q[1] * .6f)) * .032f + Sin(T * (2.3f + q[2])) * .012f) * (.6f + L * .7f), bo = (Sin(T * f * 6.283f) * .5f + .5f) * -.026f * L * (.55f + .45f * Sin(T * .7f + q[1] * 9)), hp = hop > .2f ? -.07f * Sin((.42f - hop) / .22f * PI) : 0, dx = cy * sh * k, dz = -sy * sh * k, dy = (bo + hp) * k; SalvaPiedi();
    float a = Sin(T * (1.3f + q[2] * .5f) + 1) * .045f * k, b = (Sin(T * 1.9f + q[0] * 7) * .03f - hp * .9f) * k; Axq(a4, cy, 0, -sy, b); Axq(t4, 0, 1, 0, a); Mul(b4, 0, t4, 0, a4, 0); for (int i = 0; i < NB; i++) { P[i * 3] += dx; P[i * 3 + 1] += dy; P[i * 3 + 2] += dz; } for (int i = 1; i < 14; i++) Pre(i, b4); for (int i = 1; i < 14; i++) Pos(i);
    for (int n = 0; n < 2; n++) { int g = n == 0 ? 1 : -1; Axq(a4, cy, 0, -sy, (Sin(T * (1.7f + q[g > 0 ? 0 : 1]) + g * 2) * .07f - bo * 2.2f) * k); Pre(UA[n], a4); Pre(LA[n], a4); Pre(HA[n], a4); Axq(a4, cy, 0, -sy, Sin(T * (2.1f + q[2]) + g) * .06f * k); Pre(LA[n], a4); Pre(HA[n], a4); Pos(LA[n]); Pos(HA[n]); } RimettiPiedi();
  }
  // ragdoll attivo: ogni tratto del corpo e' un pendolo tenuto dai muscoli
  void Phys(float dt) {
    int N = RD.Length; var R = rr; var V = rv; tone += (1 - tone) * (1 - Exp(-dt * 3.2f)); var q = pq; float ax = 0, ay = 0, az = 0; if (!first && dt > 1e-4f) { float k = 1 - Exp(-dt * 22); for (int j = 0; j < 3; j++) { float v = (P[j] - q[j]) / dt, o = q[3 + j]; q[3 + j] += (Cl(v, -9, 9) - o) * k; q[6 + j] += (Cl((q[3 + j] - o) / dt, -26, 26) - q[6 + j]) * k; } ax = q[6]; ay = q[7]; az = q[8]; } for (int j = 0; j < 3; j++) q[j] = P[j];
    if (imp.Count > 0) { foreach (var u in imp) for (int n = 0; n < N; n++) { var D = RD[n]; float w = u.kind == "arms" ? D.arms : u.kind == "arm" ? D.arm : u.kind == "land" ? D.land : D.body; if (w == 0) continue; int a = D.i * 3, b = D.e * 3; float bx = P[b] - P[a], by = P[b + 1] - P[a + 1], bz = P[b + 2] - P[a + 2], l = 1 / (bx * bx + by * by + bz * bz + .02f); V[n * 3] += (by * u.z - bz * u.y) * l * w; V[n * 3 + 1] += (bz * u.x - bx * u.z) * l * w; V[n * 3 + 2] += (bx * u.y - by * u.x) * l * w; } imp.Clear(); }
    int sub = Math.Max(1, (int)Ceiling(dt * 240)); float h = dt / sub, g = action != null ? .35f : 1; for (int n = 0; n < N; n++) { var D = RD[n]; int a = D.i * 3, b = D.e * 3, o = n * 3; float bx = P[b] - P[a], by = P[b + 1] - P[a + 1], bz = P[b + 2] - P[a + 2], w = D.w * (.35f + .65f * tone), m = D.lag * g, tx = -(by * az - bz * ay) * m, ty = -(bz * ax - bx * az) * m, tz = -(bx * ay - by * ax) * m; for (int e = 0; e < sub; e++) { V[o] += (tx - w * w * R[o] - 2 * D.z * w * V[o]) * h; V[o + 1] += (ty - w * w * R[o + 1] - 2 * D.z * w * V[o + 1]) * h; V[o + 2] += (tz - w * w * R[o + 2] - 2 * D.z * w * V[o + 2]) * h; R[o] += V[o] * h; R[o + 1] += V[o + 1] * h; R[o + 2] += V[o + 2] * h; } float l = Hyp(R[o], R[o + 1], R[o + 2]); if (l > D.max) { float u = D.max / l; for (int j = 0; j < 3; j++) { R[o + j] *= u; V[o + j] *= .6f; } l = D.max; } if (l > .0015f) { Axq(a4, R[o] / l, R[o + 1] / l, R[o + 2] / l, l); foreach (int c in D.sub) Pre(c, a4); } }
    for (int i = 1; i < 14; i++) Pos(i);
  }
  void Look(float[] t, float dt) {
    int h = HEAD * 3; float dx = t[0] - P[h], dy = t[1] - P[h + 1] - .08f, dz = t[2] - P[h + 2]; Rot(v3, 0, G, SP3 * 4, 0, 0, 1); float by = Atan2(v3[0], v3[2]), a = Wrap(Atan2(dx, dz) - by), w = Abs(a) > 2.3f ? 0 : lookW, pt = Atan2(dy, Hyp(dx, dz)), cp = Asin(Cl(v3[1], -1, 1)); a = Cl(a, -1.15f, 1.15f) * w; Rot(v3, 0, G, HEAD * 4, 0, 0, 1); float hp = Asin(Cl(v3[1], -1, 1)), b = Max(-.6f, Min(Max(0, .62f - Max(0, hp - cp)), pt - cp * .5f + .05f)) * w, k = 1 - Exp(-dt * 10); { float mx = 4.2f * dt; look[0] += Cl((a - look[0]) * k, -mx, mx); look[1] += Cl((b - look[1]) * k, -mx * .7f, mx * .7f); } float yw = by + look[0];
    for (int e = 0; e < 2; e++) { int i = e == 0 ? NECK : HEAD; float f = e == 0 ? .4f : .6f; Axq(a4, 0, 1, 0, look[0] * f * (e == 1 ? 1.65f : 1)); Axq(t4, Cos(yw), 0, -Sin(yw), -look[1] * f * (e == 1 ? 1.5f : 1)); Mul(b4, 0, t4, 0, a4, 0); Pre(i, b4); } Pos(HEAD);
  }
  static float Ac(float v) => Acos(Cl(v, -1, 1));
  void IK(int a, int b, int c, float tx, float ty, float tz) {
    int A = a * 3, Bk = b * 3, Ck = c * 3; float abx = P[Bk] - P[A], aby = P[Bk + 1] - P[A + 1], abz = P[Bk + 2] - P[A + 2], cbx = P[Ck] - P[Bk], cby = P[Ck + 1] - P[Bk + 1], cbz = P[Ck + 2] - P[Bk + 2], l1 = Hyp(abx, aby, abz), l2 = Hyp(cbx, cby, cbz), acx = P[Ck] - P[A], acy = P[Ck + 1] - P[A + 1], acz = P[Ck + 2] - P[A + 2], lc = Hyp(acx, acy, acz), dx = tx - P[A], dy = ty - P[A + 1], dz = tz - P[A + 2], LL = l1 + l2, D0 = Hyp(dx, dy, dz), gam = a == TH[0] || a == TH[1] ? 1 : 0, da = LL * (gam > 0 ? .988f : .962f), mo_ = LL * (gam > 0 ? .0105f : .034f), l_ = Max(.15f * LL, D0 < da ? D0 : da + mo_ * (1 - Exp(-(D0 - da) / mo_)));
    float a0 = Ac((acx * abx + acy * aby + acz * abz) / (lc * l1)), b0 = Ac(-(abx * cbx + aby * cby + abz * cbz) / (l1 * l2)), a1 = Ac((l1 * l1 + l_ * l_ - l2 * l2) / (2 * l1 * l_)), b1 = Ac((l1 * l1 + l2 * l2 - l_ * l_) / (2 * l1 * l2)), nx = acy * abz - acz * aby, ny = acz * abx - acx * abz, nz = acx * aby - acy * abx;
    if (a == TH[0] || a == TH[1]) { float e = .15f * lc * l1; Rot(v3, 0, G, a * 4, -1, 0, 0); nx += v3[0] * e; ny += v3[1] * e; nz += v3[2] * e; float u = (nx * acx + ny * acy + nz * acz) / (lc * lc); nx -= acx * u; ny -= acy * u; nz -= acz * u; } float nl = Hyp(nx, ny, nz); if (nl < 1e-6f) return; nx /= nl; ny /= nl; nz /= nl;
    Axq(c4, nx, ny, nz, a1 - a0); Axq(d4, nx, ny, nz, b1 - b0); Between(e4, acx, acy, acz, dx, dy, dz); Mul(h4, 0, e4, 0, c4, 0); Mul(c4, 0, h4, 0, d4, 0); Pre(a, h4); Pre(b, c4); Pos(b); Pos(c);
  }
  void Piedi(int k, bool con, float dt) {
    var f = foot[k]; int i = FO[k], j = i * 3; int bj = BA[k] * 3; float a0 = P[bj], a1 = P[j + 1] - hyk, a2 = P[bj + 2], c0 = P[j], c2 = P[j + 2], gx = 0, gz = 0, W = 15;
    float alza = 0; const float DU = .19f;
    if (f.st > 0) { f.st -= dt; float u = Cl(1 - f.st / DU, 0, 1), e = u * u * (3 - 2 * u); f.off[0] = (f.sx - a0) * (1 - e); f.off[2] = (f.sz - a2) * (1 - e); f.v[0] = f.v[2] = 0; alza = .075f * Sin(PI * u) * s; if (f.st <= 0) { f.lock_ = con; f.p[0] = a0 + f.off[0]; f.p[2] = a2 + f.off[2]; } }
    else { if (con && lift < .02f) { if (!f.lock_) { f.lock_ = true; f.p[0] = a0 + f.off[0]; f.p[2] = a2 + f.off[2]; } gx = f.p[0] - a0; gz = f.p[2] - a2; W = 42; if (Hyp(gx, gz) > .17f && !(foot[1 - k].st > .06f) || Hyp(gx, gz) > .34f) { f.lock_ = false; f.st = DU; f.sx = a0 + f.off[0]; f.sz = a2 + f.off[2]; gx = f.off[0]; gz = f.off[2]; } } else f.lock_ = false;
      if (f.lock_ && f.st <= 0) { if (dt > 1e-4f) { f.v[0] = Cl((gx - f.off[0]) / dt, -4, 4); f.v[2] = Cl((gz - f.off[2]) / dt, -4, 4); } f.off[0] = gx; f.off[2] = gz; } else if (f.st <= 0) { float e = Exp(-W * dt); for (int q = 0; q < 3; q += 2) { float g = q == 0 ? gx : gz, x = f.off[q] - g, jj = (f.v[q] + W * x) * dt; f.v[q] = (f.v[q] - W * jj) * e; f.off[q] = g + (x + jj) * e; } } }
    if (B0 < 0) B0 = Jnt[BA[0] * 3 + 1] * s; float bs = Jnt[j + 1] * s, bl = P[BA[k] * 3 + 1] - hyk, up = Max(0, Max((float.IsNaN(minA) ? bs * .92f : minA) - a1, B0 * .9f - bl)); if (float.IsNaN(minA)) { f.up += (up - f.up) * (1 - Exp(-dt * 25)); up = f.up; }
    IK(TH[k], CA[k], i, c0 + f.off[0], a1 + up + alza, c2 + f.off[2]); Pos(BA[k]);
  }
  public void Radice(out float x, out float z, out float y) { x = haveR ? rx : float.NaN; z = rz; y = ry; }
  public bool InPasso(int k) => foot[k].st > 0;
  int Lato(bool altra) => (mir != (action != null && action.mirror)) != altra ? 0 : 1;
  public void Contatto(string kind, float[] o) {
    if (kind == "foot") { int n = Lato(false); for (int k = 0; k < 3; k++) o[k] = P[FO[n] * 3 + k] * .5f + P[BA[n] * 3 + k] * .5f; return; }
    if (kind == "hit" || kind == "hitL") { int n = Lato(kind == "hitL"); for (int k = 0; k < 3; k++) o[k] = P[HA[n] * 3 + k] * .25f + P[M1[n] * 3 + k] * .75f; return; }
    if (kind == "set") { for (int k = 0; k < 3; k++) o[k] = (P[M1[0] * 3 + k] + P[M1[1] * 3 + k]) / 2; return; }
    for (int k = 0; k < 3; k++) o[k] = (P[LA[0] * 3 + k] * .3f + P[HA[0] * 3 + k] * .7f + P[LA[1] * 3 + k] * .3f + P[HA[1] * 3 + k] * .7f) / 2;
  }
  // palmo pieno sulla palla
  void Palmo() {
    if (action == null) return; var h = hand; float w = 0; int s0 = 0, s1 = -1; var d = pd; bool blk = Act("block") || Act("swing") || Act("joust");
    if (blk) { w = Cl(lift / .16f, 0, 1); w = w * w * (3 - 2 * w); s0 = 0; s1 = 1; d[0] = Sin(pyaw) * .94f; d[1] = -.34f; d[2] = Cos(pyaw) * .94f; } else if (h != null && (h.kind == "hit" || h.kind == "hitL") && h.dir != null) { w = Min(1, h.w * 1.6f); s0 = s1 = Lato(h.kind == "hitL"); for (int k = 0; k < 3; k++) d[k] = h.dir[k]; }
    if (w < .01f) return; for (int q = s0; q <= s1; q++) { int i = HA[q], e = LA[q]; var pn = PALM[q == 0 ? 'l' : 'r']; Rot(v3, 0, G, i * 4, pn[0], pn[1], pn[2]); float x = v3[1] * d[2] - v3[2] * d[1], y = v3[2] * d[0] - v3[0] * d[2], z = v3[0] * d[1] - v3[1] * d[0], sn = Hyp(x, y, z), an = Atan2(sn, v3[0] * d[0] + v3[1] * d[1] + v3[2] * d[2]) * w; if (an < .01f) continue; float fx = P[i * 3] - P[e * 3], fy = P[i * 3 + 1] - P[e * 3 + 1], fz = P[i * 3 + 2] - P[e * 3 + 2], fl = 1 / Hyp(fx, fy, fz); fx *= fl; fy *= fl; fz *= fl; if (sn < .05f) { x = fx; y = fy; z = fz; } else { x /= sn; y /= sn; z /= sn; } Axq(a4, x, y, z, an); float tw = 2 * Atan2(a4[0] * fx + a4[1] * fy + a4[2] * fz, a4[3]); Pre(i, a4); Axq(b4, fx, fy, fz, Wrap(tw) * .55f); Pre(e, b4); }
  }
  void Mani() {
    var h = hand; float w = h.w; var c = tmp3; if (h.kind == "foot") { Contatto("foot", c); int n = Lato(false), i = FO[n], k = i * 3; for (int j = 0; j < 4; j++) b4[j] = G[i * 4 + j]; IK(TH[n], CA[n], i, P[k] + Cl((h.p[0] - c[0]) * w, -.3f, .3f), P[k + 1] + Cl((h.p[1] - c[1]) * w, -.3f, .3f), P[k + 2] + Cl((h.p[2] - c[2]) * w, -.3f, .3f)); for (int j = 0; j < 4; j++) G[i * 4 + j] = b4[j]; Pos(BA[n]); return; }
    Pos(M1[0]); Pos(M1[1]); bool pl = h.kind == "plat"; for (int it = 0; it < (pl ? 2 : 1); it++) { float wk = it > 0 ? w * w : w; Contatto(h.kind, c); float dx = (h.p[0] - c[0]) * wk, dy = (h.p[1] - c[1]) * w, dz = (h.p[2] - c[2]) * w, l = Hyp(dx, dy, dz), mx = .6f; if (l > mx) { dx *= mx / l; dy *= mx / l; dz *= mx / l; } int s0 = 0, s1 = 1; if (h.kind == "hit" || h.kind == "hitL") s0 = s1 = Lato(h.kind == "hitL");
      for (int q = s0; q <= s1; q++) { int i = HA[q], k = i * 3; for (int j = 0; j < 4; j++) b4[j] = G[i * 4 + j]; IK(UA[q], LA[q], i, P[k] + dx, P[k + 1] + dy, P[k + 2] + dz); if (!pl) for (int j = 0; j < 4; j++) G[i * 4 + j] = b4[j]; else Mul(G, i * 4, G, LA[q] * 4, outp.q, i * 4); } }
  }
}

// repertorio dei gesti e punto di contatto naturale di ognuno
public struct Punto { public float x, y, z, lift; }
public static class Gesti {
  static readonly HashSet<string> SYM = new HashSet<string>("bump bump3 bump5 bump6 dig dig3 dig6 digH digH2 tomahawk tomahawk2 dive dive1 dive2 pancake sprawl jdive kick block block3 blockP blockS blockB blockDL set2 setrun setB".Split(' ')), ONE = new HashSet<string>("dive1 jdive pancake una".Split(' '));
  public static readonly Dictionary<string, string[]> VAR = new Dictionary<string, string[]>(); public static readonly Dictionary<string, string> KIND = new Dictionary<string, string>(), BASE = new Dictionary<string, string>(); public static readonly Dictionary<string, Punto> CONTACT = new Dictionary<string, Punto>();
  static void V(string n, string l, bool m = false) { var o = new List<string>(); foreach (var x in l.Split(' ')) { o.Add(x); if (m && SYM.Contains(x)) o.Add(x + "~"); } VAR[n] = o.ToArray(); }
  static string Radice0(string v) { v = v.Replace("~", ""); int h = v.IndexOf('#'); return h == 4 && v.StartsWith("dive") ? v.Substring(5, v.Length - 7) : v; }
  public static string BaseOf(string n) { int h = n.IndexOf('#'); return Base1(h > 0 ? n.Substring(0, h) : n); } static string Base1(string n) => n == "rollshot" ? "spike" : n == "digH" ? n : n.Length > 1 && char.IsUpper(n[n.Length - 1]) && char.IsUpper(n[n.Length - 2]) ? n.Substring(0, n.Length - 2) : n.Length > 1 && char.IsUpper(n[n.Length - 1]) ? n.Substring(0, n.Length - 1) : n;
  static string K0(string n) { switch (n) { case "bump": case "dig": case "dive": return "plat"; case "digH": case "set": case "jset": case "block": return "set"; case "spike": case "tip": case "serve": return "hit"; case "kick": return "foot"; } return null; }
  public static void Init() {
    Clips["fakeq"] = Clips["quick"].Copy("fakeq", false); foreach (var n in SYM) Clips[n + "~"] = Clips[n].Copy(n + "~", true);
    V("bump", "bump bump2 bump3 bump4 bump5 bump6 bumpL bumpR bumpLL bumpRR", true); V("dig", "dig dig2 dig3 dig6 digL digR digLL digRR", true); V("digH", "digH digH2 tomahawk tomahawk2", true); V("dive", "dive dive1 dive2 sprawl jdive", true); V("diveP", "pancake", true); V("kick", "kick", true); V("set", "set set2 set3 setrun", true); V("setB", "setB", true); V("jset", "jset jset2"); V("jsetB", "jsetB"); V("jsetO", "una"); V("jsetD", "dump dumpR"); V("spike", "spike spike2 spike3 spike4 spike5"); V("spikeQ", "quick"); V("spikeP", "pipe"); V("spikeS", "slide"); V("spikeO", "oos"); V("spikeX", "spikeX spikeL spikeC spikeW rollshot"); V("tip", "tip tip2"); V("serve", "serve serve3 serve2"); V("serveJ", "jtop jhyb jfloat"); V("block", "block block2 block3 blockP blockDL blockL blockR", true); V("blockM", "swingL swingR blockL blockR"); V("blockR", "blockS blockB", true); V("blockJ", "joust"); V("fake", "fakeq fake");
    { var agg = new Dictionary<string, List<string>>(); foreach (var k in Clips.Keys) { int h = k.IndexOf('#'); if (h < 0) continue; var g = k.Substring(0, h); if (!agg.TryGetValue(g, out var l)) agg[g] = l = new List<string>(); l.Add(k); } foreach (var g in agg) { var l = VAR.TryGetValue(g.Key, out var o0) && g.Key != "bump" && g.Key != "dig" ? new List<string>(o0) : new List<string>(); l.AddRange(g.Value); VAR[g.Key] = l.ToArray(); } if (agg.TryGetValue("block", out var bm)) VAR["blockM"] = bm.ToArray(); }
    Animatore.Tabelle(); var p2 = new Posa(); var o = new float[3]; foreach (var n in VAR.Keys) foreach (var v in VAR[n]) { if (!BASE.ContainsKey(v)) BASE[v] = BaseOf(n); if (CONTACT.ContainsKey(v)) continue; var c = Clips[v]; var kd = K0(BaseOf(n)); if (kd != null) KIND[v] = ONE.Contains(Radice0(v)) ? "hit" : v == "dump" ? "hitL" : kd; var a = new Animatore(1) { lookW = 0, minA = -9 }; a.Play(v, c.TC, 0); a.Update(.016f, 0, 0, 0, 0, null); a.Contatto(KIND.TryGetValue(v, out var kk) ? kk : "hit", o); Animatore.Campiona(c, c.TC, p2, false); CONTACT[v] = new Punto { x = o[0], y = o[1], z = o[2], lift = p2.lift }; } foreach (var v in VAR["fake"]) CONTACT[v] = CONTACT["spike"]; foreach (var n in new[] { "bump", "dig" }) if (!CONTACT.ContainsKey(n)) { CONTACT[n] = CONTACT[n + "#1100"]; BASE[n] = n; KIND[n] = "plat"; }
  }
  static float R(Clip c, float t, int k) { float f = Max(0, Min(c.n - 1.001f, t * c.fps)); int i = (int)f, a = i * 6 + k; float w = f - i; return (c.r[a] * (1 - w) + c.r[a + 6] * w) / 4000; }
  public static void Passi(string v, float t0, float t1, bool mir, out float x, out float z) { var c = Clips[v]; float s = mir != c.mirror ? -1 : 1; x = (R(c, t1, 3) - R(c, t0, 3)) * s; z = R(c, t1, 4) - R(c, t0, 4); }
  static readonly Dictionary<string, float[]> CW = new Dictionary<string, float[]>();
  static float[] Cw(string v) { if (CW.TryGetValue(v, out var W)) return W; var c = Clips[v]; W = new float[c.n]; var sp = new float[c.n]; for (int i = 0; i < c.n; i++) { int a = Math.Max(0, i - 1) * 6, b = Math.Min(c.n - 1, i + 1) * 6; float dx = c.r[b + 3] - c.r[a + 3], dz = c.r[b + 4] - c.r[a + 4], q = Sqrt(dx * dx + dz * dz) / 4000 * c.fps / 2; int con = c.con[i]; bool air = c.r[i * 6 + 5] > 300; sp[i] = .12f + q * .9f + (air ? 1.3f : con == 3 ? 0 : con != 0 ? .35f : .9f); } for (int i = 1; i < c.n; i++) { float q = 0; for (int k = -5; k <= 5; k++) q += sp[Math.Max(0, Math.Min(c.n - 1, i + k))]; W[i] = W[i - 1] + q / 11; } return CW[v] = W; }
  public static float Prog(string v, float t0, float t1, float t) { var W = Cw(v); float g(float x) { float f = Max(0, Min(W.Length - 1.001f, x * Clips[v].fps)); int i = (int)f; return W[i] + (W[i + 1] - W[i]) * (f - i); } float a = g(t0), b = g(t1); return b - a < .05f ? Min(1, Max(0, (t - t0) / Max(.01f, t1 - t0))) : (g(t) - a) / (b - a); }
}
}
