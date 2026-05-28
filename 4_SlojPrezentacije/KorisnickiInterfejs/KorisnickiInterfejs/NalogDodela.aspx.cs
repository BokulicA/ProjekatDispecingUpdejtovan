using System;
using System.Configuration;
using System.Data;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class NalogDodela : System.Web.UI.Page
    {
        private string Konekcija => ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["TipKorisnika"]?.ToString() != "Dispečer") Response.Redirect("~/Prijava.aspx");
            if (!IsPostBack) UcitajGrid();
        }

        private void UcitajGrid()
        {
            var forma = new FormaNalogDodelaKlasa(Konekcija);
            gvNalozi.DataSource = forma.DajKreiraneNaloge();
            gvNalozi.DataBind();
        }

        protected void gvNalozi_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfNalogID.Value = gvNalozi.SelectedDataKey.Value.ToString();

            var forma = new FormaNalogDodelaKlasa(Konekcija);

            var tblVozaci = forma.DajVozace();
            tblVozaci.Columns.Add("PunoIme");
            foreach (DataRow r in tblVozaci.Rows)
                r["PunoIme"] = r["Ime"] + " " + r["Prezime"];
            ddlVozaci.DataSource = tblVozaci;
            ddlVozaci.DataBind();

            var tblKamioni = forma.DajKamione();
            tblKamioni.Columns.Add("PrikazKamiona");
            foreach (DataRow r in tblKamioni.Rows)
                r["PrikazKamiona"] = r["Registracija"] + " - " + r["Marka"] + " (" + r["Nosivost"] + "t)";
            ddlKamioni.DataSource = tblKamioni;
            ddlKamioni.DataBind();

            divDodela.Visible = true;
        }

        protected void btnDodeli_Click(object sender, EventArgs e)
        {
            int nalogID = Convert.ToInt32(hfNalogID.Value);
            int vozacID = Convert.ToInt32(ddlVozaci.SelectedValue);
            string registracija = ddlKamioni.SelectedValue;
            string tip = Session["TipKorisnika"]?.ToString();

            var forma = new FormaNalogDodelaKlasa(Konekcija);
            bool ok = forma.DodeliNalog(nalogID, tip, vozacID, registracija, out string poruka);
            lblPoruka.CssClass = ok ? "text-success" : "text-danger";
            lblPoruka.Text = poruka;
            if (ok) { divDodela.Visible = false; UcitajGrid(); }
        }
    }
}
