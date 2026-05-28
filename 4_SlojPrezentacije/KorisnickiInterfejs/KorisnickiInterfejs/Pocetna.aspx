<%@ Page Title="Pocetna" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Pocetna.aspx.cs"
    Inherits="KorisnickiInterfejs.Pocetna" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div style="max-width:600px; margin:40px auto;">
        <h2 class="text-center">Dobro dosli,
            <asp:Label ID="lblKorisnik" runat="server" Text=""></asp:Label>!
        </h2>

        <div class="alert alert-info mt-4">
            <strong>Informacije o korisniku:</strong><br />
            <asp:Label ID="lblEmail" runat="server"></asp:Label>
        </div>

        <hr />

        <p class="text-center">
            <b>Izaberite funkcionalnost iz menija iznad.</b><br />
            Sistem vam omogucava upravljanje transportnim nalozima, vozacima i kamionima.
        </p>
    </div>

</asp:Content>
