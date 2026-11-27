<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FinalAssessment.aspx.cs" Inherits="BullEdge.Learner.FinalAssessment" MasterPageFile="~/Masterpages/Learner.Master" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="page-header">
        <div class="container">
            <span class="section-badge light">FINAL COURSE ASSESSMENT</span>
            <h1><asp:Literal ID="litAssessmentTitle" runat="server" /></h1>
            <p><asp:Literal ID="litCourseName" runat="server" /></p>
            <p><asp:Literal ID="litAssessmentMeta" runat="server" /></p>
            <p class="section-subtitle">Test your understanding of the complete course. All course sections completed.</p>
        </div>
    </section>

    <section class="section">
        <div class="container" style="max-width:760px;">
            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-error">
                <asp:Label ID="lblError" runat="server" />
            </asp:Panel>

            <asp:Panel ID="pnlAssessment" runat="server" Visible="false">
                <p class="section-subtitle">Read each question carefully and select the best answer.</p>
                <asp:PlaceHolder ID="phQuestions" runat="server" />

                <div class="lesson-nav" style="margin-top:24px;">
                    <asp:HyperLink ID="hypBack" runat="server" CssClass="btn btn-outline">Back to Course</asp:HyperLink>
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit Final Assessment" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                </div>
            </asp:Panel>
        </div>
    </section>

</asp:Content>
