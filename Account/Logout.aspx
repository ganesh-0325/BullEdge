<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="BullEdge.Account.Logout" MasterPageFile="~/Masterpages/Site.Master" %>
<%-- BullEdge: Signs the user out and clears the session. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="section auth-section">
        <div class="container auth-container">
            <div class="form-card auth-card text-center">
                <h2>Signing You Out</h2>
                <p class="section-subtitle">Please wait while we securely end your session.</p>
            </div>
        </div>
    </section>
</asp:Content>
