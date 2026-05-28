using System;
using System.Data;
using KlasePodataka;
using KlasePodataka.Entiteti;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaNalogDodelaKlasa
    {
        private string _konekcija;
        public FormaNalogDodelaKlasa(string konekcija) { _konekcija = konekcija; }

        public DataTable DajKreiraneNaloge()
            => new SPTransportniNalogDBKlasa(_konekcija).DajKreiraneNaloge().Tables[0];

        public DataTable DajVozace()
            => new SPVozacDBKlasa(_konekcija).DajSveVozace().Tables[0];

        public DataTable DajKamione()
            => new SPKamionDBKlasa(_konekcija).DajSveKamione().Tables[0];

        public DataTable DajSveNaloge()
            => new SPTransportniNalogDBKlasa(_konekcija).DajSveNaloge().Tables[0];

        public bool DodeliNalog(int nalogID, string tipKorisnika, int vozacID, string registracija, out string poruka)
        {
            var bl = new TransportniNalogPoslovnaKlasa();
            if (!bl.ValidirajDodelu(tipKorisnika, out poruka)) return false;

            var dsNalog = new SPTransportniNalogDBKlasa(_konekcija).DajNalogPoID(nalogID);
            var dsKamion = new SPKamionDBKlasa(_konekcija).DajKamionPoRegistraciji(registracija);

            if (dsNalog == null || dsNalog.Tables.Count == 0 || dsNalog.Tables[0].Rows.Count == 0)
            { poruka = "Nalog nije pronadjen."; return false; }
            if (dsKamion == null || dsKamion.Tables.Count == 0 || dsKamion.Tables[0].Rows.Count == 0)
            { poruka = "Kamion nije pronadjen."; return false; }

            decimal nosivostNaloga = Convert.ToDecimal(dsNalog.Tables[0].Rows[0]["Nosivost"]);
            decimal nosivostKamiona = Convert.ToDecimal(dsKamion.Tables[0].Rows[0]["Nosivost"]);

            if (!bl.ProveraNosivosti(nosivostNaloga, nosivostKamiona, out poruka)) return false;

            bool ok = new SPTransportniNalogDBKlasa(_konekcija).DodeliNalog(nalogID, vozacID, registracija);
            poruka = ok ? "Nalog je uspesno dodeljen." : "Greska pri dodeli naloga.";
            return ok;
        }
    }
}
