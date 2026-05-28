using System;
using System.Data;
using KlasePodataka;
using KlasePodataka.Entiteti;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaVozacEditKlasa
    {
        private string _konekcija;
        public FormaVozacEditKlasa(string konekcija) { _konekcija = konekcija; }

        public DataTable DajSveVozace()
            => new SPVozacDBKlasa(_konekcija).DajSveVozace().Tables[0];

        public VozacKlasa DajVozacaPoID(int id)
        {
            var ds = new SPVozacDBKlasa(_konekcija).DajVozacaPoID(id);
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return null;
            var r = ds.Tables[0].Rows[0];
            return new VozacKlasa { VozacID = Convert.ToInt32(r["VozacID"]), Ime = r["Ime"].ToString(), Prezime = r["Prezime"].ToString(), BrojTelefona = r["BrojTelefona"].ToString() };
        }

        public bool Izmeni(int id, string ime, string prezime, string telefon, out string poruka)
        {
            var v = new VozacKlasa { VozacID = id, Ime = ime, Prezime = prezime, BrojTelefona = telefon };
            var bl = new VozacPoslovnaKlasa();
            if (!bl.Validiraj(v, out poruka)) return false;
            bool ok = new SPVozacDBKlasa(_konekcija).IzmeniVozaca(id, v);
            poruka = ok ? "Vozac je uspesno izmenjen." : "Greska pri izmeni vozaca.";
            return ok;
        }

        public bool Obrisi(int id, out string poruka)
        {
            bool ok = new SPVozacDBKlasa(_konekcija).ObrisiVozaca(id);
            poruka = ok ? "Vozac je uspesno obrisan." : "Greska pri brisanju vozaca.";
            return ok;
        }
    }
}
