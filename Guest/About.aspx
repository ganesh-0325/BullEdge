<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="BullEdge.Guest.About" MasterPageFile="~/Masterpages/Site.Master" %>
<%-- BullEdge: Information about the BullEdge platform. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- 1. About Hero -->
    <section class="page-header about-hero">
        <div class="container">
            <span class="section-badge light anim-fade-up">ABOUT BULLEDGE</span>
            <h1 class="anim-fade-up">Learn Trading With Structure, Not Noise.</h1>
            <p class="anim-fade-up d1">BullEdge is a trading education platform designed to help learners build market knowledge through structured courses, practical learning activities, quizzes and measurable progress.</p>
            <div class="hero-buttons center anim-fade-up d2">
                <a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-primary btn-lg">Explore Courses</a>
                <a href="<%= ResolveUrl("~/Account/Register.aspx") %>" class="btn btn-outline btn-lg">Get Started</a>
            </div>
        </div>
    </section>

    <!-- 2. What is BullEdge? -->

    <section class="section">
        <div class="container narrow">
            <div class="course-detail-card reveal">
                <h2>What is BullEdge?</h2>
                <p>BullEdge provides a structured learning environment for people who want to understand trading concepts step by step.</p>
                <p>The platform organizes learning into clear levels, courses, sections, lessons, quizzes and progress tracking so learners can understand what they are learning and what to do next.</p>
                <p class="tagline-strong">Learn trading concepts in a structured, practical and progressive environment.</p>
            </div>
        </div>
    </section>

    <!-- 3. How it works -->
    <section class="section step-section">
        <div class="container narrow">
            <div class="section-header text-center">
                <span class="section-badge">Process</span>
                <h2>How Learning Works</h2>
                <p class="section-subtitle">From discovery to certificate in clear steps.</p>
            </div>
            <ol class="timeline">
                <li class="reveal"><span>Browse Courses</span></li>
                <li class="reveal"><span>Create Account</span></li>
                <li class="reveal"><span>Enroll</span></li>
                <li class="reveal"><span>Learn Section by Section</span></li>
                <li class="reveal"><span>Watch / Read</span></li>
                <li class="reveal"><span>Complete Quiz</span></li>
                <li class="reveal"><span>Track Progress</span></li>
                <li class="reveal"><span>Complete Course</span></li>
                <li class="reveal"><span>Receive Certificate</span></li>
            </ol>
        </div>
    </section>

    <!-- 4. Learner benefits -->
    <section class="section">
        <div class="container">
            <div class="section-header text-center">
                <span class="section-badge">Benefits</span>
                <h2>Designed Around the Learner</h2>
            </div>
            <div class="benefit-grid">
                <div class="benefit-card reveal">
                    <div class="path-icon" aria-hidden="true">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg>
                    </div>
                    <h4>Clear Progress</h4>
                    <p>Learners can see where they are and what comes next.</p>
                </div>
                <div class="benefit-card reveal">
                    <div class="path-icon" aria-hidden="true">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="m12 2 10 5.5-10 5.5L2 7.5z"/><path d="m2 12.5 10 5.5 10-5.5"/><path d="m2 17.5 10 5.5 10-5.5"/></svg>
                    </div>
                    <h4>Structured Learning</h4>
                    <p>Courses are organized into manageable sections.</p>
                </div>
                <div class="benefit-card reveal">
                    <div class="path-icon" aria-hidden="true">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="m9 12 2 2 4-4"/></svg>
                    </div>
                    <h4>Immediate Feedback</h4>
                    <p>Quiz results and completion states provide clear feedback.</p>
                </div>
                <div class="benefit-card reveal">
                    <div class="path-icon" aria-hidden="true">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="M2 12h20"/><path d="M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z"/></svg>
                    </div>
                    <h4>Simple Navigation</h4>
                    <p>The interface keeps important actions easy to find.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- 5. Disclaimer -->
    <section class="section" style="padding-top:0;">
        <div class="container narrow">
            <div class="info-card reveal">
                <h4>Educational Use Only</h4>
                <p>BullEdge is an educational platform designed to support learning about trading and financial market concepts.</p>
                <p>Course content is for educational purposes and does not constitute financial, investment or trading advice.</p>
            </div>
        </div>
    </section>

    <!-- CTA -->
    <section class="section cta-section">
        <div class="container">
            <div class="cta-content">
                <h2>Ready to Start Learning?</h2>
                <p>Explore structured trading education and begin learning at your own pace.</p>
                <div class="cta-buttons">
                    <a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-primary btn-lg">Explore Courses</a>
                    <a href="<%= ResolveUrl("~/Account/Register.aspx") %>" class="btn btn-outline btn-lg">Create Your Account</a>
                </div>
            </div>
        </div>
    </section>

    <script type="text/javascript">
        (function () {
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
        })();
    </script>

</asp:Content>
