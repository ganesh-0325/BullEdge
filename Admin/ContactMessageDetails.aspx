<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ContactMessageDetails.aspx.cs" Inherits="BullEdge.Admin.ContactMessageDetails" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Contact Message</h2>
    <p class="section-subtitle">Read-only message content. Only the status can change.</p>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <asp:Panel ID="pnlDetails" runat="server" Visible="false">
        <div class="admin-panel">
            <h3>Message</h3>
            <div class="form-row">
                <div class="form-group">
                    <span class="form-label">From</span>
                    <p><asp:Literal ID="litFrom" runat="server" Mode="Encode" /></p>
                </div>
                <div class="form-group">
                    <span class="form-label">Email</span>
                    <p><asp:Literal ID="litEmail" runat="server" Mode="Encode" /></p>
                </div>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <span class="form-label">Subject</span>
                    <p><asp:Literal ID="litSubject" runat="server" Mode="Encode" /></p>
                </div>
                <div class="form-group">
                    <span class="form-label">Category</span>
                    <p><asp:Literal ID="litCategory" runat="server" Mode="Encode" /></p>
                </div>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <span class="form-label">Submitted</span>
                    <p><asp:Literal ID="litSubmitted" runat="server" /></p>
                </div>
                <div class="form-group">
                    <span class="form-label">Status</span>
                    <p><asp:Literal ID="litStatus" runat="server" /></p>
                </div>
            </div>
            <div class="form-group">
                <span class="form-label">Message</span>
                <p><asp:Literal ID="litBody" runat="server" Mode="Encode" /></p>
            </div>
        </div>
        <div class="admin-panel">
            <h3>Update Status</h3>
            <p class="filter-note">There is no email service: marking Replied records that you answered by another channel.</p>
            <div class="admin-actions">
                <asp:Button ID="btnRead" runat="server" Text="Mark as Read" CssClass="btn btn-outline" OnClick="btnRead_Click" />
                <asp:Button ID="btnReplied" runat="server" Text="Mark as Replied" CssClass="btn btn-outline" OnClick="btnReplied_Click" />
                <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="btn btn-outline" OnClick="btnClose_Click" />
                <a class="btn btn-outline" href="<%= ResolveUrl("~/Admin/ContactMessages.aspx") %>">Back</a>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
