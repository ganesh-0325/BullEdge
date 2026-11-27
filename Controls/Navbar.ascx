<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Navbar.ascx.cs" Inherits="BullEdge.Controls.Navbar" %>

<nav id="navBar" runat="server" class="navbar">
    <div class="navbar-container">
        <a id="navbarBrand" runat="server" class="navbar-brand">
            <img src="<%= ResolveUrl("~/Content/Images/logo.png") %>" alt="BullEdge" class="navbar-logo" onerror="this.style.display='none';" />
            <span>BullEdge</span>
        </a>
        <button type="button" class="navbar-toggle" onclick="toggleMenu(this)" aria-label="Menu" aria-expanded="false" aria-controls="publicNav">
            <span></span><span></span><span></span>
        </button>
        <ul class="navbar-links" id="publicNav">
            <!-- Guest Navigation -->
            <asp:PlaceHolder ID="phGuest" runat="server">
                <li><a href="<%= ResolveUrl("~/Default.aspx") %>">Home</a></li>
                <li><a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>">Courses</a></li>
                <li><a href="<%= ResolveUrl("~/Guest/About.aspx") %>">About</a></li>
                <li><a href="<%= ResolveUrl("~/Guest/Contact.aspx") %>">Contact</a></li>
                <li><a href="<%= ResolveUrl("~/Account/Login.aspx") %>" class="btn-nav-login">Login</a></li>
                <li><a href="<%= ResolveUrl("~/Account/Register.aspx") %>" class="btn-nav-register">Get Started</a></li>
            </asp:PlaceHolder>

            <!-- Learner Navigation -->
            <asp:PlaceHolder ID="phLearner" runat="server" Visible="false">
                <li><a href="<%= ResolveUrl("~/Learner/Dashboard.aspx") %>">Dashboard</a></li>
                <li><a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>">Courses</a></li>
                <li><a href="<%= ResolveUrl("~/Learner/MyCourses.aspx") %>">My Courses</a></li>
                <li><a href="<%= ResolveUrl("~/Learner/Progress.aspx") %>">Progress</a></li>
                <li><a href="<%= ResolveUrl("~/Learner/Certificates.aspx") %>">Certificates</a></li>
                <li><a href="<%= ResolveUrl("~/Learner/Settings.aspx") %>">Settings</a></li>
                <li><span class="nav-user">Hi, <asp:Literal ID="litUserName" runat="server" Mode="Encode" /></span></li>
                <li><a href="<%= ResolveUrl("~/Account/Logout.aspx") %>" class="btn-nav-logout">Logout</a></li>
            </asp:PlaceHolder>

            <!-- Admin Navigation -->
            <asp:PlaceHolder ID="phAdmin" runat="server" Visible="false">
                <li><a href="<%= ResolveUrl("~/Admin/Dashboard.aspx") %>">Admin Dashboard</a></li>
                <li><a href="<%= ResolveUrl("~/Account/Logout.aspx") %>" class="btn-nav-logout">Logout</a></li>
            </asp:PlaceHolder>
        </ul>
    </div>
</nav>

