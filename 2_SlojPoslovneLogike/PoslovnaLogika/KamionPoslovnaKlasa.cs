using KlasePodataka.Entiteti;

namespace PoslovnaLogika
{
    public class KamionPoslovnaKlasa
    {
        private readonly DispecingPravilaKlasa _pravila;
        public KamionPoslovnaKlasa() { _pravila = new DispecingPravilaKlasa(); }

        public bool Validiraj(KamionKlasa k, out string poruka)
        {
            poruka = string.Empty;
            if (k == null || string.IsNullOrWhiteSpace(k.Registracija)) { poruka = "Registracija je obavezna."; return false; }
            if (string.IsNullOrWhiteSpace(k.Marka)) { poruka = "Marka je obavezna."; return false; }
            try {
                int min = _pravila.MinimalanBrojKarakteraRegistracije();
                int max = _pravila.MaksimalanBrojKarakteraRegistracije();
                if (k.Registracija.Trim().Length < min || k.Registracija.Trim().Length > max)
                { poruka = _pravila.PorukaRegistracija(); return false; }
                decimal minN = _pravila.MinimalnaNosivost();
                decimal maxN = _pravila.MaksimalnaNosivost();
                if (k.Nosivost < minN || k.Nosivost > maxN)
                { poruka = _pravila.PorukaNosivost(); return false; }
            } catch {
                if (k.Registracija.Trim().Length < 5) { poruka = "Registracija mora imati najmanje 5 karaktera."; return false; }
                if (k.Nosivost <= 0) { poruka = "Nosivost mora biti veca od nule."; return false; }
            }
            return true;
        }
    }
}
