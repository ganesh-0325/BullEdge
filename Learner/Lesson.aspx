<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Lesson.aspx.cs" Inherits="BullEdge.Learner.Lesson" MasterPageFile="~/Masterpages/Learner.Master" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="section">
        <div class="container">
            <div class="breadcrumb"><a href="MyCourses.aspx">My Courses</a> / <asp:Literal ID="litCourseName" runat="server" /></div>
            <h1><asp:Literal ID="litSectionTitle" runat="server" /></h1>
            <p class="text-secondary"><asp:Literal ID="litSectionNumber" runat="server" /></p>
            <p><asp:Label ID="lblStatusBadge" runat="server" /></p>
            <asp:Panel ID="pnlActivity" runat="server" Visible="false">
                <div class="lesson-block">
                    <h3>Section Progress</h3>
                    <ul class="act-list">
                        <li class="act-row"><asp:Literal ID="litActVideo" runat="server" /></li>
                        <li class="act-row"><asp:Literal ID="litActPdf" runat="server" /></li>
                        <li class="act-row"><asp:Literal ID="litActQuiz" runat="server" /></li>
                    </ul>
                </div>
            </asp:Panel>
            
            <div class="course-progress-header">
                <div class="progress-meta"><span>Course Progress</span><span><strong><asp:Literal ID="litCoursePercent" runat="server" />%</strong></span></div>
                <div class="progress-track"><asp:Panel ID="pnlCourseBar" runat="server" CssClass="progress-fill" /></div>
            </div>

            <asp:Panel ID="pnlLocked" runat="server" Visible="false">
                <div class="lock-note">
                    This section is locked. Complete the previous section to continue.
                    <asp:HyperLink ID="hypCurrent" runat="server" CssClass="btn btn-sm btn-outline" style="margin-left:8px;">Go to current section</asp:HyperLink>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlContent" runat="server" Visible="false">
                <div class="learn-layout">
                    <div class="learn-sidebar">
                        <h3>Course Content</h3>
                        <div class="cur-list">
                            <asp:Repeater ID="rptCurriculum" runat="server">
                                <ItemTemplate>
                                    <div class='<%# Eval("RowCss") %>'>
                                        <span class="cur-icon"><asp:Literal runat="server" Text='<%# Eval("IconSvg") %>' Mode="PassThrough" /></span>
                                        <div class="cur-text">
                                            <h4><%#: Eval("Title") %></h4>
                                            <p><%#: Eval("StatusText") %></p>
                                        </div>
                                        <asp:HyperLink ID="lnkOpen" runat="server" Visible='<%# Eval("CanOpen") %>' NavigateUrl='<%# Eval("Url") %>' CssClass="btn btn-sm btn-outline">Open</asp:HyperLink>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>

                    <div class="learn-main">
                        <!-- Video Section - only rendered if videos exist -->
                        <asp:Panel ID="pnlVideoSection" runat="server" Visible="false">
                            <div class="lesson-block">
                                <h3>Video</h3>
                                <p><asp:Label ID="lblVideoBadge" runat="server" /></p>
                                <asp:Repeater ID="rptVideos" runat="server">
                                    <ItemTemplate>
                                        <div class="media-row">
                                            <div class="media-info">
                                                <h4><%#: Eval("Title") %></h4>
                                                <p><%#: Eval("DurationText") %></p>
                                            </div>
                                        </div>
                                        <div style="margin-bottom:12px;"><asp:Literal runat="server" Text='<%# Eval("PlayerHtml") %>' Mode="PassThrough" /></div>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <asp:Panel ID="pnlVideoAction" runat="server" Visible="false">
                                    <p><asp:Button ID="btnMarkVideo" runat="server" Text="Mark Video as Complete" CssClass="btn btn-outline" OnClick="btnMarkVideo_Click" /></p>
                                    <p><asp:Literal ID="litVideoState" runat="server" /></p>
                                </asp:Panel>
                            </div>
                        </asp:Panel>

                        <!-- Reading Section - only rendered if PDFs exist -->
                        <asp:Panel ID="pnlPdfSection" runat="server" Visible="false">
                            <div class="lesson-block">
                                <h3>Reading</h3>
                                <p><asp:Label ID="lblPdfBadge" runat="server" /></p>
                                <asp:Panel ID="pnlPdfLocked" runat="server" Visible="false">
                                    <p class="lock-note">Reading locked — Complete the video to unlock this resource.</p>
                                </asp:Panel>
                                <asp:Repeater ID="rptPdfs" runat="server">
                                    <ItemTemplate>
                                        <div class="media-row">
                                            <div class="media-info">
                                                <h4><%#: Eval("Title") %></h4>
                                                <p>PDF document</p>
                                            </div>
                                            <asp:HyperLink ID="lnkPdf" runat="server" Visible='<%# IsMediaAvailable(Eval("FilePath")) %>' NavigateUrl='<%# Eval("FilePath") %>' Target="_blank" CssClass="btn btn-sm btn-outline">Open PDF</asp:HyperLink>
                                            <asp:Literal runat="server" Text="PDF coming soon." Visible='<%# !IsMediaAvailable(Eval("FilePath")) %>' />
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <asp:Panel ID="pnlPdfAction" runat="server" Visible="false">
                                    <p><asp:Button ID="btnMarkPdf" runat="server" Text="Mark Reading as Complete" CssClass="btn btn-outline" OnClick="btnMarkPdf_Click" /></p>
                                    <p><asp:Literal ID="litPdfState" runat="server" /></p>
                                </asp:Panel>
                            </div>
                        </asp:Panel>

                        <!-- Quiz Section - only rendered if quiz exists -->
                        <asp:Panel ID="pnlQuizSection" runat="server" Visible="false">
                            <div class="lesson-block">
                                <h3>Quiz</h3>
                                <p><strong><asp:Literal ID="litQuizName" runat="server" /></strong></p>
                                <p><asp:Label ID="lblQuizBadge" runat="server" /></p>
                                <p class="lock-note"><asp:Literal ID="litQuizHint" runat="server" /></p>
                                <p><asp:HyperLink ID="hypStartQuiz" runat="server" CssClass="btn btn-primary" Visible="false">Start Quiz</asp:HyperLink></p>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-success">
                            <asp:Literal ID="litMsg" runat="server" />
                        </asp:Panel>
                        <asp:Panel ID="pnlErr" runat="server" Visible="false" CssClass="alert alert-error">
                            <asp:Label ID="lblErr" runat="server" />
                        </asp:Panel>

                        <div class="lesson-nav">
                            <asp:HyperLink ID="hypPrev" runat="server" CssClass="btn btn-outline" Visible="false">Previous Section</asp:HyperLink>
                            <asp:Button ID="btnComplete" runat="server" Text="Complete & Continue" CssClass="btn btn-primary" Visible="false" OnClick="btnComplete_Click" />
                            <asp:HyperLink ID="hypNext" runat="server" CssClass="btn btn-primary" Visible="false">Next Section</asp:HyperLink>
                        </div>
                        <p class="lock-note"><asp:Literal ID="litCompleteHint" runat="server" /></p>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </section>

</asp:Content>