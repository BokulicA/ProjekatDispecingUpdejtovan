using System;
using System.Globalization;
using System.Linq;
using System.Web.Services;
using System.Xml.Linq;

namespace WebServis
{
    public class StatusNalogaDto
    {
        public string Naziv { get; set; }
        public string Opis { get; set; }
    }

    public class TipKorisnikaDto
    {
        public string Naziv { get; set; }
        public string Opis { get; set; }
    }

    [WebService(Namespace = "http://dispecing.rs/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class OgranicenjaServis : WebService
    {
        private string XmlPath => Server.MapPath("~/XML/Ogranicenja.xml");
        private const string Root = "DispecingTransport";

        private static XDocument LoadXml(string path) => XDocument.Load(path);

        private static string ReadScalar(XDocument doc, params string[] path)
        {
            XElement cur = doc.Root;
            foreach (var p in path) cur = cur?.Element(p);
            return cur?.Value?.Trim() ?? string.Empty;
        }

        private static int ReadInt(XDocument doc, params string[] path)
            => int.Parse(ReadScalar(doc, path), CultureInfo.InvariantCulture);

        private static decimal ReadDecimal(XDocument doc, params string[] path)
            => decimal.Parse(ReadScalar(doc, path), CultureInfo.InvariantCulture);

        [WebMethod(Description = "Provera da li servis radi.")]
        public string Ping() => "OK";

        [WebMethod(Description = "Minimalan broj karaktera registracije kamiona.")]
        public int MinimalanBrojKarakteraRegistracije()
            => ReadInt(LoadXml(XmlPath), Root, "RegistracijaKamiona", "MinimalanBrojKaraktera");

        [WebMethod(Description = "Maksimalan broj karaktera registracije kamiona.")]
        public int MaksimalanBrojKarakteraRegistracije()
            => ReadInt(LoadXml(XmlPath), Root, "RegistracijaKamiona", "MaksimalanBrojKaraktera");

        [WebMethod(Description = "Poruka greske za registraciju kamiona.")]
        public string PorukaRegistracija()
            => ReadScalar(LoadXml(XmlPath), Root, "RegistracijaKamiona", "PorukaGreske");

        [WebMethod(Description = "Minimalna nosivost kamiona u tonama.")]
        public decimal MinimalnaNosivost()
            => ReadDecimal(LoadXml(XmlPath), Root, "NosivostKamiona", "MinimalnaNosivost");

        [WebMethod(Description = "Maksimalna nosivost kamiona u tonama.")]
        public decimal MaksimalnaNosivost()
            => ReadDecimal(LoadXml(XmlPath), Root, "NosivostKamiona", "MaksimalnaNosivost");

        [WebMethod(Description = "Poruka greske za nosivost kamiona.")]
        public string PorukaNosivost()
            => ReadScalar(LoadXml(XmlPath), Root, "NosivostKamiona", "PorukaGreske");

        [WebMethod(Description = "Minimalan broj cifara broja telefona vozaca.")]
        public int MinimalanBrojCifaraTelefona()
            => ReadInt(LoadXml(XmlPath), Root, "BrojTelefona", "MinimalanBrojCifara");

        [WebMethod(Description = "Maksimalan broj cifara broja telefona vozaca.")]
        public int MaksimalanBrojCifaraTelefona()
            => ReadInt(LoadXml(XmlPath), Root, "BrojTelefona", "MaksimalanBrojCifara");

        [WebMethod(Description = "Poruka greske za broj telefona.")]
        public string PorukaBrojTelefona()
            => ReadScalar(LoadXml(XmlPath), Root, "BrojTelefona", "PorukaGreske");

        [WebMethod(Description = "Lista statusa transportnog naloga.")]
        public StatusNalogaDto[] DajStatuse()
        {
            var doc = LoadXml(XmlPath);
            return doc.Root?.Element(Root)?.Element("StatusiNaloga")?.Elements("Status")
                .Select(s => new StatusNalogaDto { Naziv = s.Attribute("naziv")?.Value ?? "", Opis = s.Value?.Trim() ?? "" })
                .ToArray() ?? Array.Empty<StatusNalogaDto>();
        }

        [WebMethod(Description = "Lista tipova korisnika u sistemu.")]
        public TipKorisnikaDto[] DajTipoveKorisnika()
        {
            var doc = LoadXml(XmlPath);
            return doc.Root?.Element(Root)?.Element("TipoviKorisnika")?.Elements("Tip")
                .Select(t => new TipKorisnikaDto { Naziv = t.Attribute("naziv")?.Value ?? "", Opis = t.Value?.Trim() ?? "" })
                .ToArray() ?? Array.Empty<TipKorisnikaDto>();
        }
    }
}
