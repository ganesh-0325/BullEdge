<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Certificates.aspx.cs" Inherits="BullEdge.Learner.Certificates" MasterPageFile="~/Masterpages/Learner.Master" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="page-header">
        <div class="container">
            <span class="section-badge light">CERTIFICATES</span>
            <h1>My Certificates</h1>
            <p>Certificates you've earned from BullEdge.</p>
        </div>
    </section>

    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-error">
        <asp:Label ID="lblError" runat="server" />
    </asp:Panel>
    <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblSuccess" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <section class="section">
            <div class="container" style="max-width:640px;">
                <div class="empty-card">
                    <h3>No certificates yet</h3>
                    <p>Complete a BullEdge course to earn your first certificate.</p>
                    <p><a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-primary btn-lg">Explore Courses</a></p>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlList" runat="server" Visible="false">
        <section class="section">
            <div class="container">
                <div class="dash-grid">
                    <asp:Repeater ID="rptCertificates" runat="server">
                        <ItemTemplate>
                            <div class="dash-course-card">
                                <div class="dash-course-body">
                                    <span class="badge badge-gold">Completed</span>
                                    <h3><%#: Eval("CourseTitle") %></h3>
                                    <div class="progress-meta">
                                        <span>Certificate No: <strong><%#: Eval("CertificateNumber") %></strong></span>
                                    </div>
                                    <p class="next-label">Completed: <strong><%#: Eval("CompletedDate") %></strong></p>
                                    <p><asp:HyperLink ID="lnkView" runat="server" NavigateUrl='<%# Eval("CertificateUrl") %>' CssClass="btn btn-primary">View Certificate</asp:HyperLink></p>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </section>
    </asp:Panel>

</asp:Content>
