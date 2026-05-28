using KlasePodataka.Entiteti;

namespace PoslovnaLogika
{
    public class TransportniNalogPoslovnaKlasa
    {
        public bool ValidirajKreiranje(TransportniNalogKlasa n, string tipKorisnika, out string poruka)
        {
            poruka = string.Empty;
            if (string.IsNullOrWhiteSpace(n.Naziv)) { poruka = "Naziv naloga je obavezan."; return false; }
            if (string.IsNullOrWhiteSpace(n.PolaznaDestinacija)) { poruka = "Polazna destinacija je obavezna."; return false; }
            if (string.IsNullOrWhiteSpace(n.KrajnjaDestinacija)) { poruka = "Krajnja destinacija je obavezna."; return false; }
            if (n.Nosivost <= 0) { poruka = "Nosivost mora biti veca od nule."; return false; }
            if (tipKorisnika != "Klijent") { poruka = "Samo klijent moze kreirati transportni nalog."; return false; }
            return true;
        }

        public bool ValidirajDodelu(string tipKorisnika, out string poruka)
        {
            poruka = string.Empty;
            if (tipKorisnika != "Dispečer") { poruka = "Samo dispecer moze dodeliti nalog."; return false; }
            return true;
        }

        public bool ProveraNosivosti(decimal nosivostNaloga, decimal nosivostKamiona, out string poruka)
        {
            poruka = string.Empty;
            if (nosivostKamiona < nosivostNaloga)
            { poruka = $"Nosivost kamiona ({nosivostKamiona} t) je manja od nosivosti naloga ({nosivostNaloga} t)."; return false; }
            return true;
        }
    }
}
