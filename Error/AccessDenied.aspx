<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AccessDenied.aspx.cs" Inherits="BullEdge.AccessDenied" MasterPageFile="~/Masterpages/Site.Master" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="section auth-section">
        <div class="container auth-container">
            <div class="form-card auth-card text-center">
                <h2>Access Denied</h2>
                <p class="section-subtitle">You do not have permission to access this page.</p>
                <p><asp:HyperLink ID="hypReturn" runat="server" CssClass="btn btn-primary">Return to Dashboard</asp:HyperLink></p>
            </div>
        </div>
    </section>
</asp:Content>
