using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class Dashboard : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Admin Dashboard";
            AuthHelper.RequireAdmin();

            if (IsPostBack)
            {
                return;
            }

            try
            {
                DashboardStats stats = ReportBLL.GetDashboardStats();

                litTotalLearners.Text = stats.TotalLearners.ToString("N0");
                litActiveLearners.Text = stats.ActiveLearners.ToString("N0");
                litTotalCourses.Text = stats.TotalCourses.ToString("N0");
                litPublishedCourses.Text = stats.PublishedCourses.ToString("N0");
                litTotalEnrollments.Text = stats.TotalEnrollments.ToString("N0");
                litCompletedCount.Text = stats.CompletedEnrollments.ToString("N0");
                litCertificates.Text = stats.CertificatesIssued.ToString("N0");
                litInProgress.Text = stats.InProgressEnrollments.ToString("N0");

                RenderDistribution(stats);
                RenderTopCourses();
                RenderActivity();
            }
            catch (Exception)
            {
                lblError.CssClass = "form-error";
                lblError.Text = "Dashboard statistics are temporarily unavailable.";
            }
        }

        // Handles render distribution.
        private void RenderDistribution(DashboardStats stats)
        {
            int total = stats.TotalEnrollments;
            StringBuilder html = new StringBuilder();
            AppendBar(html, "Completed", stats.CompletedEnrollments, total, "green");
            AppendBar(html, "In Progress", stats.InProgressEnrollments, total, "blue");
            AppendBar(html, "Not Started", stats.NotStartedEnrollments, total, "gray");
            litDistribution.Text = html.ToString();
        }

        // Handles append bar.
        private void AppendBar(StringBuilder html, string label, int value, int total, string color)
        {
            int width = total == 0 ? 0 : (value * 100) / total;
            html.Append("<div class=\"stat-bar-row\"><span class=\"stat-bar-label\">");
            html.Append(HttpUtility.HtmlEncode(label));
            html.Append("</span><span class=\"stat-bar-track\"><span class=\"stat-bar-fill ");
            html.Append(color);
            html.Append("\" style=\"width:");
            html.Append(width);
            html.Append("%\"></span></span><span class=\"stat-bar-value\">");
            html.Append(value.ToString("N0"));
            html.Append("</span></div>");
        }

        // Handles render top courses.
        private void RenderTopCourses()
        {
            List<CourseReportRow> top = ReportBLL.GetTopCourses(5);
            if (top.Count == 0)
            {
                litTopCourses.Text = "<p class=\"text-secondary\">No data available.</p>";
                return;
            }

            StringBuilder html = new StringBuilder();
            html.Append("<ul class=\"stat-list\">");
            foreach (CourseReportRow row in top)
            {
                html.Append("<li><span>");
                html.Append(HttpUtility.HtmlEncode(row.Title));
                html.Append("</span><span class=\"badge badge-gray\">");
                html.Append(row.Enrolled.ToString("N0"));
                html.Append(row.Enrolled == 1 ? " enrollment" : " enrollments");
                html.Append("</span></li>");
            }
            html.Append("</ul>");
            litTopCourses.Text = html.ToString();
        }

        // Handles render activity.
        private void RenderActivity()
        {
            List<ActivityItem> items = ReportBLL.GetRecentActivity(5);
            if (items.Count == 0)
            {
                litActivity.Text = "<p class=\"text-secondary\">No recent activity.</p>";
                return;
            }

            StringBuilder html = new StringBuilder();
            html.Append("<ul class=\"stat-list\">");
            foreach (ActivityItem item in items)
            {
                html.Append("<li><span>");
                html.Append(HttpUtility.HtmlEncode(item.Text));
                html.Append("</span><span class=\"stat-sub\">");
                html.Append(item.Date.ToString("MMMM d, yyyy"));
                html.Append("</span></li>");
            }
            html.Append("</ul>");
            litActivity.Text = html.ToString();
        }
    }
}
