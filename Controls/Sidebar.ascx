<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Sidebar.ascx.cs" Inherits="BullEdge.Controls.Sidebar" %>

<aside class="admin-sidebar" id="adminSidebar">
    <div class="sidebar-header">
        <a href="<%= ResolveUrl("~/Admin/Dashboard.aspx") %>" class="navbar-brand" title="BullEdge Admin">
            <span class="sidebar-logo" aria-hidden="true">B</span>
            <span class="sidebar-label">BullEdge</span>
        </a>
        <span class="sidebar-subtitle sidebar-label">Admin Panel</span>
    </div>
    <nav class="sidebar-nav">
        <div class="sidebar-group">
            <span class="sidebar-group-title sidebar-label">Overview</span>
            <ul class="sidebar-menu">
                <li><a href="<%= ResolveUrl("~/Admin/Dashboard.aspx") %>" title="Dashboard"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="3" y="3" width="7" height="7" rx="1.5"/><rect x="14" y="3" width="7" height="7" rx="1.5"/><rect x="3" y="14" width="7" height="7" rx="1.5"/><rect x="14" y="14" width="7" height="7" rx="1.5"/></svg><span class="sidebar-label">Dashboard</span></a></li>
            </ul>
        </div>
        <div class="sidebar-group">
            <span class="sidebar-group-title sidebar-label">Course Catalog</span>
            <ul class="sidebar-menu">
                <li><a href="<%= ResolveUrl("~/Admin/LearnerLevels.aspx") %>" title="Learner Levels"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m12 2 10 5.5-10 5.5L2 7.5z"/><path d="m2 12.5 10 5.5 10-5.5"/><path d="m2 17.5 10 5.5 10-5.5"/></svg><span class="sidebar-label">Learner Levels</span></a></li>
                <li><a href="<%= ResolveUrl("~/Admin/Categories.aspx") %>" title="Categories"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"/></svg><span class="sidebar-label">Categories</span></a></li>
                <li><a href="<%= ResolveUrl("~/Admin/Courses.aspx") %>" title="Courses"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M2 4h6a4 4 0 0 1 4 4v12a3 3 0 0 0-3-3H2z"/><path d="M22 4h-6a4 4 0 0 0-4 4v12a3 3 0 0 1 3-3h7z"/></svg><span class="sidebar-label">Courses</span></a></li>
                <li><a href="<%= ResolveUrl("~/Admin/Sections.aspx") %>" title="Sections"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><line x1="8" y1="6" x2="21" y2="6"/><line x1="8" y1="12" x2="21" y2="12"/><line x1="8" y1="18" x2="21" y2="18"/><line x1="3" y1="6" x2="3.01" y2="6"/><line x1="3" y1="12" x2="3.01" y2="12"/><line x1="3" y1="18" x2="3.01" y2="18"/></svg><span class="sidebar-label">Sections</span></a></li>
            </ul>
        </div>
        <div class="sidebar-group">
            <span class="sidebar-group-title sidebar-label">Content</span>
            <ul class="sidebar-menu">
                <li><a href="<%= ResolveUrl("~/Admin/Videos.aspx") %>" title="Videos"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="10"/><path d="m10 8 6 4-6 4z"/></svg><span class="sidebar-label">Videos</span></a></li>
                <li><a href="<%= ResolveUrl("~/Admin/PDFResources.aspx") %>" title="PDF Resources"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><path d="M14 2v6h6"/><line x1="16" y1="13" x2="8" y2="13"/><line x1="16" y1="17" x2="8" y2="17"/></svg><span class="sidebar-label">PDF Resources</span></a></li>
                <li><a href="<%= ResolveUrl("~/Admin/Quizzes.aspx") %>" title="Quizzes"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m9 11 3 3L22 4"/><path d="M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11"/></svg><span class="sidebar-label">Quizzes</span></a></li>
                <li><a href="<%= ResolveUrl("~/Admin/Questions.aspx") %>" title="Questions"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="10"/><path d="M9.1 9a3 3 0 0 1 5.8 1c0 2-3 3-3 3"/><line x1="12" y1="17" x2="12.01" y2="17"/></svg><span class="sidebar-label">Questions</span></a></li>
                <li><a href="<%= ResolveUrl("~/Admin/Options.aspx") %>" title="Options"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m3 17 2 2 4-4"/><path d="m3 7 2 2 4-4"/><line x1="13" y1="6" x2="21" y2="6"/><line x1="13" y1="12" x2="21" y2="12"/><line x1="13" y1="18" x2="21" y2="18"/></svg><span class="sidebar-label">Options</span></a></li>
            </ul>
        </div>
        <div class="sidebar-group">
            <span class="sidebar-group-title sidebar-label">Learners</span>
            <ul class="sidebar-menu">
                <li><a href="<%= ResolveUrl("~/Admin/Users.aspx") %>" title="Users"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg><span class="sidebar-label">Users</span></a></li>
                <li><a href="<%= ResolveUrl("~/Admin/Enrollments.aspx") %>" title="Enrollments"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="8.5" cy="7" r="4"/><path d="m16 11 2 2 4-4"/></svg><span class="sidebar-label">Enrollments</span></a></li>
            </ul>
        </div>
        <div class="sidebar-group">
            <span class="sidebar-group-title sidebar-label">Reporting</span>
            <ul class="sidebar-menu">
                <li><a href="<%= ResolveUrl("~/Admin/Reports.aspx") %>" title="Reports"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M18 20V10"/><path d="M12 20V4"/><path d="M6 20v-6"/></svg><span class="sidebar-label">Reports</span></a></li>
            </ul>
        </div>
        <div class="sidebar-group">
            <span class="sidebar-group-title sidebar-label">Communication</span>
            <ul class="sidebar-menu">
                <li><a href="<%= ResolveUrl("~/Admin/ContactMessages.aspx") %>" title="Contact Messages"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="2" y="4" width="20" height="16" rx="2"/><path d="m22 7-10 6L2 7"/></svg><span class="sidebar-label">Contact Messages</span></a></li>
            </ul>
        </div>
        <div class="sidebar-group">
            <span class="sidebar-group-title sidebar-label">System</span>
            <ul class="sidebar-menu">
                <li><a href="<%= ResolveUrl("~/Admin/Settings.aspx") %>" title="Settings"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 1 1-4 0v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 1 1 0-4h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 1 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 1 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1z"/></svg><span class="sidebar-label">Settings</span></a></li>
                <li><a href="<%= ResolveUrl("~/Account/Logout.aspx") %>" class="logout-link" title="Logout"><svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/><path d="m16 17 5-5-5-5"/><line x1="21" y1="12" x2="9" y2="12"/></svg><span class="sidebar-label">Logout</span></a></li>
            </ul>
        </div>
    </nav>
    <button type="button" class="sidebar-collapse" id="sidebarCollapseBtn" aria-label="Collapse sidebar" title="Collapse sidebar">
        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m11 17-5-5 5-5"/><path d="m18 17-5-5 5-5"/></svg>
    </button>
</aside>
