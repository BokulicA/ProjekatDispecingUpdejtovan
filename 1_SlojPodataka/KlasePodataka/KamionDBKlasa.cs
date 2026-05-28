using System.Data;
using System.Globalization;
using DBUtils;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class KamionDBKlasa : TabelaKlasa
    {
        public KamionDBKlasa(KonekcijaKlasa konekcija) : base(konekcija, "Kamion") { }

        private static string E(string s) => s == null ? "" : s.Replace("'", "''");
        private static string D(decimal d) => d.ToString(CultureInfo.InvariantCulture);

        public DataSet DajSve() => DajPodatke("SELECT * FROM Kamion ORDER BY Registracija");
        public DataSet DajPoRegistraciji(string reg) => DajPodatke($"SELECT * FROM Kamion WHERE Registracija=N'{E(reg)}'");

        public bool Dodaj(KamionKlasa k) => IzvrsiAzuriranje(
            $"INSERT INTO Kamion(Registracija,Marka,Nosivost) VALUES(N'{E(k.Registracija)}',N'{E(k.Marka)}',{D(k.Nosivost)})");

        public bool Izmeni(string staraReg, KamionKlasa k) => IzvrsiAzuriranje(
            $"UPDATE Kamion SET Registracija=N'{E(k.Registracija)}',Marka=N'{E(k.Marka)}',Nosivost={D(k.Nosivost)} WHERE Registracija=N'{E(staraReg)}'");

        public bool Obrisi(string reg) => IzvrsiAzuriranje($"DELETE FROM Kamion WHERE Registracija=N'{E(reg)}'");
    }
}
