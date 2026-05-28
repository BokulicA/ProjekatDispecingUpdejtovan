using System.Data;
using DBUtils;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class KorisnikDBKlasa : TabelaKlasa
    {
        public KorisnikDBKlasa(KonekcijaKlasa konekcija) : base(konekcija, "Korisnik") { }

        private static string E(string s) => s == null ? "" : s.Replace("'", "''");

        public DataSet DajSve() => DajPodatke("SELECT * FROM Korisnik ORDER BY Prezime, Ime");
        public DataSet DajPoID(int id) => DajPodatke($"SELECT * FROM Korisnik WHERE KorisnikID = {id}");
        public DataSet DajPoKorisnickomImenu(string km) => DajPodatke($"SELECT * FROM Korisnik WHERE KorisnickoIme = N'{E(km)}'");

        public bool Dodaj(KorisnikKlasa k) => IzvrsiAzuriranje(
            $"INSERT INTO Korisnik(Ime,Prezime,KorisnickoIme,Lozinka,TipKorisnika) VALUES(N'{E(k.Ime)}',N'{E(k.Prezime)}',N'{E(k.KorisnickoIme)}',N'{E(k.Lozinka)}',N'{E(k.TipKorisnika)}')");

        public bool Izmeni(int id, KorisnikKlasa k) => IzvrsiAzuriranje(
            $"UPDATE Korisnik SET Ime=N'{E(k.Ime)}',Prezime=N'{E(k.Prezime)}',KorisnickoIme=N'{E(k.KorisnickoIme)}',Lozinka=N'{E(k.Lozinka)}' WHERE KorisnikID={id}");

        public bool Obrisi(int id) => IzvrsiAzuriranje($"DELETE FROM Korisnik WHERE KorisnikID={id}");
    }
}
