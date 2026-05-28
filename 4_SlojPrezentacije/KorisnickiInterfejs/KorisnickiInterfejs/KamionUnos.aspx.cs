using System;
using System.Configuration;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class KamionUnos : System.Web.UI.Page
    {
        private string Konekcija => ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["TipKorisnika"]?.ToString() != "Admin") Response.Redirect("~/Prijava.aspx");
            if (!IsPostBack) lblPoruka.Text = "";
        }

        protected void btnSnimi_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            if (!decimal.TryParse(txtNosivost.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal nosivost))
            {
                lblPoruka.CssClass = "ms-3 text-danger";
                lblPoruka.Text = "Nosivost mora biti broj.";
                return;
            }
            var forma = new FormaKamionUnosKlasa(Konekcija);
            bool ok = forma.Snimi(txtRegistracija.Text.Trim(), txtMarka.Text.Trim(), nosivost, out string poruka);
            lblPoruka.CssClass = ok ? "ms-3 text-success" : "ms-3 text-danger";
            lblPoruka.Text = poruka;
        }
    }
}
