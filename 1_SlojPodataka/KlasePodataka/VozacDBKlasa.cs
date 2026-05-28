using System.Data;
using DBUtils;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class VozacDBKlasa : TabelaKlasa
    {
        public VozacDBKlasa(KonekcijaKlasa konekcija) : base(konekcija, "Vozac") { }

        private static string E(string s) => s == null ? "" : s.Replace("'", "''");

        public DataSet DajSve() => DajPodatke("SELECT * FROM Vozac ORDER BY Prezime,Ime");
        public DataSet DajPoID(int id) => DajPodatke($"SELECT * FROM Vozac WHERE VozacID={id}");

        public bool Dodaj(VozacKlasa v) => IzvrsiAzuriranje(
            $"INSERT INTO Vozac(Ime,Prezime,BrojTelefona) VALUES(N'{E(v.Ime)}',N'{E(v.Prezime)}',N'{E(v.BrojTelefona)}')");

        public bool Izmeni(int id, VozacKlasa v) => IzvrsiAzuriranje(
            $"UPDATE Vozac SET Ime=N'{E(v.Ime)}',Prezime=N'{E(v.Prezime)}',BrojTelefona=N'{E(v.BrojTelefona)}' WHERE VozacID={id}");

        public bool Obrisi(int id) => IzvrsiAzuriranje($"DELETE FROM Vozac WHERE VozacID={id}");
    }
}
