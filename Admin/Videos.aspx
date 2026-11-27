<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Videos.aspx.cs" Inherits="BullEdge.Admin.Videos" MasterPageFile="~/Masterpages/Admin.Master" ValidateRequest="false" MaintainScrollPositionOnPostback="true" %>
<%-- BullEdge: Video list with inline toggle (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Videos</h2>
    <p class="section-subtitle">Upload .mp4/.webm/.ogg files or paste an https link. Files are stored under Media/Videos.</p>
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
        <h3>Add Video</h3>
        <div class="form-group">
            <label for="txtTitle" class="form-label">Title</label>
            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="form-group">
            <label for="txtDescription" class="form-label">Description</label>
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="1000" />
        </div>
        <div class="form-group">
            <label for="fuVideo" class="form-label">Upload video file</label>
            <asp:FileUpload ID="fuVideo" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <label for="txtUrl" class="form-label">Or video URL</label>
            <asp:TextBox ID="txtUrl" runat="server" CssClass="form-control" MaxLength="500" />
        </div>
        <div class="form-group">
            <label for="txtDuration" class="form-label">Duration (minutes)</label>
            <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" TextMode="Number" />
        </div>
        <div class="form-group">
            <label for="txtOrder" class="form-label">Display Order</label>
            <asp:TextBox ID="txtOrder" runat="server" CssClass="form-control" TextMode="Number" Text="0" />
        </div>
        <asp:Button ID="btnAdd" runat="server" Text="Add Video" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
    </div>
    <div class="admin-panel">
        <div class="table-container">
            <asp:GridView ID="gvVideos" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                DataKeyNames="VideoId" OnRowCommand="gvVideos_RowCommand">
                <Columns>
                    <asp:BoundField DataField="DisplayOrder" HeaderText="Order" />
                    <asp:BoundField DataField="Title" HeaderText="Title" />
                    <asp:BoundField DataField="VideoUrl" HeaderText="Path" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# (bool)Eval("IsActive") ? "<span class='badge badge-green'>Active</span>" : "<span class='badge badge-gray'>Inactive</span>" %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <span class="grid-actions">
                            <asp:LinkButton ID="lnkToggle" runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("VideoId") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Activate" %>' />
                            |
                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteVideo" CommandArgument='<%# Eval("VideoId") %>'
                                Text="Delete" OnClientClick="return confirm('Delete this video?');" />
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>Select a section to view its videos.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
