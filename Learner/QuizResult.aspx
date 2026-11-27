<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuizResult.aspx.cs" Inherits="BullEdge.Learner.QuizResult" MasterPageFile="~/Masterpages/Learner.Master" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="page-header">
        <div class="container">
            <span class="section-badge light">QUIZ RESULT</span>
            <h1><asp:Literal ID="litQuizTitle" runat="server" /></h1>
            <p><asp:Literal ID="litCourseLine" runat="server" /></p>
        </div>
    </section>

    <section class="section">
        <div class="container" style="max-width:640px;">
            <div class="result-hero">
                <asp:Panel ID="pnlPassed" runat="server" Visible="false">
                    <span class="result-icon pass" aria-hidden="true">
                        <svg width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m5 13 4 4L19 7"/></svg>
                    </span>
                </asp:Panel>
                <asp:Panel ID="pnlFailed" runat="server" Visible="false">
                    <span class="result-icon fail" aria-hidden="true">
                        <svg width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="M12 8v4M12 16h.01"/></svg>
                    </span>
                </asp:Panel>
                <span class="result-score"><asp:Literal ID="litScore" runat="server" />%</span>
                <p><asp:Label ID="lblPassBadge" runat="server" CssClass="badge badge-green" /></p>
                <p class="text-secondary"><asp:Literal ID="litDetail" runat="server" /></p>
                <p class="text-secondary">Passing score: <asp:Literal ID="litPassing" runat="server" />%</p>
                <p class="text-secondary"><asp:Literal ID="litAnswered" runat="server" /></p>
            </div>

            <div class="result-actions">
                <asp:Panel ID="pnlPassedActions" runat="server" Visible="false">
                    <asp:HyperLink ID="hypContinue" runat="server" CssClass="btn btn-primary">Continue Learning</asp:HyperLink>
                </asp:Panel>
                <asp:Panel ID="pnlFailedActions" runat="server" Visible="false">
                    <asp:HyperLink ID="hypRetry" runat="server" CssClass="btn btn-primary">Retry Quiz</asp:HyperLink>
                </asp:Panel>
                <asp:HyperLink ID="hypLesson" runat="server" CssClass="btn btn-outline">Back to Lesson</asp:HyperLink>
            </div>

            <div class="course-detail-card">
                <h2>Your Attempts</h2>
                <asp:Repeater ID="rptAttempts" runat="server">
                    <ItemTemplate>
                        <div class="attempt-row">
                            <span><%# Eval("AttemptedAt", "{0:g}") %></span>
                            <span><%# Eval("Score") %> / <%# Eval("MaxScore") %> points</span>
                            <span class='<%# (bool)Eval("IsPassed") ? "badge badge-green" : "badge badge-gray" %>'><%# (bool)Eval("IsPassed") ? "Passed" : "Not Passed" %></span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

</asp:Content>