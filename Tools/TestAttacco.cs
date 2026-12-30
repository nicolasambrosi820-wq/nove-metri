using System;
using Nove.Prova;

public static class TestAttacco
{
    static int n;
    static void Check(bool ok)
    {
        if (!ok) throw new Exception("Test fallito " + (n+1));
        n++;
    }
    public static int Run()
    {
        n = 0;
        PianoAttacco p = default;
        Check(!PianoAttacco.Considera(ref p,0,4,0,1.9,60,3,102,120,138));
        Check(PianoAttacco.Considera(ref p,1,2,0,1.9,60,3,72,90,108));
        Check(p.Indice == 1 && Math.Abs(p.Inizio - .4) < 1e-8);
        p = default;
        Check(PianoAttacco.Considera(ref p,1,2,0,2,60,3,72,90,108));
        Check(PianoAttacco.Considera(ref p,0,4,0,2,60,3,102,120,138));
        Check(p.Inizio == 0 && p.Fine == 3 && p.Stacco == 1.7 && p.Atterraggio == 2.3);
        Check(Math.Abs(p.Quota(2,0)-.44145) < 1e-8);
        Check(Math.Abs(p.Quota(2.3,-.13)+.13) < 1e-8);
        Check(p.ConsenteIK(1.92,.05) && p.ConsenteIK(2.08,.05));
        Check(!p.ConsenteIK(2.081,.04) && !p.ConsenteIK(2,.05001));
        p = default;
        Check(!PianoAttacco.Considera(ref p,0,4,0,2,60,3,120,120,138));
        Check(!PianoAttacco.Considera(ref p,0,4,0,2,60,2.2,102,120,138));
        Check(!PianoAttacco.Considera(ref p,0,4,0,2,double.NaN,3,102,120,138));
        Check(p.Passi == 0 && !p.ConsenteIK(0,0));
        return n;
    }
}
