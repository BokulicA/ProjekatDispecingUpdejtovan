using System;
using System.Configuration;

namespace KorisnickiInterfejs
{
    public partial class NalogLista : System.Web.UI.Page
    {
        private string Konekcija => ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["KorisnikID"] == null) Response.Redirect("~/Prijava.aspx");
            if (!IsPostBack)
            {
                gvNalozi.DataSource = new KlasePodataka.SPTransportniNalogDBKlasa(Konekcija).DajSveNaloge();
                gvNalozi.DataBind();
            }
        }
    }
}
