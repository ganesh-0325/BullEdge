<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Enrollments.aspx.cs" Inherits="BullEdge.Admin.Enrollments" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Enrollments</h2>
    <p class="section-subtitle">View enrollment records. Progress and completion are system-controlled and read-only here.</p>
    <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <div class="form-group">
            <label for="txtSearch" class="form-label">Search by learner name, email or course title</label>
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="100" placeholder="Search enrollments..." />
        </div>
        <div class="form-row">
            <div class="form-group">
                <label for="ddlCourse" class="form-label">Course</label>
                <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="ddlStatus" class="form-label">Status</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                    <asp:ListItem Value="" Text="All statuses" />
                    <asp:ListItem Value="notstarted" Text="Not Started" />
                    <asp:ListItem Value="inprogress" Text="In Progress" />
                    <asp:ListItem Value="completed" Text="Completed" />
                </asp:DropDownList>
            </div>
        </div>
        <div class="admin-actions">
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline" OnClick="btnClear_Click" />
        </div>
    </div>
    <div class="admin-panel">
        <h3>Add Enrollment</h3>
        <div class="form-row">
            <div class="form-group">
                <label for="txtLearnerEmail" class="form-label">Learner email</label>
                <asp:TextBox ID="txtLearnerEmail" runat="server" CssClass="form-control" MaxLength="254" placeholder="learner@example.com" />
            </div>
            <div class="form-group">
                <label for="ddlNewCourse" class="form-label">Course</label>
                <asp:DropDownList ID="ddlNewCourse" runat="server" CssClass="form-control" />
            </div>
        </div>
        <div class="admin-actions">
            <asp:Button ID="btnEnroll" runat="server" Text="Create Enrollment" CssClass="btn btn-primary" OnClick="btnEnroll_Click" />
        </div>
    </div>
    <div class="admin-panel">
        <div class="table-container">
            <asp:GridView ID="gvEnrollments" runat="server" AutoGenerateColumns="false" CssClass="table table-striped">
                <Columns>
                    <asp:BoundField DataField="LearnerName" HeaderText="Learner" />
                    <asp:BoundField DataField="CourseTitle" HeaderText="Course" />
                    <asp:BoundField DataField="EnrolledAt" HeaderText="Enrolled" DataFormatString="{0:MMMM d, yyyy}" />
                    <asp:TemplateField HeaderText="Progress">
                        <ItemTemplate><%# Eval("ProgressPercent") %>%</ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# GetStatusBadge(Eval("Status")) %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <a href='<%# ResolveUrl("~/Admin/EnrollmentDetails.aspx?enrollmentId=" + Eval("EnrollmentId")) %>'>View</a>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>No enrollments found.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
