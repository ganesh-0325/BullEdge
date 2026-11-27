<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FinalAssessmentResult.aspx.cs" Inherits="BullEdge.Learner.FinalAssessmentResult" MasterPageFile="~/Masterpages/Learner.Master" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="page-header">
        <div class="container">
            <span class="section-badge light">FINAL ASSESSMENT RESULT</span>
            <h1><asp:Literal ID="litAssessmentTitle" runat="server" /></h1>
            <p><asp:Literal ID="litCourseLine" runat="server" /></p>
        </div>
    </section>

    <section class="section">
        <div class="container" style="max-width:640px;">
            <div class="result-hero">
                <span class="result-score"><asp:Literal ID="litScore" runat="server" />%</span>
                <p><asp:Label ID="lblPassBadge" runat="server" /></p>
                <p class="text-secondary"><asp:Literal ID="litDetail" runat="server" /></p>
                <p class="text-secondary">Passing score: <asp:Literal ID="litPassing" runat="server" />%</p>
                <p class="text-secondary"><asp:Literal ID="litAnswered" runat="server" /></p>
                <p class="text-secondary">Course Status: <asp:Literal ID="litCourseStatus" runat="server" /></p>
                <p class="text-secondary"><asp:Literal ID="litCertNote" runat="server" /></p>
            </div>

            <div class="cta-buttons text-center" style="margin:24px 0;">
                <asp:HyperLink ID="hypViewCert" runat="server" CssClass="btn btn-primary" Visible="false">View Certificate</asp:HyperLink>
                <asp:HyperLink ID="hypContinue" runat="server" CssClass="btn btn-primary" Visible="false">Continue Learning</asp:HyperLink>
                <asp:HyperLink ID="hypRetry" runat="server" CssClass="btn btn-primary" Visible="false">Retry Assessment</asp:HyperLink>
                <asp:HyperLink ID="hypReview" runat="server" CssClass="btn btn-outline">Review Course</asp:HyperLink>
            </div>

            <div class="course-detail-card">
                <h2>Your Attempts</h2>
                <asp:Repeater ID="rptAttempts" runat="server">
                    <ItemTemplate>
                        <div class="attempt-row">
                            <span><%# Eval("AttemptedAt", "{0:g}") %></span>
                            <span><%# Eval("Score") %> / <%# Eval("MaxScore") %> points</span>
                            <span class='<%# (bool)Eval("IsPassed") ? "badge badge-green" : "badge badge-gray" %>'><%# (bool)Eval("IsPassed") ? "Passed" : "Not passed" %></span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

</asp:Content>
