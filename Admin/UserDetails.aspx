<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserDetails.aspx.cs" Inherits="BullEdge.Admin.UserDetails" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>User Details</h2>
    <p class="section-subtitle">Read-only account information and learning summary.</p>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <asp:Panel ID="pnlDetails" runat="server" Visible="false">
        <div class="admin-panel">
            <h3>Learner Details</h3>
            <div class="form-row">
                <div class="form-group">
                    <span class="form-label">Name</span>
                    <p><asp:Literal ID="litName" runat="server" Mode="Encode" /></p>
                </div>
                <div class="form-group">
                    <span class="form-label">Email</span>
                    <p><asp:Literal ID="litEmail" runat="server" Mode="Encode" /></p>
                </div>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <span class="form-label">Role</span>
                    <p><asp:Literal ID="litRole" runat="server" Mode="Encode" /></p>
                </div>
                <div class="form-group">
                    <span class="form-label">Status</span>
                    <p><asp:Literal ID="litStatus" runat="server" /></p>
                </div>
            </div>
            <div class="form-group">
                <span class="form-label">Registered</span>
                <p><asp:Literal ID="litRegistered" runat="server" /></p>
            </div>
        </div>
        <asp:Panel ID="pnlLearning" runat="server" Visible="false">
            <div class="admin-panel">
                <h3>Learning Summary</h3>
                <div class="admin-cards">
                    <div class="admin-card"><h3>Enrolled</h3><p><asp:Literal ID="litEnrolled" runat="server" /></p></div>
                    <div class="admin-card"><h3>Completed</h3><p><asp:Literal ID="litCompleted" runat="server" /></p></div>
                    <div class="admin-card"><h3>In Progress</h3><p><asp:Literal ID="litInProgress" runat="server" /></p></div>
                </div>
            </div>
            <div class="admin-panel">
                <h3>Enrollments</h3>
                <div class="table-container">
                    <asp:GridView ID="gvEnrollments" runat="server" AutoGenerateColumns="false" CssClass="table table-striped">
                        <Columns>
                            <asp:BoundField DataField="CourseTitle" HeaderText="Course" />
                            <asp:BoundField DataField="EnrolledAt" HeaderText="Enrolled" DataFormatString="{0:MMMM d, yyyy}" />
                            <asp:TemplateField HeaderText="Progress">
                                <ItemTemplate><%# Eval("ProgressPercent") %>%</ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <a href='<%# ResolveUrl("~/Admin/EnrollmentDetails.aspx?enrollmentId=" + Eval("EnrollmentId")) %>'>View</a>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>This learner has not enrolled in any courses yet.</EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
        <div class="admin-actions">
            <a class="btn btn-outline" href="<%= ResolveUrl("~/Admin/Users.aspx") %>">Back to Users</a>
        </div>
    </asp:Panel>
</asp:Content>
