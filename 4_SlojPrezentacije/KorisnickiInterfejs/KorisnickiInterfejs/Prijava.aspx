<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Prijava.aspx.cs"
    Inherits="KorisnickiInterfejs.Login"
    MasterPageFile="~/Site.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div style="max-width:400px; margin:40px auto; padding:20px; border:1px solid #ccc; border-radius:8px;">
        <h2 style="text-align:center;">Prijava na sistem</h2>

        <asp:ValidationSummary ID="ValidationSummary1" runat="server"
            CssClass="text-danger" HeaderText="Greške:" />

        <div style="margin-top:20px;">
            <label for="txtKorisnickoIme">Korisničko ime (email):</label><br />
            <asp:TextBox ID="txtKorisnickoIme" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvKorisnickoIme" runat="server"
                ControlToValidate="txtKorisnickoIme"
                ErrorMessage="Korisničko ime je obavezno."
                Display="Dynamic" CssClass="text-danger" />
        </div>

        <div style="margin-top:10px;">
            <label for="txtLozinka">Lozinka:</label><br />
            <asp:TextBox ID="txtLozinka" runat="server" TextMode="Password" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvLozinka" runat="server"
                ControlToValidate="txtLozinka"
                ErrorMessage="Lozinka je obavezna."
                Display="Dynamic" CssClass="text-danger" />
        </div>

        <div style="margin-top:20px; text-align:center;">
            <asp:Button ID="btnPrijava" runat="server" Text="Prijavi se"
                CssClass="btn btn-primary" OnClick="btnPrijava_Click" />
        </div>

        <div style="margin-top:15px; text-align:center;">
            <asp:Label ID="lblPoruka" runat="server" CssClass="text-danger" />
        </div>
    </div>

</asp:Content>