<script type="text/javascript">
    /**
     * @param {HTMLButtonElement} btn
     */
    function toggleMenu(btn) {
        /** @type {HTMLUListElement|null} */
        var nav = document.getElementById('publicNav');
        if (nav) {
            var isActive = nav.classList.toggle('active');
            if (btn) {
                btn.setAttribute('aria-expanded', isActive);
            }
        }
    }
    (function () {
        function markActive() {
            try {
                var path = window.location.pathname.toLowerCase();
                var onHome = (path === '/' || path.slice(-13) === '/default.aspx');
                /** @type {NodeListOf<HTMLAnchorElement>} */
                var links = document.querySelectorAll('#publicNav a');
                for (var i = 0; i < links.length; i++) {
                    var href = links[i].getAttribute('href');
                    if (!href || href === '#') continue;
                    var h = href.toLowerCase();
                    var file = h.substring(h.lastIndexOf('/') + 1);
                    var isGuestLink = h.indexOf('/guest/') >= 0;
                    var isLearnerLink = h.indexOf('/learner/') >= 0;

                    // Helper: check if current page matches a specific file exactly
                    function isCurrentPage(targetFile) {
                        var currentFile = path.substring(path.lastIndexOf('/') + 1);
                        return currentFile === targetFile;
                    }

                    // Guest pages
                    if (file === 'default.aspx') {
                        if (onHome) links[i].classList.add('active');
                    } else if (file === 'courses.aspx' && isCurrentPage('courses.aspx')
                        && path.indexOf('coursedetails') < 0) {
                        // Only activate guest Courses link for guest pages
                        if (isGuestLink || (!isLearnerLink && path.indexOf('/guest/') >= 0)) {
                            links[i].classList.add('active');
                        }
                    } else if (file === 'about.aspx' && isCurrentPage('about.aspx')) {
                        links[i].classList.add('active');
                    } else if (file === 'contact.aspx' && isCurrentPage('contact.aspx')) {
                        links[i].classList.add('active');
                    }
                    // Learner pages - EXPLICIT CONDITIONS ONLY
                    else if (file === 'dashboard.aspx' && isCurrentPage('dashboard.aspx')) {
                        links[i].classList.add('active');
                    } else if (file === 'settings.aspx' && isCurrentPage('settings.aspx')) {
                        links[i].classList.add('active');
                    } else if (file === 'mycourses.aspx' && isCurrentPage('mycourses.aspx')) {
                        links[i].classList.add('active');
                    } else if (file === 'progress.aspx' && isCurrentPage('progress.aspx')) {
                        links[i].classList.add('active');
                    } else if (file === 'certificates.aspx' && isCurrentPage('certificates.aspx')) {
                        links[i].classList.add('active');
                    } else if (file === 'certificate.aspx' && isCurrentPage('certificate.aspx')) {
                        /** @type {HTMLAnchorElement|null} */
                        var certs = document.querySelector('#publicNav a[href*="certificates.aspx"]');
                        if (certs) certs.classList.add('active');
                    } else if (file === 'courses.aspx' && isLearnerLink && isCurrentPage('courses.aspx')) {
                        // Learner's Courses link (points to /Guest/Courses.aspx) - only active on actual Courses page
                        links[i].classList.add('active');
                    } else if (file === 'learning.aspx' && isCurrentPage('learning.aspx')) {
                        /** @type {HTMLAnchorElement|null} */
                        var mycourses = document.querySelector('#publicNav a[href*="mycourses.aspx"]');
                        if (mycourses) mycourses.classList.add('active');
                    } else if (file === 'lesson.aspx' && isCurrentPage('lesson.aspx')) {
                        /** @type {HTMLAnchorElement|null} */
                        var mycourses = document.querySelector('#publicNav a[href*="mycourses.aspx"]');
                        if (mycourses) mycourses.classList.add('active');
                    } else if (file === 'quiz.aspx' && isCurrentPage('quiz.aspx')) {
                        /** @type {HTMLAnchorElement|null} */
                        var mycourses = document.querySelector('#publicNav a[href*="mycourses.aspx"]');
                        if (mycourses) mycourses.classList.add('active');
                    } else if (file === 'quizresult.aspx' && isCurrentPage('quizresult.aspx')) {
                        /** @type {HTMLAnchorElement|null} */
                        var mycourses = document.querySelector('#publicNav a[href*="mycourses.aspx"]');
                        if (mycourses) mycourses.classList.add('active');
                    } else if (file === 'finalassessment.aspx' && isCurrentPage('finalassessment.aspx')) {
                        /** @type {HTMLAnchorElement|null} */
                        var mycourses = document.querySelector('#publicNav a[href*="mycourses.aspx"]');
                        if (mycourses) mycourses.classList.add('active');
                    } else if (file === 'finalassessmentresult.aspx' && isCurrentPage('finalassessmentresult.aspx')) {
                        /** @type {HTMLAnchorElement|null} */
                        var mycourses = document.querySelector('#publicNav a[href*="mycourses.aspx"]');
                        if (mycourses) mycourses.classList.add('active');
                    }
                }
            } catch (e) { /* no-op */ }
        }
        function handleResize() {
            /** @type {HTMLUListElement|null} */
            var nav = document.getElementById('publicNav');
            /** @type {HTMLButtonElement|null} */
            var btn = document.querySelector('.navbar-toggle');
            if (window.innerWidth > 768 && nav) {
                nav.classList.remove('active');
                if (btn) btn.setAttribute('aria-expanded', 'false');
            }
        }
        if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', markActive);
        else markActive();
        window.addEventListener('resize', handleResize);
    })();
</script>