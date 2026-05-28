using System;
using System.Configuration;

namespace KorisnickiInterfejs
{
    public partial class KamionLista : System.Web.UI.Page
    {
        private string Konekcija => ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["TipKorisnika"]?.ToString() != "Admin") Response.Redirect("~/Prijava.aspx");
            if (!IsPostBack) UcitajGrid();
        }

        private void UcitajGrid()
        {
            gvKamioni.DataSource = new KlasePodataka.SPKamionDBKlasa(Konekcija).DajSveKamione();
            gvKamioni.DataBind();
        }

        protected void gvKamioni_SelectedIndexChanged(object sender, EventArgs e)
        {
            string reg = gvKamioni.SelectedDataKey.Value.ToString();
            var ds = new KlasePodataka.SPKamionDBKlasa(Konekcija).DajKamionPoRegistraciji(reg);
            if (ds.Tables[0].Rows.Count > 0)
            {
                var r = ds.Tables[0].Rows[0];
                hfStaraRegistracija.Value = reg;
                txtRegistracija.Text = r["Registracija"].ToString();
                txtMarka.Text = r["Marka"].ToString();
                txtNosivost.Text = r["Nosivost"].ToString();
                divIzmena.Visible = true;
            }
        }

        protected void gvKamioni_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            string reg = gvKamioni.DataKeys[e.RowIndex].Value.ToString();
            new KlasePodataka.SPKamionDBKlasa(Konekcija).ObrisiKamion(reg);
            lblPoruka.Text = "Kamion obrisan.";
            UcitajGrid();
        }

        protected void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtNosivost.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal nosivost))
            { lblPoruka.Text = "Nosivost mora biti broj."; return; }

            var k = new KlasePodataka.Entiteti.KamionKlasa { Registracija = txtRegistracija.Text, Marka = txtMarka.Text, Nosivost = nosivost };
            new KlasePodataka.SPKamionDBKlasa(Konekcija).IzmeniKamion(hfStaraRegistracija.Value, k);
            lblPoruka.Text = "Kamion izmenjen.";
            divIzmena.Visible = false;
            UcitajGrid();
        }
    }
}
