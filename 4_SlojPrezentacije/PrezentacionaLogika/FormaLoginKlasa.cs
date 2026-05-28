using KlasePodataka;
using KlasePodataka.Entiteti;

namespace PrezentacionaLogika
{
    public class FormaLoginKlasa
    {
        private string _stringKonekcije;
        public string KorisnickoIme { get; set; }
        public string Sifra { get; set; }

        public FormaLoginKlasa(string konekcija) { _stringKonekcije = konekcija; }

        public bool VazeciKorisnik()
        {
            var korisnik = new SPKorisnikDBKlasa(_stringKonekcije).DajKorisnikaPoKorisnickomImenu(KorisnickoIme);
            return korisnik != null && korisnik.Lozinka == Sifra;
        }

        public KorisnikKlasa DajKorisnika()
            => new SPKorisnikDBKlasa(_stringKonekcije).DajKorisnikaPoKorisnickomImenu(KorisnickoIme);
    }
}
