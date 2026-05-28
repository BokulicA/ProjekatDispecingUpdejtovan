using KlasePodataka;
using KlasePodataka.Entiteti;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaKamionUnosKlasa
    {
        private string _konekcija;
        public FormaKamionUnosKlasa(string konekcija) { _konekcija = konekcija; }

        public bool Snimi(string registracija, string marka, decimal nosivost, out string poruka)
        {
            var k = new KamionKlasa { Registracija = registracija, Marka = marka, Nosivost = nosivost };
            var bl = new KamionPoslovnaKlasa();
            if (!bl.Validiraj(k, out poruka)) return false;
            bool ok = new SPKamionDBKlasa(_konekcija).DodajKamion(k);
            poruka = ok ? "Kamion je uspesno sacuvan." : "Greska pri cuvanju kamiona.";
            return ok;
        }
    }
}
