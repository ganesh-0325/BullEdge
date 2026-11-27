<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ContactMessages.aspx.cs" Inherits="BullEdge.Admin.ContactMessages" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Contact Messages</h2>
    <p class="section-subtitle">Review guest enquiries. Messages are closed, never deleted.</p>
    <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <div class="form-group">
            <label for="txtSearch" class="form-label">Search by sender, email or subject</label>
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="100" placeholder="Search messages..." />
        </div>
        <div class="form-group">
            <label for="ddlStatus" class="form-label">Status</label>
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                <asp:ListItem Value="" Text="All statuses" />
                <asp:ListItem Value="New" Text="New" />
                <asp:ListItem Value="Read" Text="Read" />
                <asp:ListItem Value="Replied" Text="Replied" />
                <asp:ListItem Value="Closed" Text="Closed" />
            </asp:DropDownList>
        </div>
        <div class="admin-actions">
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline" OnClick="btnClear_Click" />
        </div>
    </div>
    <div class="admin-panel">
        <div class="table-container">
            <asp:GridView ID="gvMessages" runat="server" AutoGenerateColumns="false" CssClass="table table-striped">
                <Columns>
                    <asp:BoundField DataField="FullName" HeaderText="Sender" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:BoundField DataField="Subject" HeaderText="Subject" />
                    <asp:BoundField DataField="CreatedAt" HeaderText="Date" DataFormatString="{0:MMMM d, yyyy}" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# GetStatusBadge(Eval("Status")) %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <a href='<%# ResolveUrl("~/Admin/ContactMessageDetails.aspx?messageId=" + Eval("ContactMessageId")) %>'>View</a>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>No messages found.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
