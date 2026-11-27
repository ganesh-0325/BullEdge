<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="BullEdge.Admin.Settings" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>System Settings</h2>
    <p class="section-subtitle">General platform information only. Security configuration stays in Web.config.</p>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <h3>General Information</h3>
        <div class="form-group">
            <label for="txtPlatformName" class="form-label">Platform Name *</label>
            <asp:TextBox ID="txtPlatformName" runat="server" CssClass="form-control" MaxLength="80" />
        </div>
        <div class="form-group">
            <label for="txtTagline" class="form-label">Platform Tagline</label>
            <asp:TextBox ID="txtTagline" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="form-row">
            <div class="form-group">
                <label for="txtEmail" class="form-label">Contact Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="254" />
            </div>
            <div class="form-group">
                <label for="txtPhone" class="form-label">Contact Phone</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="40" />
            </div>
        </div>
        <div class="form-group">
            <label for="txtAddress" class="form-label">Contact Address</label>
            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="form-group">
            <label for="txtFooter" class="form-label">Footer Copyright Text</label>
            <asp:TextBox ID="txtFooter" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="admin-actions">
            <asp:Button ID="btnSave" runat="server" Text="Save Settings" CssClass="btn btn-primary" OnClick="btnSave_Click" />
        </div>
    </div>
</asp:Content>
