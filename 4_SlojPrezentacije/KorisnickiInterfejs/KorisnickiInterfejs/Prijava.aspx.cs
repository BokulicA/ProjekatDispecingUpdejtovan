using System;
using System.Configuration;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class Login : System.Web.UI.Page
    {
        private string _stringKonekcije
        {
            get { return ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) lblPoruka.Text = "";
        }

        protected void btnPrijava_Click(object sender, EventArgs e)
        {
            lblPoruka.Text = "";
            if (!Page.IsValid) return;

            var forma = new FormaLoginKlasa(_stringKonekcije)
            {
                KorisnickoIme = txtKorisnickoIme.Text.Trim(),
                Sifra = txtLozinka.Text
            };

            if (forma.VazeciKorisnik())
            {
                var korisnik = forma.DajKorisnika();
                Session["KorisnikID"]    = korisnik.KorisnikID;
                Session["Ime"]           = korisnik.Ime;
                Session["Prezime"]       = korisnik.Prezime;
                Session["KorisnickoIme"] = korisnik.KorisnickoIme;
                Session["TipKorisnika"]  = korisnik.TipKorisnika;
                Response.Redirect("~/Pocetna.aspx");
            }
            else
            {
                lblPoruka.Text = "Pogresno korisnicko ime ili lozinka.";
            }
        }
    }
}
