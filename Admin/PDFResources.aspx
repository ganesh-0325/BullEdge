<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PDFResources.aspx.cs" Inherits="BullEdge.Admin.PDFResources" MasterPageFile="~/Masterpages/Admin.Master" ValidateRequest="false" MaintainScrollPositionOnPostback="true" %>
<%-- BullEdge: PDF list with inline toggle (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>PDF Resources</h2>
    <p class="section-subtitle">Upload .pdf files or paste an https link. Files are stored under Media/PDFs.</p>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <div class="form-group">
            <label for="ddlCourse" class="form-label">Course</label>
            <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged" />
        </div>
        <div class="form-group">
            <label for="ddlSection" class="form-label">Section</label>
            <asp:DropDownList ID="ddlSection" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlSection_SelectedIndexChanged" />
        </div>
    </div>
    <div class="admin-panel">
        <h3>Add PDF</h3>
        <div class="form-group">
            <label for="txtTitle" class="form-label">Title</label>
            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="form-group">
            <label for="txtDescription" class="form-label">Description</label>
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="1000" />
        </div>
        <div class="form-group">
            <label for="fuPdf" class="form-label">Upload PDF file</label>
            <asp:FileUpload ID="fuPdf" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <label for="txtPath" class="form-label">Or PDF URL</label>
            <asp:TextBox ID="txtPath" runat="server" CssClass="form-control" MaxLength="500" />
        </div>
        <div class="form-group">
            <label for="txtOrder" class="form-label">Display Order</label>
            <asp:TextBox ID="txtOrder" runat="server" CssClass="form-control" TextMode="Number" Text="0" />
        </div>
        <asp:Button ID="btnAdd" runat="server" Text="Add PDF" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
    </div>
    <div class="admin-panel">
        <div class="table-container">
            <asp:GridView ID="gvPdfs" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                DataKeyNames="PDFResourceId" OnRowCommand="gvPdfs_RowCommand">
                <Columns>
                    <asp:BoundField DataField="DisplayOrder" HeaderText="Order" />
                    <asp:BoundField DataField="Title" HeaderText="Title" />
                    <asp:BoundField DataField="FilePath" HeaderText="Path" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# (bool)Eval("IsActive") ? "<span class='badge badge-green'>Active</span>" : "<span class='badge badge-gray'>Inactive</span>" %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <span class="grid-actions">
                            <asp:LinkButton ID="lnkToggle" runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("PDFResourceId") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Activate" %>' />
                            |
                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeletePdf" CommandArgument='<%# Eval("PDFResourceId") %>'
                                Text="Delete" OnClientClick="return confirm('Delete this PDF?');" />
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>Select a section to view its PDFs.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
