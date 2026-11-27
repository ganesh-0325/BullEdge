<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Sections.aspx.cs" Inherits="BullEdge.Admin.Sections" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Sections</h2>
    <p class="section-subtitle">Sections belong to one course and define the learning order.</p>
    <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <div class="form-group">
            <label for="ddlCourse" class="form-label">Course</label>
            <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged" />
        </div>
        <div class="form-group">
            <label for="txtTitle" class="form-label">New Section Title</label>
            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="form-group">
            <label for="txtDescription" class="form-label">Description</label>
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
        </div>
        <asp:Button ID="btnAdd" runat="server" Text="Add Section" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
    </div>
    <div class="admin-panel">
        <div class="table-container">
            <asp:GridView ID="gvSections" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                DataKeyNames="SectionId" OnRowCommand="gvSections_RowCommand">
                <Columns>
                    <asp:BoundField DataField="DisplayOrder" HeaderText="Order" />
                    <asp:BoundField DataField="Title" HeaderText="Title" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# (bool)Eval("IsActive") ? "<span class='badge badge-green'>Active</span>" : "<span class='badge badge-gray'>Inactive</span>" %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <span class="grid-actions">
                            <a href='<%# ResolveUrl("~/Admin/SectionEdit.aspx?SectionId=" + Eval("SectionId")) %>'>Edit</a>
                            |
                            <asp:LinkButton ID="lnkToggle" runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("SectionId") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Activate" %>' />
                            |
                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteSection" CommandArgument='<%# Eval("SectionId") %>'
                                Text="Delete" OnClientClick="return confirm('Delete this empty section?');" />
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>Select a course to view its sections.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
