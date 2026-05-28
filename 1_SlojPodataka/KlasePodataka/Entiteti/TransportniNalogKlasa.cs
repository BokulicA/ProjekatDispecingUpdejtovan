using System;

namespace KlasePodataka.Entiteti
{
    public class TransportniNalogKlasa
    {
        public int NalogID { get; set; }
        public string Naziv { get; set; }
        public string PolaznaDestinacija { get; set; }
        public string KrajnjaDestinacija { get; set; }
        public decimal Nosivost { get; set; }
        public int KlijentID { get; set; }
        public int? VozacID { get; set; }
        public string Registracija { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public string Status { get; set; }
    }
}
