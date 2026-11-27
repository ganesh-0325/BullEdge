<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="BullEdge.Admin.Reports" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" EnableEventValidation="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Reports</h2>
    <p class="section-subtitle">Platform reporting calculated server-side from live records. Read-only.</p>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <h3>Report Filters</h3>
        <div class="form-row">
            <div class="form-group">
                <label for="txtFrom" class="form-label">From date</label>
                <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="form-group">
                <label for="txtTo" class="form-label">To date</label>
                <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
        </div>
        <div class="form-row">
            <div class="form-group">
                <label for="ddlCourse" class="form-label">Course</label>
                <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="ddlLevel" class="form-label">Learner level</label>
                <asp:DropDownList ID="ddlLevel" runat="server" CssClass="form-control" />
            </div>
        </div>
        <div class="form-group">
            <label for="ddlCategory" class="form-label">Category</label>
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" />
        </div>
        <p class="filter-note">Dates filter enrollment dates; assessment attempts and certificate issue dates use the same range.</p>
        <div class="admin-actions">
            <asp:Button ID="btnApply" runat="server" Text="Apply Filters" CssClass="btn btn-primary" OnClick="btnApply_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear Filters" CssClass="btn btn-outline" OnClick="btnClear_Click" />
        </div>
    </div>
    <div class="admin-panel">
        <div class="report-head">
            <h3>Enrollment &amp; Completion Report</h3>
            <asp:Button ID="btnExportCourse" runat="server" Text="Export CSV" CssClass="btn btn-sm btn-outline" OnClick="btnExportCourse_Click" />
        </div>
        <div class="table-container">
            <asp:GridView ID="gvCourse" runat="server" AutoGenerateColumns="false" CssClass="table table-striped">
                <Columns>
                    <asp:BoundField DataField="Title" HeaderText="Course" />
                    <asp:BoundField DataField="LevelName" HeaderText="Level" />
                    <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                    <asp:BoundField DataField="Enrolled" HeaderText="Enrolled" />
                    <asp:BoundField DataField="Completed" HeaderText="Completed" />
                    <asp:BoundField DataField="InProgress" HeaderText="In Progress" />
                    <asp:BoundField DataField="NotStarted" HeaderText="Not Started" />
                    <asp:TemplateField HeaderText="Rate">
                        <ItemTemplate><%# Eval("CompletionRate") %>%</ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>No data available for the selected filters.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    <div class="admin-panel">
        <div class="report-head">
            <h3>Learner Progress Report</h3>
            <asp:Button ID="btnExportLearner" runat="server" Text="Export CSV" CssClass="btn btn-sm btn-outline" OnClick="btnExportLearner_Click" />
        </div>
        <div class="table-container">
            <asp:GridView ID="gvLearner" runat="server" AutoGenerateColumns="false" CssClass="table table-striped">
                <Columns>
                    <asp:BoundField DataField="LearnerName" HeaderText="Learner" />
                    <asp:BoundField DataField="CourseTitle" HeaderText="Course" />
                    <asp:TemplateField HeaderText="Progress">
                        <ItemTemplate><%# Eval("ProgressPercent") %>%</ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# GetStatusBadge(Eval("Status")) %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="EnrolledAt" HeaderText="Enrolled" DataFormatString="{0:MMMM d, yyyy}" />
                    <asp:TemplateField HeaderText="Completed">
                        <ItemTemplate><%# FormatCompletion(Eval("CompletedAt")) %></ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>No data available for the selected filters.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    <div class="admin-panel">
        <div class="report-head">
            <h3>Assessment Summary — Section Quizzes</h3>
            <asp:Button ID="btnExportAssessment" runat="server" Text="Export CSV" CssClass="btn btn-sm btn-outline" OnClick="btnExportAssessment_Click" />
        </div>
        <div class="table-container">
            <asp:GridView ID="gvSectionQuiz" runat="server" AutoGenerateColumns="false" CssClass="table table-striped">
                <Columns>
                    <asp:BoundField DataField="Title" HeaderText="Assessment" />
                    <asp:BoundField DataField="CourseTitle" HeaderText="Course" />
                    <asp:BoundField DataField="Attempts" HeaderText="Attempts" />
                    <asp:BoundField DataField="Passed" HeaderText="Passed" />
                    <asp:BoundField DataField="Failed" HeaderText="Failed" />
                    <asp:TemplateField HeaderText="Rate">
                        <ItemTemplate><%# Eval("PassRate") %>%</ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>No data available for the selected filters.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    <div class="admin-panel">
        <h3>Assessment Summary — Final Assessments</h3>
        <div class="table-container">
            <asp:GridView ID="gvFinalQuiz" runat="server" AutoGenerateColumns="false" CssClass="table table-striped">
                <Columns>
                    <asp:BoundField DataField="Title" HeaderText="Assessment" />
                    <asp:BoundField DataField="CourseTitle" HeaderText="Course" />
                    <asp:BoundField DataField="Attempts" HeaderText="Attempts" />
                    <asp:BoundField DataField="Passed" HeaderText="Passed" />
                    <asp:BoundField DataField="Failed" HeaderText="Failed" />
                    <asp:TemplateField HeaderText="Rate">
                        <ItemTemplate><%# Eval("PassRate") %>%</ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>No data available for the selected filters.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    <div class="admin-panel">
        <div class="report-head">
            <h3>Certificate Summary</h3>
            <asp:Button ID="btnExportCertificate" runat="server" Text="Export CSV" CssClass="btn btn-sm btn-outline" OnClick="btnExportCertificate_Click" />
        </div>
        <div class="table-container">
            <asp:GridView ID="gvCertificate" runat="server" AutoGenerateColumns="false" CssClass="table table-striped">
                <Columns>
                    <asp:BoundField DataField="Title" HeaderText="Course" />
                    <asp:BoundField DataField="Issued" HeaderText="Certificates Issued" />
                </Columns>
                <EmptyDataTemplate>No data available for the selected filters.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
