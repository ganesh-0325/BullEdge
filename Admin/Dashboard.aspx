<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="BullEdge.Admin.Dashboard" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Admin Dashboard</h2>
    <p class="section-subtitle">Welcome back, <%: BullEdge.Helpers.SessionHelper.FullName %>. Live platform overview calculated server-side.</p>
    <asp:Label ID="lblError" runat="server" EnableViewState="false" />
    <h3 class="report-heading">Statistics</h3>
    <div class="admin-cards stat-grid">
        <div class="admin-card stat-card">
            <span class="stat-icon green" aria-hidden="true"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg></span>
            <div><h3>Total Learners</h3><p><asp:Literal ID="litTotalLearners" runat="server" /></p><span class="stat-sub"><asp:Literal ID="litActiveLearners" runat="server" /> active</span></div>
        </div>
        <div class="admin-card stat-card">
            <span class="stat-icon navy" aria-hidden="true"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M2 4h6a4 4 0 0 1 4 4v12a3 3 0 0 0-3-3H2z"/><path d="M22 4h-6a4 4 0 0 0-4 4v12a3 3 0 0 1 3-3h7z"/></svg></span>
            <div><h3>Total Courses</h3><p><asp:Literal ID="litTotalCourses" runat="server" /></p><span class="stat-sub"><asp:Literal ID="litPublishedCourses" runat="server" /> published</span></div>
        </div>
        <div class="admin-card stat-card">
            <span class="stat-icon blue" aria-hidden="true"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><rect x="8" y="2" width="8" height="4" rx="1"/><path d="M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2"/><path d="m9 14 2 2 4-4"/></svg></span>
            <div><h3>Total Enrollments</h3><p><asp:Literal ID="litTotalEnrollments" runat="server" /></p><span class="stat-sub"><asp:Literal ID="litCompletedCount" runat="server" /> completed</span></div>
        </div>
        <div class="admin-card stat-card">
            <span class="stat-icon gold" aria-hidden="true"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="8" r="6"/><path d="M15.5 13 17 22l-5-3-5 3 1.5-9"/></svg></span>
            <div><h3>Certificates Issued</h3><p><asp:Literal ID="litCertificates" runat="server" /></p><span class="stat-sub"><asp:Literal ID="litInProgress" runat="server" /> enrollments in progress</span></div>
        </div>
    </div>
    <div class="report-cols">
        <div class="admin-panel">
            <h3>Learning Overview</h3>
            <asp:Literal ID="litDistribution" runat="server" />
        </div>
        <div class="admin-panel">
            <h3>Course Overview</h3>
            <p class="stat-sub">Most enrolled courses</p>
            <asp:Literal ID="litTopCourses" runat="server" />
        </div>
    </div>
    <div class="admin-panel">
        <h3>Recent Activity</h3>
        <asp:Literal ID="litActivity" runat="server" />
        <div class="admin-actions">
            <a class="btn btn-outline" href="<%= ResolveUrl("~/Admin/Enrollments.aspx") %>">View Enrollments</a>
            <a class="btn btn-outline" href="<%= ResolveUrl("~/Admin/Reports.aspx") %>">View Reports</a>
        </div>
    </div>
</asp:Content>
