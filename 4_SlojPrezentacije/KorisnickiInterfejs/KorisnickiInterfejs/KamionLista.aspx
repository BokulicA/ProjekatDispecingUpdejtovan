<%@ Page Title="Lista kamiona" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="KamionLista.aspx.cs" Inherits="KorisnickiInterfejs.KamionLista" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Lista kamiona</h2>
    <asp:Label ID="lblPoruka" runat="server" CssClass="text-success" />
    <asp:GridView ID="gvKamioni" runat="server" CssClass="table table-striped" AutoGenerateColumns="False"
        DataKeyNames="Registracija" OnSelectedIndexChanged="gvKamioni_SelectedIndexChanged" OnRowDeleting="gvKamioni_RowDeleting">
        <Columns>
            <asp:BoundField DataField="Registracija" HeaderText="Registracija" />
            <asp:BoundField DataField="Marka" HeaderText="Marka" />
            <asp:BoundField DataField="Nosivost" HeaderText="Nosivost (t)" />
            <asp:ButtonField CommandName="Select" Text="Izmeni" ButtonType="Button" ControlStyle-CssClass="btn btn-warning btn-sm" />
            <asp:ButtonField CommandName="Delete" Text="Obrisi" ButtonType="Button" ControlStyle-CssClass="btn btn-danger btn-sm" />
        </Columns>
    </asp:GridView>
    <div id="divIzmena" runat="server" visible="false" style="max-width:500px; margin-top:20px; padding:15px; border:1px solid #ccc; border-radius:8px;">
        <h4>Izmena kamiona</h4>
        <asp:HiddenField ID="hfStaraRegistracija" runat="server" />
        <div class="mb-2"><label>Registracija:</label><asp:TextBox ID="txtRegistracija" runat="server" CssClass="form-control" /></div>
        <div class="mb-2"><label>Marka:</label><asp:TextBox ID="txtMarka" runat="server" CssClass="form-control" /></div>
        <div class="mb-2"><label>Nosivost (t):</label><asp:TextBox ID="txtNosivost" runat="server" CssClass="form-control" /></div>
        <asp:Button ID="btnIzmeni" runat="server" Text="Sacuvaj" CssClass="btn btn-primary" OnClick="btnIzmeni_Click" />
    </div>
</asp:Content>
