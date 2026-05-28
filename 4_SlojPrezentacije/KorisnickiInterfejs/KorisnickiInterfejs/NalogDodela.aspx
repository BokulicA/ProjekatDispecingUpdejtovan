<%@ Page Title="Dodeli nalog" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NalogDodela.aspx.cs" Inherits="KorisnickiInterfejs.NalogDodela" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Dodeli transportni nalog</h2>
    <asp:Label ID="lblPoruka" runat="server" CssClass="text-success" />
    <h4>Kreirani nalozi (na cekanju):</h4>
    <asp:GridView ID="gvNalozi" runat="server" CssClass="table table-striped" AutoGenerateColumns="False"
        DataKeyNames="NalogID" OnSelectedIndexChanged="gvNalozi_SelectedIndexChanged">
        <Columns>
            <asp:BoundField DataField="NalogID" HeaderText="ID" />
            <asp:BoundField DataField="Naziv" HeaderText="Naziv" />
            <asp:BoundField DataField="PolaznaDestinacija" HeaderText="Od" />
            <asp:BoundField DataField="KrajnjaDestinacija" HeaderText="Do" />
            <asp:BoundField DataField="Nosivost" HeaderText="Nosivost (t)" />
            <asp:ButtonField CommandName="Select" Text="Izaberi" ButtonType="Button" ControlStyle-CssClass="btn btn-primary btn-sm" />
        </Columns>
    </asp:GridView>
    <div id="divDodela" runat="server" visible="false" style="max-width:500px; margin-top:20px; padding:15px; border:1px solid #ccc; border-radius:8px;">
        <h4>Dodela naloga</h4>
        <asp:HiddenField ID="hfNalogID" runat="server" />
        <div class="mb-3"><label>Izaberite vozaca:</label>
            <asp:DropDownList ID="ddlVozaci" runat="server" CssClass="form-select" DataValueField="VozacID" DataTextField="PunoIme" /></div>
        <div class="mb-3"><label>Izaberite kamion:</label>
            <asp:DropDownList ID="ddlKamioni" runat="server" CssClass="form-select" DataValueField="Registracija" DataTextField="PrikazKamiona" /></div>
        <asp:Button ID="btnDodeli" runat="server" Text="Dodeli nalog" CssClass="btn btn-success" OnClick="btnDodeli_Click" />
    </div>
</asp:Content>
