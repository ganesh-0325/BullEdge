<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="BullEdge.Admin.Users" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Users</h2>
    <p class="section-subtitle">View registered users, search, filter and manage account status. Accounts are deactivated, never deleted.</p>
    <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <div class="form-group">
            <label for="txtSearch" class="form-label">Search by name or email</label>
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="100" placeholder="Search users..." />
        </div>
        <div class="form-row">
            <div class="form-group">
                <label for="ddlRole" class="form-label">Role</label>
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control">
                    <asp:ListItem Value="" Text="All roles" />
                    <asp:ListItem Value="Learner" Text="Learner" />
                    <asp:ListItem Value="Admin" Text="Admin" />
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label for="ddlStatus" class="form-label">Status</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                    <asp:ListItem Value="" Text="All statuses" />
                    <asp:ListItem Value="active" Text="Active" />
                    <asp:ListItem Value="inactive" Text="Inactive" />
                </asp:DropDownList>
            </div>
        </div>
        <div class="admin-actions">
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline" OnClick="btnClear_Click" />
        </div>
    </div>
    <asp:Panel ID="pnlConfirm" runat="server" Visible="false" CssClass="admin-panel">
        <h3>Deactivate this account?</h3>
        <p><asp:Literal ID="litConfirmText" runat="server" Mode="Encode" /></p>
        <p class="text-secondary">The account will no longer be able to log in, but learning history will be preserved.</p>
        <div class="admin-actions">
            <asp:Button ID="btnConfirmDeactivate" runat="server" Text="Deactivate" CssClass="btn btn-primary" OnClick="btnConfirmDeactivate_Click" />
            <asp:Button ID="btnCancelDeactivate" runat="server" Text="Cancel" CssClass="btn btn-outline" OnClick="btnCancelDeactivate_Click" />
        </div>
    </asp:Panel>
    <div class="admin-panel">
        <div class="table-container">
            <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                DataKeyNames="UserId" OnRowCommand="gvUsers_RowCommand">
                <Columns>
                    <asp:BoundField DataField="FullName" HeaderText="Name" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:TemplateField HeaderText="Role">
                        <ItemTemplate><%# GetRoleName(Eval("RoleId")) %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# (bool)Eval("IsActive") ? "<span class='badge badge-green'>Active</span>" : "<span class='badge badge-gray'>Inactive</span>" %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CreatedAt" HeaderText="Registered" DataFormatString="{0:MMMM d, yyyy}" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <span class="grid-actions">
                            <a href='<%# ResolveUrl("~/Admin/UserDetails.aspx?userId=" + Eval("UserId")) %>'>View</a>
                            |
                            <asp:LinkButton ID="lnkStatus" runat="server" CommandName="ToggleStatus" CommandArgument='<%# Eval("UserId") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Activate" %>' />
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>No users found.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
