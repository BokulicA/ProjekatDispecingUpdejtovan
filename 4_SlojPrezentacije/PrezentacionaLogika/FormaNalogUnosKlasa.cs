using System.Data;
using KlasePodataka;
using KlasePodataka.Entiteti;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaNalogUnosKlasa
    {
        private string _konekcija;
        public FormaNalogUnosKlasa(string konekcija) { _konekcija = konekcija; }

        public bool KreirajNalog(int klijentID, string tipKorisnika, string naziv, string polazna, string krajnja, decimal nosivost, out string poruka)
        {
            var n = new TransportniNalogKlasa { Naziv = naziv, PolaznaDestinacija = polazna, KrajnjaDestinacija = krajnja, Nosivost = nosivost, KlijentID = klijentID };
            var bl = new TransportniNalogPoslovnaKlasa();
            if (!bl.ValidirajKreiranje(n, tipKorisnika, out poruka)) return false;
            bool ok = new SPTransportniNalogDBKlasa(_konekcija).DodajNalog(n);
            poruka = ok ? "Nalog je uspesno kreiran." : "Greska pri kreiranju naloga.";
            return ok;
        }

        public DataTable DajNalogePoKlijentu(int klijentID)
            => new SPTransportniNalogDBKlasa(_konekcija).DajNalogePoKlijentu(klijentID).Tables[0];
    }
}
