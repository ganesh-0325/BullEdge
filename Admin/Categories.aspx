<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="BullEdge.Admin.Categories" MasterPageFile="~/Masterpages/Admin.Master" ValidateRequest="false" MaintainScrollPositionOnPostback="true" %>
<%-- BullEdge: Category list with inline edit (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Categories</h2>
    <p class="section-subtitle">Group courses by topic. Deactivate instead of deleting.</p>
    <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <h3>Add Category</h3>
        <div class="form-group">
            <label for="txtName" class="form-label">Name</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" />
        </div>
        <div class="form-group">
            <label for="txtDescription" class="form-label">Description</label>
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
        </div>
        <asp:Button ID="btnAdd" runat="server" Text="Add Category" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
    </div>
    <div class="admin-panel">
        <h3>All Categories</h3>
        <div class="table-container">
            <asp:GridView ID="gvCategories" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                DataKeyNames="CategoryId" OnRowEditing="gvCategories_RowEditing" OnRowCancelingEdit="gvCategories_RowCancelingEdit"
                OnRowUpdating="gvCategories_RowUpdating" OnRowCommand="gvCategories_RowCommand">
                <Columns>
                    <asp:BoundField DataField="CategoryId" HeaderText="ID" ReadOnly="true" />
                    <asp:BoundField DataField="CategoryName" HeaderText="Name" />
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# (bool)Eval("IsActive") ? "<span class='badge badge-green'>Active</span>" : "<span class='badge badge-gray'>Inactive</span>" %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowEditButton="true" EditText="Edit" UpdateText="Save" CancelText="Cancel" />
                    <asp:TemplateField HeaderText="Active">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkToggle" runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("CategoryId") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Activate" %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>No categories yet.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
