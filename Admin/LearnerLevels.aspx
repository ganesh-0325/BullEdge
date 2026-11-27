<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LearnerLevels.aspx.cs" Inherits="BullEdge.Admin.LearnerLevels" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Learner Levels</h2>
    <p class="section-subtitle">Beginner, Intermediate, Advanced. Deactivate instead of deleting.</p>
    <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <h3>Add Level</h3>
        <div class="form-group">
            <label for="txtName" class="form-label">Name</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" />
        </div>
        <div class="form-group">
            <label for="txtDescription" class="form-label">Description</label>
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
        </div>
        <asp:Button ID="btnAdd" runat="server" Text="Add Level" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
    </div>
    <div class="admin-panel">
        <h3>All Levels</h3>
        <div class="table-container">
            <asp:GridView ID="gvLevels" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                DataKeyNames="LearnerLevelId" OnRowEditing="gvLevels_RowEditing" OnRowCancelingEdit="gvLevels_RowCancelingEdit"
                OnRowUpdating="gvLevels_RowUpdating" OnRowCommand="gvLevels_RowCommand">
                <Columns>
                    <asp:BoundField DataField="LearnerLevelId" HeaderText="ID" ReadOnly="true" />
                    <asp:BoundField DataField="LevelName" HeaderText="Name" />
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# (bool)Eval("IsActive") ? "<span class='badge badge-green'>Active</span>" : "<span class='badge badge-gray'>Inactive</span>" %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowEditButton="true" EditText="Edit" UpdateText="Save" CancelText="Cancel" />
                    <asp:TemplateField HeaderText="Active">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkToggle" runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("LearnerLevelId") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Activate" %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>No levels yet.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
