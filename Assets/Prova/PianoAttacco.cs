using System;

namespace Nove.Prova
{
    // Tempi in secondi. I fotogrammi della registrazione partono da zero.
    public readonly struct PianoAttacco
    {
        public readonly int Indice, Passi;
        public readonly double Inizio, Stacco, Tocco, Atterraggio, Fine;

        PianoAttacco(int indice, int passi, double tc, double fps, int stacco,
            int colpo, int terra, double durata)
        {
            Indice = indice;
            Passi = passi;
            Tocco = tc;
            Inizio = tc - colpo / fps;
            Stacco = tc - (colpo - stacco) / fps;
            Atterraggio = tc + (terra - colpo) / fps;
            Fine = tc + (durata - colpo / fps);
        }

        // Preferisce quattro passi. Le alternative sono altre riprese integrali.
        // A parità di passi, sceglie quella con meno attesa prima della partenza.
        public static bool Considera(ref PianoAttacco scelta, int indice, int passi,
            double adesso, double tc, double fps, double durata, int stacco, int colpo, int terra)
        {
            if (indice < 0 || passi < 1 || passi > 4 || !(fps > 0) || !(durata > 0)
                || double.IsInfinity(fps) || double.IsInfinity(durata)
                || !(tc > adesso) || double.IsInfinity(tc) || double.IsInfinity(adesso)
                || stacco <= 0 || colpo <= stacco || terra <= colpo || terra / fps >= durata)
                return false;
            var p = new PianoAttacco(indice, passi, tc, fps, stacco, colpo, terra, durata);
            if (p.Inizio + 1e-7 < adesso || passi < scelta.Passi ||
                (passi == scelta.Passi && p.Inizio >= scelta.Inizio)) return false;
            scelta = p;
            return true;
        }

        // Non si modifica il tempo di volo. Quota del baricentro rispetto allo stacco,
        // con dislivello misurato tra stacco e primo contatto al ritorno.
        public double Quota(double t, double dislivello)
        {
            double volo = Atterraggio - Stacco;
            if (!(volo > 0 && t >= Stacco && t <= Atterraggio))
                throw new ArgumentOutOfRangeException(nameof(t));
            double u = t - Stacco;
            return dislivello * u / volo + 4.905 * u * (volo - u);
        }

        public bool ConsenteIK(double t, double metri)
        {
            return Passi > 0 && Math.Abs(t - Tocco) <= .080000001 && metri >= 0 && metri <= .05;
        }
    }
}
