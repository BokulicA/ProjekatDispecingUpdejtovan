using System;
using System.Configuration;

namespace KorisnickiInterfejs
{
    public partial class VozacLista : System.Web.UI.Page
    {
        private string Konekcija => ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["TipKorisnika"]?.ToString() != "Admin") Response.Redirect("~/Prijava.aspx");
            if (!IsPostBack) UcitajGrid();
        }

        private void UcitajGrid()
        {
            gvVozaci.DataSource = new KlasePodataka.SPVozacDBKlasa(Konekcija).DajSveVozace();
            gvVozaci.DataBind();
        }

        protected void gvVozaci_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(gvVozaci.SelectedDataKey.Value);
            var ds = new KlasePodataka.SPVozacDBKlasa(Konekcija).DajVozacaPoID(id);
            if (ds.Tables[0].Rows.Count > 0)
            {
                var r = ds.Tables[0].Rows[0];
                hfVozacID.Value = id.ToString();
                txtIme.Text = r["Ime"].ToString();
                txtPrezime.Text = r["Prezime"].ToString();
                txtTelefon.Text = r["BrojTelefona"].ToString();
                divIzmena.Visible = true;
            }
        }

        protected void gvVozaci_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvVozaci.DataKeys[e.RowIndex].Value);
            new KlasePodataka.SPVozacDBKlasa(Konekcija).ObrisiVozaca(id);
            lblPoruka.Text = "Vozac obrisan.";
            UcitajGrid();
        }

        protected void btnIzmeni_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfVozacID.Value);
            var v = new KlasePodataka.Entiteti.VozacKlasa { Ime = txtIme.Text, Prezime = txtPrezime.Text, BrojTelefona = txtTelefon.Text };
            new KlasePodataka.SPVozacDBKlasa(Konekcija).IzmeniVozaca(id, v);
            lblPoruka.Text = "Vozac izmenjen.";
            divIzmena.Visible = false;
            UcitajGrid();
        }
    }
}
