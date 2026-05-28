<%@ Page Title="Svi nalozi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NalogLista.aspx.cs" Inherits="KorisnickiInterfejs.NalogLista" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Svi transportni nalozi</h2>
    <asp:GridView ID="gvNalozi" runat="server" CssClass="table table-striped" AutoGenerateColumns="False" DataKeyNames="NalogID">
        <Columns>
            <asp:BoundField DataField="NalogID" HeaderText="ID" />
            <asp:BoundField DataField="Naziv" HeaderText="Naziv" />
            <asp:BoundField DataField="PolaznaDestinacija" HeaderText="Od" />
            <asp:BoundField DataField="KrajnjaDestinacija" HeaderText="Do" />
            <asp:BoundField DataField="Nosivost" HeaderText="Nosivost (t)" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:BoundField DataField="DatumKreiranja" HeaderText="Datum" DataFormatString="{0:dd.MM.yyyy}" />
        </Columns>
    </asp:GridView>
</asp:Content>
