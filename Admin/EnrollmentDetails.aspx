<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EnrollmentDetails.aspx.cs" Inherits="BullEdge.Admin.EnrollmentDetails" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Enrollment Details</h2>
    <p class="section-subtitle">Read-only record. Progress, scores and certificates are system-controlled.</p>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <asp:Panel ID="pnlDetails" runat="server" Visible="false">
        <div class="admin-panel">
            <h3>Enrollment</h3>
            <div class="form-row">
                <div class="form-group">
                    <span class="form-label">Learner</span>
                    <p><asp:Literal ID="litLearner" runat="server" Mode="Encode" /></p>
                </div>
                <div class="form-group">
                    <span class="form-label">Course</span>
                    <p><asp:Literal ID="litCourse" runat="server" Mode="Encode" /></p>
                </div>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <span class="form-label">Enrolled</span>
                    <p><asp:Literal ID="litEnrolled" runat="server" /></p>
                </div>
                <div class="form-group">
                    <span class="form-label">Status</span>
                    <p><asp:Literal ID="litStatus" runat="server" /></p>
                </div>
            </div>
            <div class="form-row">
                <div class="form-group">
                    <span class="form-label">Progress</span>
                    <p><asp:Literal ID="litProgress" runat="server" /></p>
                </div>
                <div class="form-group">
                    <span class="form-label">Sections</span>
                    <p><asp:Literal ID="litSections" runat="server" /></p>
                </div>
            </div>
        </div>
        <div class="admin-panel">
            <h3>Assessments</h3>
            <div class="form-group">
                <span class="form-label">Section quizzes completed</span>
                <p><asp:Literal ID="litSectionQuizzes" runat="server" /></p>
            </div>
            <div class="form-group">
                <span class="form-label">Final assessment</span>
                <p><asp:Literal ID="litFinal" runat="server" /></p>
            </div>
        </div>
        <div class="admin-panel">
            <h3>Certificate</h3>
            <div class="form-group">
                <span class="form-label">Certificate</span>
                <p><asp:Literal ID="litCertificate" runat="server" /></p>
            </div>
            <div class="form-group">
                <span class="form-label">Certificate No</span>
                <p><asp:Literal ID="litCertificateNo" runat="server" Mode="Encode" /></p>
            </div>
            <div class="form-group">
                <span class="form-label">Completion</span>
                <p><asp:Literal ID="litCompletion" runat="server" /></p>
            </div>
        </div>
        <div class="admin-actions">
            <asp:HyperLink ID="lnkLearner" runat="server" CssClass="btn btn-outline" Text="View Learner" />
            <a class="btn btn-outline" href="<%= ResolveUrl("~/Admin/Enrollments.aspx") %>">Back to Enrollments</a>
        </div>
    </asp:Panel>
</asp:Content>
