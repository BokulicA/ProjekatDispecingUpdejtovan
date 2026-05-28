<%@ Page Title="Novi kamion" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="KamionUnos.aspx.cs" Inherits="KorisnickiInterfejs.KamionUnos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Novi kamion</h2>
    <div style="max-width:500px;">
        <div class="mb-3"><label>Registracija:</label><asp:TextBox ID="txtRegistracija" runat="server" CssClass="form-control" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtRegistracija" ErrorMessage="Registracija je obavezna." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Marka:</label><asp:TextBox ID="txtMarka" runat="server" CssClass="form-control" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtMarka" ErrorMessage="Marka je obavezna." Display="Dynamic" CssClass="text-danger" /></div>
        <div class="mb-3"><label>Nosivost (t):</label><asp:TextBox ID="txtNosivost" runat="server" CssClass="form-control" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtNosivost" ErrorMessage="Nosivost je obavezna." Display="Dynamic" CssClass="text-danger" /></div>
        <asp:Button ID="btnSnimi" runat="server" Text="Sacuvaj" CssClass="btn btn-primary" OnClick="btnSnimi_Click" />
        <asp:Label ID="lblPoruka" runat="server" CssClass="ms-3" />
    </div>
</asp:Content>
