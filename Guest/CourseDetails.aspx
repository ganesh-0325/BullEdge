<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CourseDetails.aspx.cs" Inherits="BullEdge.Guest.CourseDetails" MasterPageFile="~/Masterpages/Site.Master" %>
<%-- BullEdge: Course info page: enroll, continue, or view certificate. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlCourse" runat="server" Visible="false">
        <section class="course-detail-header">
            <div class="container">
                <div class="course-detail-grid">
                    <div class="course-detail-info">
                        <div class="course-detail-badges">
                            <asp:Label ID="lblLevelBadge" runat="server" Text="Beginner" />
                            <span class="badge badge-gray"><asp:Literal ID="litCategory" runat="server" /></span>
                            <span class="badge badge-gold">FREE</span>
                        </div>
                        <h1><asp:Literal ID="litTitle" runat="server" /></h1>
                        <p class="course-detail-excerpt"><asp:Literal ID="litExcerpt" runat="server" /></p>
                        <div class="course-detail-meta"><asp:Literal ID="litMeta" runat="server" /></div>
                        <div class="course-detail-actions">
                            <asp:Panel ID="pnlGuestAction" runat="server" Visible="false">
                                <asp:HyperLink ID="hypRegister" runat="server" NavigateUrl="~/Account/Register.aspx" CssClass="btn btn-primary btn-lg">Start Learning Free</asp:HyperLink>
                            </asp:Panel>
                            <asp:Panel ID="pnlEnrollAction" runat="server" Visible="false">
                                <asp:Button ID="btnEnroll" runat="server" Text="Enroll Now — Free" CssClass="btn btn-primary btn-lg" OnClick="btnEnroll_Click" />
                                <p class="text-secondary" style="font-size:0.875rem;">Free Course · No payment required.</p>
                            </asp:Panel>
                            <asp:Panel ID="pnlEnrolledAction" runat="server" Visible="false">
                                <p><span class="badge badge-green">Enrolled</span> <asp:Literal ID="litEnrolledProgress" runat="server" /></p>
                                <asp:HyperLink ID="hypContinue" runat="server" CssClass="btn btn-primary btn-lg">Continue Learning</asp:HyperLink>
                            </asp:Panel>
                            <asp:Panel ID="pnlCompletedAction" runat="server" Visible="false">
                                <p><span class="badge badge-gold">Completed</span></p>
                                <asp:HyperLink ID="hypCertificate" runat="server" Visible="false" CssClass="btn btn-primary btn-lg">View Certificate</asp:HyperLink>
                                <asp:HyperLink ID="hypCompletedCourse" runat="server" CssClass="btn btn-primary btn-lg">Review Course</asp:HyperLink>
                            </asp:Panel>
                            <asp:Panel ID="pnlAdminAction" runat="server" Visible="false">
                                <p class="text-secondary">You are viewing this course as an administrator.</p>
                            </asp:Panel>
                            <a href="Courses.aspx" class="btn btn-outline btn-lg">Back to Courses</a>
                        </div>
                        <asp:Panel ID="pnlEnrollSuccess" runat="server" Visible="false" CssClass="toast toast-success show">
                            <span class="toast-icon" aria-hidden="true"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m5 13 4 4L19 7"/></svg></span>
                            <div class="toast-body">
                                <strong>You&#39;re enrolled!</strong>
                                <p><asp:Literal ID="litSuccessText" runat="server" /></p>
                                <p><asp:HyperLink ID="hypSuccessContinue" runat="server" CssClass="btn btn-sm btn-primary">Continue Learning</asp:HyperLink></p>
                            </div>
                            <button type="button" class="toast-close" aria-label="Dismiss notification" onclick="hideToast(this)"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 6 6 18M6 6l12 12"/></svg></button>
                        </asp:Panel>
                        <asp:Panel ID="pnlEnrollError" runat="server" Visible="false" CssClass="toast toast-error show">
                            <span class="toast-icon" aria-hidden="true"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="M12 8v4M12 16h.01"/></svg></span>
                            <div class="toast-body">
                                <asp:Label ID="lblEnrollError" runat="server" />
                            </div>
                            <button type="button" class="toast-close" aria-label="Dismiss notification" onclick="hideToast(this)"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 6 6 18M6 6l12 12"/></svg></button>
                        </asp:Panel>
                    </div>
                    <div class="course-buy-card">
                        <div class="course-visual navy course-buy-visual"><asp:Literal ID="litCourseVisual" runat="server" /></div>
                        <div class="course-buy-body">
                            <div class="course-price">Free</div>
                            <asp:Button ID="btnEnroll2" runat="server" Text="Enroll Now — Free" CssClass="btn btn-primary" style="width:100%;" Visible="false" OnClick="btnEnroll_Click" />
                            <asp:HyperLink ID="hypBuyPrimary" runat="server" CssClass="btn btn-primary" style="width:100%;" Visible="false">Start Learning</asp:HyperLink>
                            <ul class="course-includes">
                                <li><asp:Literal ID="litIncludeLessons" runat="server" /> <asp:Literal ID="litIncludeLessonsText" runat="server" /></li>
                                <li><asp:Literal ID="litIncludeHours" runat="server" /> <asp:Literal ID="litIncludeHoursText" runat="server" /> on-demand</li>
                                <li>Self-paced learning</li>
                                <li>Certificate on completion</li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <section class="section course-detail-content">
            <div class="container">
                <div class="course-detail-layout">
                    <div class="course-detail-main">
                        <div class="course-detail-card">
                            <h2>About This Course</h2>
                            <p><asp:Literal ID="litDescription" runat="server" /></p>
                            <p>BullEdge is educational and does not provide live trading, brokerage services, trading orders or investment recommendations.</p>
                        </div>
                        <div class="course-detail-card">
                            <h2>What You&#39;ll Learn</h2>
                            <div class="outcomes-grid">
                                <div class="outcome-item"><span class="outcome-icon">✓</span><span>Understand financial/trading concepts</span></div>
                                <div class="outcome-item"><span class="outcome-icon">✓</span><span>Understand technical analysis</span></div>
                                <div class="outcome-item"><span class="outcome-icon">✓</span><span>Identify basic trends</span></div>
                                <div class="outcome-item"><span class="outcome-icon">✓</span><span>Understand support and resistance</span></div>
                                <div class="outcome-item"><span class="outcome-icon">✓</span><span>Understand chart structures</span></div>
                                <div class="outcome-item"><span class="outcome-icon">✓</span><span>Understand basic indicators</span></div>
                                <div class="outcome-item"><span class="outcome-icon">✓</span><span>Understand risk management concepts</span></div>
                            </div>
                        </div>
                        <div class="course-detail-card">
                            <h2>Course Curriculum</h2>
                            <div class="sections-list">
                                <asp:Repeater ID="rptSections" runat="server">
                                    <ItemTemplate>
                                        <details class="section-acc">
                                            <summary>
                                                <span class="section-number"><%# Container.ItemIndex + 1 %></span>
                                                <span class="acc-title"><%#: Eval("Title") %></span>
                                                <svg class="acc-chev" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m6 9 6 6 6-6"/></svg>
                                            </summary>
                                            <div class="acc-body"><asp:Literal runat="server" Text='<%# GetSectionDetails(Eval("SectionId")) %>' Mode="PassThrough" /></div>
                                        </details>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                        <div class="course-detail-card">
                            <h2>Course Resources</h2>
                            <div class="resources-grid">
                                <div class="resource-item"><span class="resource-icon">V</span><div><h4>Video Lessons</h4><p>Structured video lessons with examples.</p></div></div>
                                <div class="resource-item"><span class="resource-icon">P</span><div><h4>PDF Guides</h4><p>Downloadable study materials.</p></div></div>
                                <div class="resource-item"><span class="resource-icon">Q</span><div><h4>Quizzes</h4><p>Check understanding after each section.</p></div></div>
                                <div class="resource-item"><span class="resource-icon">C</span><div><h4>Certificate</h4><p>Earn a certificate on completion.</p></div></div>
                            </div>
                        </div>
                    </div>
                    <div class="course-detail-sidebar">
                        <div class="course-sidebar-card">
                            <h3>Course Summary</h3>
                            <ul class="sidebar-info">
                                <li><span>Level:</span> <strong><asp:Literal ID="litSumLevel" runat="server" /></strong></li>
                                <li><span>Lessons:</span> <strong><asp:Literal ID="litSumLessons" runat="server" /></strong></li>
                                <li><span>Duration:</span> <strong><asp:Literal ID="litSumDuration" runat="server" /></strong></li>
                                <li><span>Category:</span> <strong><asp:Literal ID="litSumCategory" runat="server" /></strong></li>
                                <li><span>Price:</span> <strong class="text-green">Free</strong></li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlSample" runat="server">
        <section class="section">
            <div class="container">
                <div class="empty-state">
                    <h2>Course unavailable</h2>
                    <p><asp:Literal ID="lblSampleReason" runat="server" /></p>
                    <a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-primary">Browse Courses</a>
                </div>
            </div>
        </section>
    </asp:Panel>

    <script type="text/javascript">
        /**
         * @param {HTMLButtonElement} btn
         */
        function hideToast(btn) {
            /** @type {HTMLElement|null} */
            var toast = btn.closest ? btn.closest('.toast') : null;
            if (toast) { toast.style.display = 'none'; }
        }
        (function () {
            /** @type {HTMLElement|null} */
            var toast = document.querySelector('.toast.show');
            if (toast) {
                setTimeout(function () {
                    toast.classList.add('hide');
                    setTimeout(function () { if (toast) toast.style.display = 'none'; }, 400);
                }, 6000);
            }
        })();
    </script>

</asp:Content>
