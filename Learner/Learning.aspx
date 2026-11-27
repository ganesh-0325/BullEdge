<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Learning.aspx.cs" Inherits="BullEdge.Learner.Learning" MasterPageFile="~/Masterpages/Learner.Master" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="page-header">
        <div class="container">
            <span class="section-badge light">LEARNING</span>
            <h1><asp:Literal ID="litCourseTitle" runat="server" /></h1>
            <p><asp:Literal ID="litCourseMeta" runat="server" /></p>
            <div style="max-width:480px;margin:20px auto 0;text-align:left;">
                <div class="progress-meta"><span>Overall progress</span><span><strong><asp:Literal ID="litPercent" runat="server" />%</strong></span></div>
                <div class="progress-track"><asp:Panel ID="pnlBar" runat="server" CssClass="progress-fill" /></div>
            </div>
        </div>
    </section>

    <section class="section">
        <div class="container" style="max-width:760px;">
            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-error">
                <asp:Label ID="lblError" runat="server" />
            </asp:Panel>
            <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success">
                <asp:Label ID="lblSuccess" runat="server" />
            </asp:Panel>
            <div class="section-header">
                <h2>Course Content</h2>
                <p class="section-subtitle">Sections unlock one after another as you complete them.</p>
            </div>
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
                <asp:Panel ID="pnlFinal" runat="server" Visible="false">
                    <div class="cur-item" style="margin-top:12px;">
                        <span class="cur-icon"><asp:Literal ID="litFinalIcon" runat="server" Mode="PassThrough" /></span>
                        <div class="cur-text">
                            <h4>Final Assessment</h4>
                            <p><asp:Literal ID="litFinalStatus" runat="server" /></p>
                        </div>
                        <asp:HyperLink ID="hypFinal" runat="server" Visible="false" NavigateUrl="#" CssClass="btn btn-sm btn-outline">Take Final Assessment</asp:HyperLink>
                        <asp:HyperLink ID="hypCert" runat="server" Visible="false" NavigateUrl="#" CssClass="btn btn-sm btn-primary" style="margin-left:8px;">View Certificate</asp:HyperLink>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </section>

</asp:Content>
