using System;
using System.Configuration;
using KlasePodataka;
using KlasePodataka.Entiteti;

namespace KorisnickiInterfejs
{
    public partial class KorisnikUnos : System.Web.UI.Page
    {
        private string _stringKonekcije
        {
            get { return ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["TipKorisnika"]?.ToString() != "Admin")
                Response.Redirect("~/Prijava.aspx");
            if (!IsPostBack)
                lblPoruka.Text = "";
        }

        protected void btnSnimi_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            var db = new SPKorisnikDBKlasa(_stringKonekcije);

            if (db.DajKorisnikaPoKorisnickomImenu(txtKorisnickoIme.Text.Trim()) != null)
            {
                lblPoruka.CssClass = "ms-3 text-danger";
                lblPoruka.Text = "Korisnicko ime je vec zauzeto.";
                return;
            }

            var k = new KorisnikKlasa
            {
                Ime           = txtIme.Text.Trim(),
                Prezime       = txtPrezime.Text.Trim(),
                KorisnickoIme = txtKorisnickoIme.Text.Trim(),
                Lozinka       = txtLozinka.Text,
                TipKorisnika  = ddlTip.SelectedValue
            };

            bool ok = db.DodajKorisnika(k);
            lblPoruka.CssClass = ok ? "ms-3 text-success" : "ms-3 text-danger";
            lblPoruka.Text = ok ? "Korisnik je uspesno dodat." : "Greska pri dodavanju korisnika.";
        }
    }
}
