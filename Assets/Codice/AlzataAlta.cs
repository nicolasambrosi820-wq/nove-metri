using System;

namespace Nove
{
    // Esercizio su una partita appena creata. Usa la fisica, il muro e i comandi
    // della partita normale. Nessun cambio al tempo delle alzate in partita libera.
    public partial class Partita
    {
        public Giocatore AlzataAlta(float x, float z, float bx, float by, float bz)
        {
            if (t != 0 || state != "pre" || reg != null || !User || carriera)
                throw new InvalidOperationException("Serve una nuova partita in modalità squadra.");
            if (!(Math.Abs(x) < 6 && z > 2 && z < 7 && Math.Abs(bx) < 4.4f &&
                  by > NET + R && by < 3.8f && bz > .35f && bz < 2))
                throw new ArgumentOutOfRangeException(nameof(bx));
            var h = team[0].P[1];
            if (h.d.mancino) throw new InvalidOperationException("Prova disponibile per destri.");
            ev.Clear();
            foreach (var p in P) { p.emo = p.posa = p.sov = null; p.posaN = null; }
            state = "rally";
            side = 0;
            touch = 2;
            rally = 2;
            setQ = quality = .9f;
            att = h;
            last = setter = team[0].P[0];
            float[] origine = { .65f, 2.26f, 1.15f };
            float[] punto = { bx, by, bz };
            const float durata = 105f/60;
            h.x = h.px = h.tx = x;
            h.z = h.pz = h.tz = z;
            h.yaw = h.pyw = MathF.PI;
            h.cx = float.NaN;
            setter.x = setter.px = setter.tx = origine[0];
            setter.z = setter.pz = setter.tz = origine[2]+.35f;
            Fly(origine,punto,durata,"set",1.5f);
            MuoviPalla();
            var o = new Opzione { p=h, k="sx", x=bx, z=bz, T=durata, ap=new[]{x,z} };
            h.task = new Compito { tipo="att", kind="spike", o=o, bp=punto, tc=durata, q=setQ, go=true };
            var azione = Start(h,"spike",durata,punto,MathF.PI,"spike");
            azione.sty = true;
            azione.end = 165f/60;
            SetCtrl(h);
            Difesa(1);
            PianoMuro(1,-bx,o,durata);
            return h;
        }
    }
}
