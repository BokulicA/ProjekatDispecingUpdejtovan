using System;

namespace KorisnickiInterfejs
{
    public partial class Pocetna : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["KorisnikID"] == null) { Response.Redirect("~/Prijava.aspx"); return; }
            if (!IsPostBack)
            {
                lblKorisnik.Text = Session["Ime"]?.ToString() + " " + Session["Prezime"]?.ToString();
                lblEmail.Text = "Tip korisnika: " + Session["TipKorisnika"]?.ToString();
            }
        }
    }
}
