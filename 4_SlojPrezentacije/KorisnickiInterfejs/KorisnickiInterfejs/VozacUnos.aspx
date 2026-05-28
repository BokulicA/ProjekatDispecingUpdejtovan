<%@ Page Title="Novi vozac" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VozacUnos.aspx.cs" Inherits="KorisnickiInterfejs.VozacUnos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Novi vozac</h2>
    <div style="max-width:500px;">
        <div class="mb-3"><label>Ime:</label><asp:TextBox ID="txtIme" runat="server" CssClass="form-control" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtIme" ErrorMessage="Ime je obavezno." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Prezime:</label><asp:TextBox ID="txtPrezime" runat="server" CssClass="form-control" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtPrezime" ErrorMessage="Prezime je obavezno." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Broj telefona:</label><asp:TextBox ID="txtTelefon" runat="server" CssClass="form-control" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtTelefon" ErrorMessage="Telefon je obavezan." Display="Dynamic" CssClass="text-danger" /></div>
        <asp:Button ID="btnSnimi" runat="server" Text="Sacuvaj" CssClass="btn btn-primary" OnClick="btnSnimi_Click" />
        <asp:Label ID="lblPoruka" runat="server" CssClass="ms-3" />
    </div>
</asp:Content>
