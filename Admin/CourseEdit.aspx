<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CourseEdit.aspx.cs" Inherits="BullEdge.Admin.CourseEdit" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2><asp:Literal ID="litHeading" runat="server" Text="New Course" /></h2>
    <p class="section-subtitle">Publishing requires title, slug, description, an active category and level, and at least one active section.</p>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <div class="form-group">
            <label for="txtTitle" class="form-label">Title</label>
            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="form-group">
            <label for="txtSlug" class="form-label">URL Slug (lowercase, dashes)</label>
            <asp:TextBox ID="txtSlug" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="form-group">
            <label for="ddlCategory" class="form-label">Category</label>
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <label for="ddlLevel" class="form-label">Learner Level</label>
            <asp:DropDownList ID="ddlLevel" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <label for="txtShortDescription" class="form-label">Short Description</label>
            <asp:TextBox ID="txtShortDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
        </div>
        <div class="form-group">
            <label for="txtDescription" class="form-label">Full Description</label>
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" />
        </div>
        <div class="form-group">
            <label for="fuThumbnail" class="form-label">Thumbnail (jpg/png/webp, max 5 MB)</label>
            <asp:FileUpload ID="fuThumbnail" runat="server" CssClass="form-control" />
            <asp:Literal ID="litThumbnail" runat="server" />
        </div>
        <div class="form-group">
            <label for="txtDuration" class="form-label">Duration (hours)</label>
            <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" TextMode="Number" />
        </div>
        <div class="check-list">
            <asp:CheckBox ID="chkIsFree" runat="server" Text="Free course" Checked="true" />
            <asp:CheckBox ID="chkIsActive" runat="server" Text="Active" Checked="true" />
        </div>
        <div class="admin-actions">
            <asp:Button ID="btnSave" runat="server" Text="Save Course" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <a class="btn btn-outline" href="<%= ResolveUrl("~/Admin/Courses.aspx") %>">Back to Courses</a>
        </div>
    </div>
</asp:Content>
