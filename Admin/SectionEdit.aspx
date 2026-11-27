<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SectionEdit.aspx.cs" Inherits="BullEdge.Admin.SectionEdit" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Edit Section</h2>
    <p class="section-subtitle"><asp:Literal ID="litCourse" runat="server" /></p>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <div class="form-group">
            <label for="txtTitle" class="form-label">Title</label>
            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="form-group">
            <label for="txtDescription" class="form-label">Description</label>
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
        </div>
        <div class="form-group">
            <label for="txtOrder" class="form-label">Display Order</label>
            <asp:TextBox ID="txtOrder" runat="server" CssClass="form-control" TextMode="Number" />
        </div>
        <div class="admin-actions">
            <asp:Button ID="btnSave" runat="server" Text="Save Section" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <a class="btn btn-outline" href="<%= ResolveUrl("~/Admin/Sections.aspx") %>">Back to Sections</a>
        </div>
    </div>
    <div class="admin-panel">
        <h3>Section Content</h3>
        <div class="admin-actions">
            <asp:HyperLink ID="lnkVideos" runat="server" CssClass="btn btn-outline" Text="Videos" />
            <asp:HyperLink ID="lnkPdfs" runat="server" CssClass="btn btn-outline" Text="PDFs" />
            <asp:HyperLink ID="lnkQuiz" runat="server" CssClass="btn btn-outline" Text="Quiz" />
        </div>
    </div>
</asp:Content>
