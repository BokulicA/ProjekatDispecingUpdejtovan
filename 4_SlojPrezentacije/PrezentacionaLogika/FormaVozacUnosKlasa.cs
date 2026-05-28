using KlasePodataka;
using KlasePodataka.Entiteti;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaVozacUnosKlasa
    {
        private string _konekcija;
        public FormaVozacUnosKlasa(string konekcija) { _konekcija = konekcija; }

        public bool Snimi(string ime, string prezime, string telefon, out string poruka)
        {
            var v = new VozacKlasa { Ime = ime, Prezime = prezime, BrojTelefona = telefon };
            var bl = new VozacPoslovnaKlasa();
            if (!bl.Validiraj(v, out poruka)) return false;
            bool ok = new SPVozacDBKlasa(_konekcija).DodajVozaca(v);
            poruka = ok ? "Vozac je uspesno sacuvan." : "Greska pri cuvanju vozaca.";
            return ok;
        }
    }
}
