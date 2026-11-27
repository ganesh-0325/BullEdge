<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="BullEdge.Learner.Dashboard" MasterPageFile="~/Masterpages/Learner.Master" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="page-header">
        <div class="container welcome-row">
            <div class="avatar" aria-hidden="true"><asp:Literal ID="litAvatar" runat="server" /></div>
            <div class="welcome-text">
                <h1>Welcome back, <%: BullEdge.Helpers.SessionHelper.FullName %></h1>
                <p>Pick up where you left off or explore something new.</p>
            </div>
        </div>
    </section>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <section class="section">
            <div class="container" style="max-width:640px;">
                <div class="empty-card">
                    <h3>Start Your Learning Journey</h3>
                    <p>You haven&#39;t enrolled in a course yet. Explore our courses and start learning step by step.</p>
                    <p><a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-primary btn-lg">Explore Courses</a></p>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlContinue" runat="server" Visible="false">
        <section class="section dash-section">
            <div class="container">
                <div class="section-header">
                    <h2>Continue Learning</h2>
                    <p class="section-subtitle">Pick up exactly where you stopped.</p>
                </div>
                <div class="dash-grid">
                    <asp:Repeater ID="rptContinue" runat="server">
                        <ItemTemplate>
                            <div class="dash-course-card">
                                <div class="dash-course-body">
                                    <span class='<%# Eval("LevelCss") %>'><%#: Eval("LevelName") %></span>
                                    <h3><%#: Eval("Title") %></h3>
                                    <div class="progress-meta">
                                        <span>Progress <strong><%# Eval("Percent") %>%</strong></span>
                                        <span class='<%# Eval("StatusCss") %>'><%#: Eval("StatusText") %></span>
                                    </div>
                                    <div class="progress-track"><div class="progress-fill" style='width: <%# Eval("Percent") %>%;'></div></div>
                                    <p class="next-label">Next: <strong><%#: Eval("NextText") %></strong></p>
                                    <asp:HyperLink ID="lnkContinue" runat="server" NavigateUrl='<%# Eval("ContinueUrl") %>' CssClass="btn btn-primary"><%#: Eval("ButtonText") %></asp:HyperLink>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlMyCourses" runat="server" Visible="false">
        <section class="section dash-section">
            <div class="container">
                <div class="section-header">
                    <h2>My Courses</h2>
                </div>
                <asp:Repeater ID="rptMyCourses" runat="server">
                    <ItemTemplate>
                        <div class="my-course-row">
                            <div class="my-course-info">
                                <span class='<%# Eval("LevelCss") %>'><%#: Eval("LevelName") %></span>
                                <h4><%#: Eval("Title") %></h4>
                                <p><%# Eval("Percent") %>% complete · <%#: Eval("StatusText") %></p>
                            </div>
                            <asp:HyperLink ID="lnkOpen" runat="server" NavigateUrl='<%# Eval("ContinueUrl") %>' CssClass="btn btn-outline"><%#: Eval("ButtonText") %></asp:HyperLink>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlSummary" runat="server" Visible="false">
        <section class="section dash-section">
            <div class="container">
                <div class="section-header">
                    <h2>Your Learning Progress</h2>
                </div>
                <div class="summary-grid">
                    <div class="summary-box">
                        <span class="summary-number"><asp:Literal ID="litInProgress" runat="server" /></span>
                        <span class="summary-label">Courses in Progress</span>
                    </div>
                    <div class="summary-box">
                        <span class="summary-number"><asp:Literal ID="litCompleted" runat="server" /></span>
                        <span class="summary-label">Completed Courses</span>
                    </div>
                    <div class="summary-box">
                        <span class="summary-number"><asp:Literal ID="litOverall" runat="server" />%</span>
                        <span class="summary-label">Overall Progress</span>
                    </div>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlExplore" runat="server" Visible="false">
        <section class="section dash-section courses-section">
            <div class="container">
                <div class="section-header">
                    <h2>Explore More Courses</h2>
                    <p class="section-subtitle">New topics outside your current enrollments.</p>
                </div>
                <div class="courses-grid">
                    <asp:Repeater ID="rptExplore" runat="server">
                        <ItemTemplate>
                            <div class="course-card">
                                <div class="course-visual navy course-card-image"><%# GetCourseVisual(Eval("ThumbUrl"), Eval("Title"), Eval("Initials")) %></div>
                                <div class="course-card-body">
                                    <div class="course-card-badges">
                                        <span class='<%# Eval("LevelCss") %>'><%#: Eval("LevelName") %></span>
                                        <span class="badge badge-gray"><%#: Eval("CategoryName") %></span>
                                    </div>
                                    <h3 class="course-card-title"><%#: Eval("Title") %></h3>
                                    <p class="course-card-description"><%#: Eval("ShortDescription") %></p>
                                    <div class="course-card-footer">
                                        <asp:HyperLink ID="lnkView" runat="server" NavigateUrl='<%# Eval("DetailsUrl") %>' CssClass="btn btn-primary">View Course</asp:HyperLink>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlCertificates" runat="server" Visible="false">
        <section class="section dash-section">
            <div class="container">
                <div class="section-header">
                    <h2>Your Certificates</h2>
                </div>
                <asp:Repeater ID="rptCertificates" runat="server">
                    <ItemTemplate>
                        <div class="my-course-row">
                            <div class="my-course-info">
                                <span class="badge badge-gold">Completed</span>
                                <h4><%#: Eval("Title") %></h4>
                                <p>Certificate earned</p>
                            </div>
                            <asp:HyperLink ID="lnkCert" runat="server" NavigateUrl='<%# Eval("CertificateUrl") %>' CssClass="btn btn-outline">View Certificate</asp:HyperLink>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </section>
    </asp:Panel>

</asp:Content>
