<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MyCourses.aspx.cs" Inherits="BullEdge.Learner.MyCourses" MasterPageFile="~/Masterpages/Learner.Master" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="page-header">
        <div class="container">
            <h1>My Courses</h1>
            <p>Continue your learning journey and pick up where you left off.</p>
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
                    <h3>Your Learning Journey Starts Here</h3>
                    <p>You haven&#39;t enrolled in any courses yet. Explore BullEdge courses and start learning at your own pace.</p>
                    <p><a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-primary btn-lg">Explore Courses</a></p>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlInProgress" runat="server" Visible="false">
        <section class="section dash-section">
            <div class="container">
                <div class="section-header">
                    <h2>In Progress</h2>
                </div>
                <div class="dash-grid">
                    <asp:Repeater ID="rptInProgress" runat="server">
                        <ItemTemplate>
                            <div class="dash-course-card">
                                <div class="dash-course-body">
                                    <div class="card-badges">
                                        <span class='<%# Eval("LevelCss") %>'><%#: Eval("LevelName") %></span>
                                        <span class="badge badge-gray"><%#: Eval("CategoryName") %></span>
                                    </div>
                                    <h3><%#: Eval("Title") %></h3>
                                    <div class="progress-meta">
                                        <span>Progress <strong><%# Eval("Percent") %>%</strong></span>
                                        <span class='<%# Eval("StatusCss") %>'><%#: Eval("StatusText") %></span>
                                    </div>
                                    <p class="next-label"><%#: Eval("SectionsText") %> · Current: <strong><%#: Eval("CurrentSection") %></strong></p>
                                    <div class="progress-track"><div class="progress-fill" style='width: <%# Eval("Percent") %>%;'></div></div>
                                    <p class="card-actions"><asp:HyperLink ID="lnkContinue" runat="server" NavigateUrl='<%# Eval("ContinueUrl") %>' CssClass="btn btn-primary"><%#: Eval("ButtonText") %></asp:HyperLink></p>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlNotStarted" runat="server" Visible="false">
        <section class="section dash-section">
            <div class="container">
                <div class="section-header">
                    <h2>Not Started</h2>
                </div>
                <div class="dash-grid">
                    <asp:Repeater ID="rptNotStarted" runat="server">
                        <ItemTemplate>
                            <div class="dash-course-card">
                                <div class="dash-course-body">
                                    <div class="card-badges">
                                        <span class='<%# Eval("LevelCss") %>'><%#: Eval("LevelName") %></span>
                                        <span class="badge badge-gray"><%#: Eval("CategoryName") %></span>
                                    </div>
                                    <h3><%#: Eval("Title") %></h3>
                                    <div class="progress-meta">
                                        <span>Progress <strong>0%</strong></span>
                                        <span class="badge badge-gray">Not Started</span>
                                    </div>
                                    <p class="next-label"><%#: Eval("SectionsText") %> · Current: <strong><%#: Eval("CurrentSection") %></strong></p>
                                    <div class="progress-track"><div class="progress-fill" style="width: 0%;"></div></div>
                                    <p class="card-actions"><asp:HyperLink ID="lnkStart" runat="server" NavigateUrl='<%# Eval("ContinueUrl") %>' CssClass="btn btn-primary"><%#: Eval("ButtonText") %></asp:HyperLink></p>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlCompleted" runat="server" Visible="false">
        <section class="section dash-section">
            <div class="container">
                <div class="section-header">
                    <h2>Completed</h2>
                </div>
                <div class="dash-grid">
                    <asp:Repeater ID="rptCompleted" runat="server">
                        <ItemTemplate>
                            <div class="dash-course-card">
                                <div class="dash-course-body">
                                    <div class="card-badges">
                                        <span class='<%# Eval("LevelCss") %>'><%#: Eval("LevelName") %></span>
                                        <span class="badge badge-gold">Completed</span>
                                    </div>
                                    <h3><%#: Eval("Title") %></h3>
                                    <div class="progress-meta">
                                        <span>Progress <strong>100%</strong></span>
                                    </div>
                                    <p class="next-label"><%#: Eval("SectionsText") %></p>
                                    <div class="progress-track"><div class="progress-fill" style="width: 100%;"></div></div>
                                    <p class="card-actions"><asp:HyperLink ID="lnkReview" runat="server" NavigateUrl='<%# Eval("ContinueUrl") %>' CssClass="btn btn-outline"><%#: Eval("ButtonText") %></asp:HyperLink></p>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </section>
    </asp:Panel>

</asp:Content>
