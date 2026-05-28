<%@ Page Title="Novi korisnik" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="KorisnikUnos.aspx.cs" Inherits="KorisnickiInterfejs.KorisnikUnos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Novi korisnik</h2>
    <div style="max-width:500px;">
        <div class="mb-3"><label>Ime:</label>
            <asp:TextBox ID="txtIme" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtIme" ErrorMessage="Ime je obavezno." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Prezime:</label>
            <asp:TextBox ID="txtPrezime" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPrezime" ErrorMessage="Prezime je obavezno." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Korisnicko ime:</label>
            <asp:TextBox ID="txtKorisnickoIme" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtKorisnickoIme" ErrorMessage="Korisnicko ime je obavezno." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Lozinka:</label>
            <asp:TextBox ID="txtLozinka" runat="server" TextMode="Password" CssClass="form-control" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLozinka" ErrorMessage="Lozinka je obavezna." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Tip korisnika:</label>
            <asp:DropDownList ID="ddlTip" runat="server" CssClass="form-select">
                <asp:ListItem Value="Admin">Admin</asp:ListItem>
                <asp:ListItem Value="Dispečer">Dispecer</asp:ListItem>
                <asp:ListItem Value="Klijent">Klijent</asp:ListItem>
            </asp:DropDownList></div>
        <asp:Button ID="btnSnimi" runat="server" Text="Sacuvaj" CssClass="btn btn-primary" OnClick="btnSnimi_Click" />
        <asp:Label ID="lblPoruka" runat="server" CssClass="ms-3" />
    </div>
</asp:Content>
