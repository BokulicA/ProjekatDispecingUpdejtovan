using KlasePodataka.Entiteti;

namespace PoslovnaLogika
{
    public class VozacPoslovnaKlasa
    {
        private readonly DispecingPravilaKlasa _pravila;
        public VozacPoslovnaKlasa() { _pravila = new DispecingPravilaKlasa(); }

        public bool Validiraj(VozacKlasa v, out string poruka)
        {
            poruka = string.Empty;
            if (v == null) { poruka = "Podaci o vozacu nisu prosledjeni."; return false; }
            if (string.IsNullOrWhiteSpace(v.Ime)) { poruka = "Ime vozaca je obavezno."; return false; }
            if (string.IsNullOrWhiteSpace(v.Prezime)) { poruka = "Prezime vozaca je obavezno."; return false; }
            if (string.IsNullOrWhiteSpace(v.BrojTelefona)) { poruka = "Broj telefona je obavezan."; return false; }
            try {
                int min = _pravila.MinimalanBrojCifaraTelefona();
                int max = _pravila.MaksimalanBrojCifaraTelefona();
                string tel = v.BrojTelefona.Trim();
                if (tel.Length < min || tel.Length > max) { poruka = _pravila.PorukaBrojTelefona(); return false; }
            } catch {
                if (v.BrojTelefona.Trim().Length < 9) { poruka = "Broj telefona mora imati najmanje 9 cifara."; return false; }
            }
            return true;
        }
    }
}
