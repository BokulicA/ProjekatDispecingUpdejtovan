namespace PoslovnaLogika
{
    public class DispecingPravilaKlasa
    {
        private readonly WSOgranicenja.OgranicenjaServis _svc;
        public DispecingPravilaKlasa() { _svc = new WSOgranicenja.OgranicenjaServis(); }

        public int MinimalanBrojKarakteraRegistracije() => _svc.MinimalanBrojKarakteraRegistracije();
        public int MaksimalanBrojKarakteraRegistracije() => _svc.MaksimalanBrojKarakteraRegistracije();
        public string PorukaRegistracija() => _svc.PorukaRegistracija();
        public decimal MinimalnaNosivost() => _svc.MinimalnaNosivost();
        public decimal MaksimalnaNosivost() => _svc.MaksimalnaNosivost();
        public string PorukaNosivost() => _svc.PorukaNosivost();
        public int MinimalanBrojCifaraTelefona() => _svc.MinimalanBrojCifaraTelefona();
        public int MaksimalanBrojCifaraTelefona() => _svc.MaksimalanBrojCifaraTelefona();
        public string PorukaBrojTelefona() => _svc.PorukaBrojTelefona();
        public WSOgranicenja.StatusNalogaDto[] DajStatuse() => _svc.DajStatuse();
        public WSOgranicenja.TipKorisnikaDto[] DajTipoveKorisnika() => _svc.DajTipoveKorisnika();
    }
}
