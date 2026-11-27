<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Certificate.aspx.cs" Inherits="BullEdge.Learner.Certificate" MasterPageFile="~/Masterpages/Learner.Master" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/Css/certificate.css") %>?v=3" />
    <link href="https://fonts.googleapis.com/css2?family=Great+Vibes&amp;display=swap" rel="stylesheet" />
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="cert-stage">
        <div class="certificate-doc">
            <div class="cert-frame">
                <div class="cert-watermark" aria-hidden="true">B</div>
                <img src="<%= ResolveUrl("~/Content/Images/logo.png") %>" alt="BullEdge" class="cert-logo" />
                <h1 class="cert-title">CERTIFICATE<span>OF COMPLETION</span></h1>
                <div class="cert-divider" aria-hidden="true"><span class="diamond"></span></div>
                <p class="cert-present">This certificate is proudly presented to</p>
                <p class="cert-name"><asp:Literal ID="litLearnerName" runat="server" /></p>
                <p class="cert-present">for successfully completing</p>
                <p class="cert-course"><asp:Literal ID="litCourseTitle" runat="server" /></p>
                <p class="cert-detail">through BullEdge&#39;s structured trading education program.</p>
                <div class="cert-bottom">
                    <div class="cert-col">
                        <span>Completion Date</span>
                        <strong><asp:Literal ID="litCompletionDate" runat="server" /></strong>
                    </div>
                    <div class="cert-seal" aria-hidden="true">
                        <span>BullEdge</span>
                        <strong>Certified</strong>
                    </div>
                    <div class="cert-col">
                        <span class="sig-hand">BullEdge</span>
                        <span class="sig-line">BullEdge Course Director</span>
                    </div>
                </div>
                <div class="cert-foot">
                    <span>Certificate No. <asp:Literal ID="litCertNumber" runat="server" /></span>
                    <span>Issued by BullEdge</span>
                </div>
            </div>
        </div>
        <div class="cert-actions">
            <button type="button" class="btn btn-primary" onclick="window.print();">Print Certificate</button>
            <a href="<%= ResolveUrl("~/Learner/Certificates.aspx") %>" class="btn btn-outline">Back to My Certificates</a>
        </div>
    </section>

</asp:Content>
