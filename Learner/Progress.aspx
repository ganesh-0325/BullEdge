<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Progress.aspx.cs" Inherits="BullEdge.Learner.Progress" MasterPageFile="~/Masterpages/Learner.Master" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="page-header">
        <div class="container">
            <span class="section-badge light">PROGRESS</span>
            <h1>My Learning Progress</h1>
            <p>Track your learning journey and continue where you left off.</p>
        </div>
    </section>

    <asp:Panel ID="pnlError" runat="server" Visible="false">
        <section class="section">
            <div class="container" style="max-width:640px;">
                <div class="alert alert-error">
                    <asp:Label ID="lblError" runat="server" />
                </div>
            </div>
        </section>
    </asp:Panel>
    <asp:Panel ID="pnlSuccess" runat="server" Visible="false">
        <section class="section">
            <div class="container" style="max-width:640px;">
                <div class="alert alert-success">
                    <asp:Label ID="lblSuccess" runat="server" />
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlSummary" runat="server" Visible="false">
        <section class="section dash-section">
            <div class="container">
                <div class="summary-grid">
                    <div class="summary-box">
                        <span class="summary-number"><asp:Literal ID="litEnrolled" runat="server" /></span>
                        <span class="summary-label">Courses Enrolled</span>
                    </div>
                    <div class="summary-box">
                        <span class="summary-number"><asp:Literal ID="litInProgress" runat="server" /></span>
                        <span class="summary-label">Courses In Progress</span>
                    </div>
                    <div class="summary-box">
                        <span class="summary-number"><asp:Literal ID="litCompleted" runat="server" /></span>
                        <span class="summary-label">Courses Completed</span>
                    </div>
                    <div class="summary-box">
                        <span class="summary-number"><asp:Literal ID="litOverall" runat="server" />%</span>
                        <span class="summary-label">Overall Learning Progress</span>
                    </div>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <section class="section" style="padding-top:0;">
            <div class="container" style="max-width:640px;">
                <div class="empty-card">
                    <h3>No courses yet</h3>
                    <p>Start learning by exploring our courses.</p>
                    <p><a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>" class="btn btn-primary btn-lg">Explore Courses</a></p>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlCaughtUp" runat="server" Visible="false">
        <section class="section" style="padding-top:0;">
            <div class="container" style="max-width:640px;">
                <div class="empty-card">
                    <h3>You&#39;re all caught up!</h3>
                    <p>Great work. You&#39;ve completed all your enrolled courses.</p>
                </div>
            </div>
        </section>
    </asp:Panel>

    <asp:Panel ID="pnlFilter" runat="server" Visible="false">
        <section class="section" style="padding-top:0;">
            <div class="container">
                <div class="filter-row">
                    <asp:Label ID="lblFilter" runat="server" AssociatedControlID="ddlFilter" CssClass="filter-label">Show:</asp:Label>
                    <asp:DropDownList ID="ddlFilter" runat="server" CssClass="form-control filter-select" AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged">
                        <asp:ListItem Text="All" Value="All" />
                        <asp:ListItem Text="In Progress" Value="InProgress" />
                        <asp:ListItem Text="Completed" Value="Completed" />
                        <asp:ListItem Text="Not Started" Value="NotStarted" />
                    </asp:DropDownList>
                </div>
                <div class="dash-grid" style="margin-top:24px;">
                    <asp:Repeater ID="rptCourses" runat="server">
                        <ItemTemplate>
                            <div class="dash-course-card">
                                <div class="dash-course-body">
                                    <span class='<%# Eval("LevelCss") %>'><%#: Eval("LevelName") %></span>
                                    <span class="badge badge-gray"><%#: Eval("CategoryName") %></span>
                                    <h3><%#: Eval("Title") %></h3>
                                    <div class="progress-track" role="progressbar" aria-valuemin="0" aria-valuemax="100" aria-valuenow='<%# Eval("Percent") %>' aria-label='<%#: Eval("Title") %> progress'>
                                        <div class="progress-fill" style='width: <%# Eval("Percent") %>%;'></div>
                                    </div>
                                    <div class="progress-meta" style="margin-top:8px;">
                                        <span><strong><%# Eval("Percent") %>%</strong> · <%# Eval("DoneCount") %> of <%# Eval("TotalCount") %> sections completed</span>
                                        <span class='<%# Eval("StatusCss") %>'><%#: Eval("StatusText") %></span>
                                    </div>
                                    <p class="next-label">Current: <strong><%#: Eval("CurrentName") %></strong></p>
                                    <p><asp:HyperLink ID="lnkContinue" runat="server" NavigateUrl='<%# Eval("ContinueUrl") %>' CssClass="btn btn-primary"><%#: Eval("ButtonText") %></asp:HyperLink></p>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </section>
    </asp:Panel>

</asp:Content>
