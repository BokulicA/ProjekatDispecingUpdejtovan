using System;
using System.Configuration;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class VozacUnos : System.Web.UI.Page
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
            var forma = new FormaVozacUnosKlasa(Konekcija);
            bool ok = forma.Snimi(txtIme.Text.Trim(), txtPrezime.Text.Trim(), txtTelefon.Text.Trim(), out string poruka);
            lblPoruka.CssClass = ok ? "ms-3 text-success" : "ms-3 text-danger";
            lblPoruka.Text = poruka;
        }
    }
}
