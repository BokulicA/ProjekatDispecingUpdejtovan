<%@ Page Title="Novi nalog" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NalogUnos.aspx.cs" Inherits="KorisnickiInterfejs.NalogUnos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Novi transportni nalog</h2>
    <div style="max-width:500px;">
        <div class="mb-3"><label>Naziv:</label><asp:TextBox ID="txtNaziv" runat="server" CssClass="form-control" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtNaziv" ErrorMessage="Naziv je obavezan." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Polazna destinacija:</label><asp:TextBox ID="txtPolazna" runat="server" CssClass="form-control" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtPolazna" ErrorMessage="Polazna destinacija je obavezna." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Krajnja destinacija:</label><asp:TextBox ID="txtKrajnja" runat="server" CssClass="form-control" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtKrajnja" ErrorMessage="Krajnja destinacija je obavezna." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Nosivost (t):</label><asp:TextBox ID="txtNosivost" runat="server" CssClass="form-control" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtNosivost" ErrorMessage="Nosivost je obavezna." Display="Dynamic" CssClass="text-danger" /></div>
        <asp:Button ID="btnSnimi" runat="server" Text="Kreiraj nalog" CssClass="btn btn-primary" OnClick="btnSnimi_Click" />
        <asp:Label ID="lblPoruka" runat="server" CssClass="ms-3" />
    </div>
</asp:Content>
