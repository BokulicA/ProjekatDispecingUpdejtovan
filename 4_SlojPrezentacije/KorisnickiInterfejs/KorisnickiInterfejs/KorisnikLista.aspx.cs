using System;
using System.Configuration;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class KorisnikLista : System.Web.UI.Page
    {
        private string Konekcija => ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["TipKorisnika"]?.ToString() != "Admin") Response.Redirect("~/Prijava.aspx");
            if (!IsPostBack) UcitajGrid();
        }

        private void UcitajGrid()
        {
            var db = new KlasePodataka.SPKorisnikDBKlasa(Konekcija);
            gvKorisnici.DataSource = db.DajSveKorisnike();
            gvKorisnici.DataBind();
        }

        protected void gvKorisnici_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(gvKorisnici.SelectedDataKey.Value);
            var ds = new KlasePodataka.SPKorisnikDBKlasa(Konekcija).DajKorisnikaPoID(id);
            if (ds.Tables[0].Rows.Count > 0)
            {
                var r = ds.Tables[0].Rows[0];
                hfKorisnikID.Value = id.ToString();
                txtIme.Text = r["Ime"].ToString();
                txtPrezime.Text = r["Prezime"].ToString();
                txtKorisnickoIme.Text = r["KorisnickoIme"].ToString();
                txtLozinka.Text = r["Lozinka"].ToString();
                ddlTip.SelectedValue = r["TipKorisnika"].ToString();
                divIzmena.Visible = true;
            }
        }

        protected void gvKorisnici_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvKorisnici.DataKeys[e.RowIndex].Value);
            new KlasePodataka.SPKorisnikDBKlasa(Konekcija).ObrisiKorisnika(id);
            lblPoruka.Text = "Korisnik obrisan.";
            UcitajGrid();
        }

        protected void btnIzmeni_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfKorisnikID.Value);
            var k = new KlasePodataka.Entiteti.KorisnikKlasa { Ime = txtIme.Text, Prezime = txtPrezime.Text, KorisnickoIme = txtKorisnickoIme.Text, Lozinka = txtLozinka.Text, TipKorisnika = ddlTip.SelectedValue };
            new KlasePodataka.SPKorisnikDBKlasa(Konekcija).IzmeniKorisnika(id, k);
            lblPoruka.Text = "Korisnik izmenjen.";
            divIzmena.Visible = false;
            UcitajGrid();
        }
    }
}
