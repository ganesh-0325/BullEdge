<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Courses.aspx.cs" Inherits="BullEdge.Admin.Courses" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: Course list with search and level/category filters. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Courses</h2>
    <p class="section-subtitle">Create courses, then add sections and content. Unpublish or deactivate instead of deleting.</p>
    <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-actions">
        <a class="btn btn-primary" href="<%= ResolveUrl("~/Admin/CourseEdit.aspx") %>">New Course</a>
    </div>
    <div class="admin-panel">
        <div class="table-container">
            <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                DataKeyNames="CourseId" OnRowCommand="gvCourses_RowCommand">
                <Columns>
                    <asp:BoundField DataField="CourseId" HeaderText="ID" />
                    <asp:BoundField DataField="Title" HeaderText="Title" />
                    <asp:BoundField DataField="Slug" HeaderText="Slug" />
                    <asp:TemplateField HeaderText="Published">
                        <ItemTemplate><%# (bool)Eval("IsPublished") ? "<span class='badge badge-green'>Yes</span>" : "<span class='badge badge-gray'>No</span>" %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Active">
                        <ItemTemplate><%# (bool)Eval("IsActive") ? "<span class='badge badge-green'>Active</span>" : "<span class='badge badge-gray'>Inactive</span>" %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <span class="grid-actions">
                            <a href='<%# ResolveUrl("~/Admin/CourseEdit.aspx?CourseId=" + Eval("CourseId")) %>'>Edit</a>
                            |
                            <a href='<%# ResolveUrl("~/Admin/Sections.aspx?CourseId=" + Eval("CourseId")) %>'>Sections</a>
                            |
                            <asp:LinkButton ID="lnkPublish" runat="server" CommandName="TogglePublish" CommandArgument='<%# Eval("CourseId") %>'
                                Text='<%# (bool)Eval("IsPublished") ? "Unpublish" : "Publish" %>' />
                            |
                            <asp:LinkButton ID="lnkActive" runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("CourseId") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Activate" %>' />
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>No courses yet. Create the first course.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
