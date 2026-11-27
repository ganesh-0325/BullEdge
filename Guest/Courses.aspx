<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Courses.aspx.cs" Inherits="BullEdge.Guest.Courses" MasterPageFile="~/Masterpages/Site.Master" ValidateRequest="false" %>
<%-- BullEdge: Course list with search and level/category filters. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="page-header">
        <div class="container">
            <h1>Explore Our Courses</h1>
            <p>Build your trading knowledge through structured courses covering market fundamentals, technical analysis, risk management, and essential trading concepts.</p>
        </div>
    </section>

    <section class="filter-section">
        <div class="container">
            <div class="filter-bar">
                <div class="filter-group grow">
                    <asp:Label ID="lblSearch" runat="server" AssociatedControlID="txtSearch" CssClass="filter-label">Search</asp:Label>
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="100" placeholder="Search courses..." />
                </div>
                <div class="filter-group">
                    <asp:Label ID="lblLevel" runat="server" AssociatedControlID="ddlLevel" CssClass="filter-label">Level</asp:Label>
                    <asp:DropDownList ID="ddlLevel" runat="server" CssClass="form-control filter-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
                </div>
                <div class="filter-group">
                    <asp:Label ID="lblCategory" runat="server" AssociatedControlID="ddlCategory" CssClass="filter-label">Category</asp:Label>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control filter-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
                </div>
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            </div>
            <div class="category-pills">
                <asp:Repeater ID="rptCategoryPills" runat="server">
                    <ItemTemplate>
                        <span class="badge badge-gray"><%#: Eval("CategoryName") %></span>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

    <section class="section courses-list-section">
        <div class="container">
            <asp:Panel ID="pnlDynamic" runat="server" Visible="false">
                <div class="courses-grid">
                    <asp:Repeater ID="rptCourses" runat="server">
                        <ItemTemplate>
                            <div class="course-card">
                                <div class='<%# Eval("VisualCss") %> course-card-image'><%# GetCourseVisual(Eval("ThumbUrl"), Eval("Title"), Eval("Initials")) %></div>
                                <div class="course-card-body">
                                    <div class="course-card-badges">
                                        <span class='<%# Eval("LevelCss") %>'><%#: Eval("LevelName") %></span>
                                        <span class="badge badge-gray"><%#: Eval("CategoryName") %></span>
                                    </div>
                                    <h3 class="course-card-title"><%#: Eval("Title") %></h3>
                                    <p class="course-card-description"><%#: Eval("ShortDescription") %></p>
                                    <div class="course-card-info">
                                        <span><strong><%# Eval("LessonCount") %></strong> <%# Eval("LessonText") %></span>
                                        <span><strong><%# Eval("DurationHours") %></strong> <%# Eval("HourText") %></span>
                                    </div>
                                    <div class="course-card-footer">
                                        <asp:HyperLink ID="lnkView" runat="server" NavigateUrl='<%# Eval("DetailsUrl") %>' CssClass="btn btn-primary">View Course</asp:HyperLink>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </asp:Panel>
            <asp:Literal ID="litNoResults" runat="server" />
        </div>
    </section>

</asp:Content>
