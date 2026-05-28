<%@ Page Title="Lista vozaca" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VozacLista.aspx.cs" Inherits="KorisnickiInterfejs.VozacLista" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Lista vozaca</h2>
    <asp:Label ID="lblPoruka" runat="server" CssClass="text-success" />
    <asp:GridView ID="gvVozaci" runat="server" CssClass="table table-striped" AutoGenerateColumns="False"
        DataKeyNames="VozacID" OnSelectedIndexChanged="gvVozaci_SelectedIndexChanged" OnRowDeleting="gvVozaci_RowDeleting">
        <Columns>
            <asp:BoundField DataField="VozacID" HeaderText="ID" />
            <asp:BoundField DataField="Ime" HeaderText="Ime" />
            <asp:BoundField DataField="Prezime" HeaderText="Prezime" />
            <asp:BoundField DataField="BrojTelefona" HeaderText="Telefon" />
            <asp:ButtonField CommandName="Select" Text="Izmeni" ButtonType="Button" ControlStyle-CssClass="btn btn-warning btn-sm" />
            <asp:ButtonField CommandName="Delete" Text="Obrisi" ButtonType="Button" ControlStyle-CssClass="btn btn-danger btn-sm" />
        </Columns>
    </asp:GridView>
    <div id="divIzmena" runat="server" visible="false" style="max-width:500px; margin-top:20px; padding:15px; border:1px solid #ccc; border-radius:8px;">
        <h4>Izmena vozaca</h4>
        <asp:HiddenField ID="hfVozacID" runat="server" />
        <div class="mb-2"><label>Ime:</label><asp:TextBox ID="txtIme" runat="server" CssClass="form-control" /></div>
        <div class="mb-2"><label>Prezime:</label><asp:TextBox ID="txtPrezime" runat="server" CssClass="form-control" /></div>
        <div class="mb-2"><label>Telefon:</label><asp:TextBox ID="txtTelefon" runat="server" CssClass="form-control" /></div>
        <asp:Button ID="btnIzmeni" runat="server" Text="Sacuvaj" CssClass="btn btn-primary" OnClick="btnIzmeni_Click" />
    </div>
</asp:Content>
