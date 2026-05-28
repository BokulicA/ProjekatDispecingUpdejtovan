<%@ Page Title="Lista korisnika" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="KorisnikLista.aspx.cs" Inherits="KorisnickiInterfejs.KorisnikLista" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Lista korisnika</h2>
    <asp:Label ID="lblPoruka" runat="server" CssClass="text-success" />
    <asp:GridView ID="gvKorisnici" runat="server" CssClass="table table-striped" AutoGenerateColumns="False"
        DataKeyNames="KorisnikID" OnSelectedIndexChanged="gvKorisnici_SelectedIndexChanged"
        OnRowDeleting="gvKorisnici_RowDeleting">
        <Columns>
            <asp:BoundField DataField="KorisnikID" HeaderText="ID" />
            <asp:BoundField DataField="Ime" HeaderText="Ime" />
            <asp:BoundField DataField="Prezime" HeaderText="Prezime" />
            <asp:BoundField DataField="KorisnickoIme" HeaderText="Korisnicko ime" />
            <asp:BoundField DataField="TipKorisnika" HeaderText="Tip" />
            <asp:ButtonField CommandName="Select" Text="Izmeni" ButtonType="Button" ControlStyle-CssClass="btn btn-warning btn-sm" />
            <asp:ButtonField CommandName="Delete" Text="Obrisi" ButtonType="Button" ControlStyle-CssClass="btn btn-danger btn-sm" />
        </Columns>
    </asp:GridView>
    <div id="divIzmena" runat="server" visible="false" style="max-width:500px; margin-top:20px; padding:15px; border:1px solid #ccc; border-radius:8px;">
        <h4>Izmena korisnika</h4>
        <asp:HiddenField ID="hfKorisnikID" runat="server" />
        <div class="mb-2"><label>Ime:</label><asp:TextBox ID="txtIme" runat="server" CssClass="form-control" /></div>
        <div class="mb-2"><label>Prezime:</label><asp:TextBox ID="txtPrezime" runat="server" CssClass="form-control" /></div>
        <div class="mb-2"><label>Korisnicko ime:</label><asp:TextBox ID="txtKorisnickoIme" runat="server" CssClass="form-control" /></div>
        <div class="mb-2"><label>Lozinka:</label><asp:TextBox ID="txtLozinka" runat="server" CssClass="form-control" /></div>
        <div class="mb-2"><label>Tip:</label>
            <asp:DropDownList ID="ddlTip" runat="server" CssClass="form-select">
                <asp:ListItem Value="Admin">Admin</asp:ListItem>
                <asp:ListItem Value="Dispečer">Dispecer</asp:ListItem>
                <asp:ListItem Value="Klijent">Klijent</asp:ListItem>
            </asp:DropDownList></div>
        <asp:Button ID="btnIzmeni" runat="server" Text="Sacuvaj izmenu" CssClass="btn btn-primary" OnClick="btnIzmeni_Click" />
    </div>
</asp:Content>
