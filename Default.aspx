<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BullEdge.Default" MasterPageFile="~/Masterpages/Site.Master" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Hero Section -->
    <section class="hero-section">
        <div class="container hero-grid">
            <div class="hero-content">
                <span class="hero-badge anim-fade-up">PERSONALIZED TRADING EDUCATION</span>
                <h1 class="anim-fade-up">Master the Markets<br />at <span class="hero-accent">Your Own Pace</span></h1>
                <p class="anim-fade-up d1">Build a strong foundation in trading through structured, practical, and easy-to-follow learning. Learn market fundamentals, technical analysis, risk management, and trading concepts step by step.</p>
                <div class="hero-buttons anim-fade-up d2">
                    <asp:HyperLink ID="hypStartLearning" runat="server" CssClass="btn btn-primary btn-lg" NavigateUrl="~/Account/Register.aspx">Start Learning Free</asp:HyperLink>
                    <a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-outline btn-lg">Browse Courses</a>
                </div>
            </div>
            <div class="hero-visual anim-fade-up d2">
                <div class="progress-card" id="progressCard">
                    <div class="progress-card-header">
                        <span class="progress-dot"></span>
                        <h4>Learning Progress</h4>
                        <span class="progress-pct">82%</span>
                    </div>
                    <div class="progress-track">
                        <div class="progress-fill" style="width: 82%;"></div>
                    </div>
                    <div class="progress-row">
                        <span>Technical Analysis</span>
                        <span class="badge badge-green">In Progress</span>
                    </div>
                    <div class="progress-track small">
                        <div class="progress-fill blue" style="width: 64%;"></div>
                    </div>
                    <div class="progress-row">
                        <span>Risk Management</span>
                        <span class="badge badge-blue">Up Next</span>
                    </div>
                    <div class="progress-track small">
                        <div class="progress-fill blue" style="width: 30%;"></div>
                    </div>
                    <div class="progress-row level-row">
                        <span>Current Level</span>
                        <span class="badge badge-gold">Intermediate</span>
                    </div>
                    <p class="progress-note">Educational progress visualization. No live market data.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- Hero Feature Row -->
    <section class="hero-features">
        <div class="container hero-features-grid">
            <div class="hero-feature reveal">
                <div class="hero-feature-icon" aria-hidden="true">
                    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>
                </div>
                <div class="hero-feature-text">
                    <h4>3 Learner Levels</h4>
                    <p>Beginner to advanced paths.</p>
                </div>
            </div>
            <div class="hero-feature reveal">
                <div class="hero-feature-icon" aria-hidden="true">
                    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="m12 2 10 5.5-10 5.5L2 7.5z"/><path d="m2 12.5 10 5.5 10-5.5"/><path d="m2 17.5 10 5.5 10-5.5"/></svg>
                </div>
                <div class="hero-feature-text">
                    <h4>Structured Learning</h4>
                    <p>Guided lessons in order.</p>
                </div>
            </div>
            <div class="hero-feature reveal">
                <div class="hero-feature-icon" aria-hidden="true">
                    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="8" r="6"/><path d="M15.5 13 17 22l-5-3-5 3 1.5-9"/></svg>
                </div>
                <div class="hero-feature-text">
                    <h4>Practical Knowledge</h4>
                    <p>Skills you can apply.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- Clear Path Section -->
    <section class="section intro-section">
        <div class="container">
            <div class="section-header text-center">
                <span class="section-badge">Structured Education</span>
                <h2>Learn Trading with a Clear Path</h2>
                <p class="section-subtitle">Follow a guided path from fundamentals to confident, disciplined learning.</p>
            </div>
            <div class="path-grid">
                <div class="path-card reveal">
                    <div class="path-icon">
                        <svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M2 4h6a4 4 0 0 1 4 4v12a3 3 0 0 0-3-3H2z"/><path d="M22 4h-6a4 4 0 0 0-4 4v12a3 3 0 0 1 3-3h7z"/></svg>
                    </div>
                    <span class="path-step">STEP 1 — LEARN</span>
                    <h3>Learn Step by Step</h3>
                    <p>Short structured lessons that build on each other, from market basics to analysis skills.</p>
                </div>
                <span class="path-connector" aria-hidden="true"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="m13 6 6 6-6 6"/></svg></span>
                <div class="path-card reveal">
                    <div class="path-icon">
                        <svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="8" y="2" width="8" height="4" rx="1"/><path d="M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2"/><path d="m9 14 2 2 4-4"/></svg>
                    </div>
                    <span class="path-step">STEP 2 — PRACTICE</span>
                    <h3>Practice Your Knowledge</h3>
                    <p>Quizzes and exercises after every section help you apply what you learn.</p>
                </div>
                <span class="path-connector" aria-hidden="true"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="m13 6 6 6-6 6"/></svg></span>
                <div class="path-card reveal">
                    <div class="path-icon">
                        <svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M23 6l-9.5 9.5-5-5L1 18"/><path d="M17 6h6v6"/></svg>
                    </div>
                    <span class="path-step">STEP 3 — PROGRESS</span>
                    <h3>Track Your Progress</h3>
                    <p>See completed lessons, quiz scores and course progress in one place.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- Learning Levels -->
    <section class="section step-section">
        <div class="container">
            <div class="section-header text-center">
                <span class="section-badge">Learning Levels</span>
                <h2>Choose Your Learning Level</h2>
                <p class="section-subtitle">Start where you are. Move forward when you are ready.</p>
            </div>
            <div class="levels-grid">
                <div class="level-card reveal">
                    <span class="badge badge-green">Beginner</span>
                    <h3>Beginner</h3>
                    <p>Market fundamentals, key terms, how exchanges work and first concepts.</p>
                    <a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-outline">View Beginner Courses</a>
                </div>
                <div class="level-card reveal">
                    <span class="badge badge-blue">Intermediate</span>
                    <h3>Intermediate</h3>
                    <p>Technical analysis, chart reading, trends, support and resistance.</p>
                    <a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-outline">View Intermediate Courses</a>
                </div>
                <div class="level-card reveal">
                    <span class="badge badge-gold">Advanced</span>
                    <h3>Advanced</h3>
                    <p>Indicators, risk management, psychology and strategy building.</p>
                    <a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-outline">View Advanced Courses</a>
                </div>
            </div>
        </div>
    </section>

    <!-- Featured Courses -->
    <section class="section courses-section">
        <div class="container">
            <div class="section-header">
                <div>
                    <span class="section-badge">Popular Courses</span>
                    <h2>Featured Courses</h2>
                    <p class="section-subtitle">Start with these foundation courses.</p>
                </div>
                <a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-outline">View All Courses</a>
            </div>
            <asp:Literal ID="litFeaturedEmpty" runat="server" />
            <asp:Panel ID="pnlFeatured" runat="server">
            <div class="courses-grid">
                <asp:Repeater ID="rptFeatured" runat="server">
                    <ItemTemplate>
                        <div class="course-card reveal">
                            <div class='<%# Eval("VisualCss") %> course-card-image'><%# GetCourseVisual(Eval("ThumbUrl"), Eval("Title"), Eval("Initials")) %></div>
                            <div class="course-card-body">
                                <div class="course-card-badges">
                                    <span class='<%# Eval("LevelCss") %>'><%#: Eval("LevelName") %></span>
                                    <span class="badge badge-gray"><%#: Eval("CategoryName") %></span>
                                </div>
                                <h3 class="course-card-title"><%#: Eval("Title") %></h3>
                                <p class="course-card-description"><%#: Eval("ShortDescription") %></p>
                                <div class="course-card-info">
                                    <span><strong><%# Eval("LessonCount") %></strong> <%# Eval("LessonText") %></span>
                                    <span><strong><%# Eval("DurationHours") %></strong> <%# Eval("HourText") %></span>
                                </div>
                                <div class="course-card-footer">
                                    <asp:HyperLink ID="lnkView" runat="server" NavigateUrl='<%# Eval("DetailsUrl") %>' CssClass="btn btn-primary">View Course</asp:HyperLink>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            </asp:Panel>
        </div>
    </section>

    <!-- Learning Journey -->
    <section class="section journey-section">
        <div class="container">
            <div class="section-header text-center">
                <span class="section-badge">Your Journey</span>
                <h2>Learning Journey</h2>
                <p class="section-subtitle">Six simple steps from discovery to completion.</p>
            </div>
            <div class="journey-grid six">
                <div class="journey-card reveal"><div class="journey-step">1</div><h4>Discover</h4><p>Browse courses and find your level.</p></div>
                <div class="journey-card reveal"><div class="journey-step">2</div><h4>Enroll</h4><p>Join a course free and start learning.</p></div>
                <div class="journey-card reveal"><div class="journey-step">3</div><h4>Learn</h4><p>Study video lessons and guides.</p></div>
                <div class="journey-card reveal"><div class="journey-step">4</div><h4>Practice</h4><p>Complete quizzes and exercises.</p></div>
                <div class="journey-card reveal"><div class="journey-step">5</div><h4>Progress</h4><p>Track lessons and scores.</p></div>
                <div class="journey-card reveal"><div class="journey-step">6</div><h4>Complete</h4><p>Earn a certificate of completion.</p></div>
            </div>
        </div>
    </section>

    <!-- CTA -->
    <section class="section cta-section">
        <div class="container">
            <div class="cta-content">
                <h2>Ready to Start Learning?</h2>
                <p>Create a free account, enroll in a course and track your progress from day one.</p>
                <div class="cta-buttons">
                    <asp:HyperLink ID="hypStartLearningCta" runat="server" CssClass="btn btn-primary btn-lg" NavigateUrl="~/Account/Register.aspx">Start Learning Free</asp:HyperLink>
                    <a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-outline btn-lg">Browse Courses</a>
                </div>
            </div>
        </div>
    </section>

    <script type="text/javascript">
        (function () {
            function revealOnScroll() {
                var els = document.querySelectorAll('.reveal');
                if (!('IntersectionObserver' in window)) {
                    for (var i = 0; i < els.length; i++) els[i].classList.add('in-view');
                    return;
                }
                var obs = new IntersectionObserver(function (entries) {
                    for (var k = 0; k < entries.length; k++) {
                        if (entries[k].isIntersecting) {
                            entries[k].target.classList.add('in-view');
                            obs.unobserve(entries[k].target);
                        }
                    }
                }, { threshold: 0.15 });
                for (var j = 0; j < els.length; j++) obs.observe(els[j]);
            }
            function animateProgress() {
                var card = document.getElementById('progressCard');
                if (!card) return;
                if (!('IntersectionObserver' in window)) { card.classList.add('in-view'); return; }
                var obs2 = new IntersectionObserver(function (entries) {
                    if (entries[0].isIntersecting) { card.classList.add('in-view'); obs2.disconnect(); }
                }, { threshold: 0.3 });
                obs2.observe(card);
            }
            if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', function () { revealOnScroll(); animateProgress(); });
            else { revealOnScroll(); animateProgress(); }
        })();
    </script>

</asp:Content>
