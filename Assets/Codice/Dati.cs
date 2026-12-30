// Dati binari del gioco: scheletro e movimenti veri. Nessuna dipendenza da Unity: si prova anche fuori.
using System; using System.Collections.Generic; using System.IO;
namespace Nove {
public class Clip { public string name; public int n; public bool loop, mirror; public float fps = 60, tc, air0, air1, h, toss, vx, vz, dur; public byte[] con; public short[] q, r; public bool HasAir => !float.IsNaN(air0); public float TC => float.IsNaN(tc) ? 0 : tc;
  public Clip Copy(string nn, bool mir) { var c = (Clip)MemberwiseClone(); c.name = nn; c.mirror = mir; return c; } }
public static class Dati {
  public const int NB = 22; public const float FPS = 60; public static int NBF; public static float PK, PC; public static string[] Bones; public static int[] Par; public static float[] Jnt, Off; public static readonly Dictionary<string, int> B = new Dictionary<string, int>();
  public static readonly Dictionary<string, Clip> Clips = new Dictionary<string, Clip>();
  public static int MN; public static int[] SegA, SegN, MEnd, MStart; public static float[] Mean, Scale; public static short[] MQ, MX, MF; public static bool Ready;
  static short[] Sh(BinaryReader r, int n) { var b = r.ReadBytes(n * 2); var o = new short[n]; Buffer.BlockCopy(b, 0, o, 0, b.Length); return o; }
  public static void Load(byte[] data) {
    if (Ready) return; var r = new BinaryReader(new MemoryStream(data)); NBF = r.ReadInt32(); PK = r.ReadSingle(); PC = r.ReadSingle(); Bones = new string[NBF]; Par = new int[NBF]; Jnt = new float[NBF * 3]; Off = new float[NBF * 3];
    for (int i = 0; i < NBF; i++) { Bones[i] = r.ReadString(); B[Bones[i]] = i; Par[i] = r.ReadInt32(); for (int k = 0; k < 3; k++) { Jnt[i * 3 + k] = r.ReadSingle(); Off[i * 3 + k] = Jnt[i * 3 + k] - (Par[i] >= 0 ? Jnt[Par[i] * 3 + k] : 0); } }
    int nc = r.ReadInt32(); for (int i = 0; i < nc; i++) { var c = new Clip { name = r.ReadString(), n = r.ReadInt32(), fps = r.ReadSingle(), loop = r.ReadInt32() == 1, tc = r.ReadSingle(), air0 = r.ReadSingle(), air1 = r.ReadSingle(), h = r.ReadSingle(), toss = r.ReadSingle(), vx = r.ReadSingle(), vz = r.ReadSingle() }; var s = r.ReadString(); c.con = new byte[c.n]; for (int k = 0; k < c.n; k++) c.con[k] = (byte)(s[k] - '0'); c.q = Sh(r, c.n * NB * 4); c.r = Sh(r, c.n * 6); c.dur = c.loop ? c.n / c.fps : (c.n - 1) / c.fps; Clips[c.name] = c; }
    MN = r.ReadInt32(); int ns = r.ReadInt32(); SegA = new int[ns]; SegN = new int[ns]; MEnd = new int[MN]; MStart = new int[MN]; for (int i = 0; i < ns; i++) { SegA[i] = r.ReadInt32(); SegN[i] = r.ReadInt32(); for (int k = 0; k < SegN[i]; k++) { MEnd[SegA[i] + k] = SegA[i] + SegN[i]; MStart[SegA[i] + k] = SegA[i]; } }
    Mean = new float[28]; Scale = new float[28]; for (int i = 0; i < 28; i++) Mean[i] = r.ReadSingle(); for (int i = 0; i < 28; i++) Scale[i] = r.ReadSingle(); MQ = Sh(r, MN * 88); MX = Sh(r, MN * 7); MF = Sh(r, MN * 28);
    Ready = true; Gesti.Init();
  }
}
}
