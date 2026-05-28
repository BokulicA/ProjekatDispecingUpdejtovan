using System.Data;
using KlasePodataka;
using KlasePodataka.Entiteti;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaKamionEditKlasa
    {
        private string _konekcija;
        public FormaKamionEditKlasa(string konekcija) { _konekcija = konekcija; }

        public DataTable DajSveKamione()
            => new SPKamionDBKlasa(_konekcija).DajSveKamione().Tables[0];

        public KamionKlasa DajKamionPoRegistraciji(string reg)
        {
            var ds = new SPKamionDBKlasa(_konekcija).DajKamionPoRegistraciji(reg);
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return null;
            var r = ds.Tables[0].Rows[0];
            return new KamionKlasa { Registracija = r["Registracija"].ToString(), Marka = r["Marka"].ToString(), Nosivost = System.Convert.ToDecimal(r["Nosivost"]) };
        }

        public bool Izmeni(string staraReg, string registracija, string marka, decimal nosivost, out string poruka)
        {
            var k = new KamionKlasa { Registracija = registracija, Marka = marka, Nosivost = nosivost };
            var bl = new KamionPoslovnaKlasa();
            if (!bl.Validiraj(k, out poruka)) return false;
            bool ok = new SPKamionDBKlasa(_konekcija).IzmeniKamion(staraReg, k);
            poruka = ok ? "Kamion je uspesno izmenjen." : "Greska pri izmeni kamiona.";
            return ok;
        }

        public bool Obrisi(string reg, out string poruka)
        {
            bool ok = new SPKamionDBKlasa(_konekcija).ObrisiKamion(reg);
            poruka = ok ? "Kamion je uspesno obrisan." : "Greska pri brisanju kamiona.";
            return ok;
        }
    }
}
