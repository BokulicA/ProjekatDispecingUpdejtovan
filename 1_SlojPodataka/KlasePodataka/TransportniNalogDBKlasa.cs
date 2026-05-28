using System.Data;
using System.Globalization;
using DBUtils;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class TransportniNalogDBKlasa : TabelaKlasa
    {
        public TransportniNalogDBKlasa(KonekcijaKlasa konekcija) : base(konekcija, "TransportniNalog") { }

        private static string E(string s) => s == null ? "" : s.Replace("'", "''");
        private static string D(decimal d) => d.ToString(CultureInfo.InvariantCulture);

        public DataSet DajSve() => DajPodatke("SELECT * FROM TransportniNalog ORDER BY DatumKreiranja DESC");
        public DataSet DajKreirane() => DajPodatke("SELECT * FROM TransportniNalog WHERE Status=N'Kreiran' ORDER BY DatumKreiranja DESC");
        public DataSet DajPoKlijentu(int id) => DajPodatke($"SELECT * FROM TransportniNalog WHERE KlijentID={id} ORDER BY DatumKreiranja DESC");
        public DataSet DajPoID(int id) => DajPodatke($"SELECT * FROM TransportniNalog WHERE NalogID={id}");

        public bool Dodaj(TransportniNalogKlasa n) => IzvrsiAzuriranje(
            $"INSERT INTO TransportniNalog(Naziv,PolaznaDestinacija,KrajnjaDestinacija,Nosivost,KlijentID,Status,DatumKreiranja) " +
            $"VALUES(N'{E(n.Naziv)}',N'{E(n.PolaznaDestinacija)}',N'{E(n.KrajnjaDestinacija)}',{D(n.Nosivost)},{n.KlijentID},N'Kreiran',GETDATE())");

        public bool DodeliNalog(int nalogID, int vozacID, string reg) => IzvrsiAzuriranje(
            $"UPDATE TransportniNalog SET VozacID={vozacID},Registracija=N'{E(reg)}',Status=N'Dodeljen' WHERE NalogID={nalogID} AND Status=N'Kreiran'");
    }
}
