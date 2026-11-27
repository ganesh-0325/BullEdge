using System;
using System.Collections.Generic;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class Reports : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Reports";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                BindFilters();
                BindReports();
            }
        }

        // Gets status badge.
        protected string GetStatusBadge(object status)
        {
            string value = status == null ? string.Empty : status.ToString();
            if (value == "Completed")
            {
                return "<span class='badge badge-green'>Completed</span>";
            }
            if (value == "In Progress")
            {
                return "<span class='badge badge-blue'>In Progress</span>";
            }
            return "<span class='badge badge-gray'>Not Started</span>";
        }

        // Handles format completion.
        protected string FormatCompletion(object completedAt)
        {
            if (completedAt == null || completedAt == DBNull.Value)
            {
                return "-";
            }

            DateTime done = (DateTime)completedAt;
            return done.ToString("MMMM d, yyyy");
        }

        // Runs when the Apply button is clicked.
        protected void btnApply_Click(object sender, EventArgs e)
        {
            BindReports();
        }

        // Runs when the Clear button is clicked.
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtFrom.Text = string.Empty;
            txtTo.Text = string.Empty;
            ddlCourse.ClearSelection();
            ddlLevel.ClearSelection();
            ddlCategory.ClearSelection();
            BindReports();
        }

        // Runs when the Export Course button is clicked.
        protected void btnExportCourse_Click(object sender, EventArgs e)
        {
            DateTime? from;
            DateTime? to;
            int courseId;
            int levelId;
            int categoryId;
            if (!TryExportFilters(out from, out to, out courseId, out levelId, out categoryId))
            {
                return;
            }

            List<CourseReportRow> rows = ReportBLL.GetCourseReport(from, to, courseId, levelId, categoryId);
            System.Text.StringBuilder csv = new System.Text.StringBuilder();
            csv.AppendLine("Course,Level,Category,Enrolled,Completed,In Progress,Not Started,Completion Rate %");
            foreach (CourseReportRow row in rows)
            {
                csv.Append(Escape(row.Title)).Append(',');
                csv.Append(Escape(row.LevelName)).Append(',');
                csv.Append(Escape(row.CategoryName)).Append(',');
                csv.Append(row.Enrolled).Append(',');
                csv.Append(row.Completed).Append(',');
                csv.Append(row.InProgress).Append(',');
                csv.Append(row.NotStarted).Append(',');
                csv.AppendLine(row.CompletionRate.ToString());
            }
            SendCsv("EnrollmentReport", csv.ToString());
        }

        // Runs when the Export Learner button is clicked.
        protected void btnExportLearner_Click(object sender, EventArgs e)
        {
            DateTime? from;
            DateTime? to;
            int courseId;
            int levelId;
            int categoryId;
            if (!TryExportFilters(out from, out to, out courseId, out levelId, out categoryId))
            {
                return;
            }

            List<EnrollmentAdminRow> rows = ReportBLL.GetLearnerProgressReport(from, to, courseId, levelId, categoryId);
            System.Text.StringBuilder csv = new System.Text.StringBuilder();
            csv.AppendLine("Learner,Course,Progress %,Status,Enrolled,Completed");
            foreach (EnrollmentAdminRow row in rows)
            {
                csv.Append(Escape(row.LearnerName)).Append(',');
                csv.Append(Escape(row.CourseTitle)).Append(',');
                csv.Append(row.ProgressPercent).Append(',');
                csv.Append(Escape(row.Status)).Append(',');
                csv.Append(row.EnrolledAt.ToString("yyyy-MM-dd")).Append(',');
                csv.AppendLine(row.CompletedAt.HasValue ? row.CompletedAt.Value.ToString("yyyy-MM-dd") : string.Empty);
            }
            SendCsv("LearnerProgressReport", csv.ToString());
        }

        // Runs when the Export Assessment button is clicked.
        protected void btnExportAssessment_Click(object sender, EventArgs e)
        {
            DateTime? from;
            DateTime? to;
            int courseId;
            int levelId;
            int categoryId;
            if (!TryExportFilters(out from, out to, out courseId, out levelId, out categoryId))
            {
                return;
            }

            List<AssessmentReportRow> rows = ReportBLL.GetAssessmentReport(from, to, courseId, levelId, categoryId);
            System.Text.StringBuilder csv = new System.Text.StringBuilder();
            csv.AppendLine("Type,Assessment,Course,Attempts,Passed,Failed,Pass Rate %");
            foreach (AssessmentReportRow row in rows)
            {
                csv.Append(row.IsFinal ? "Final" : "Section").Append(',');
                csv.Append(Escape(row.Title)).Append(',');
                csv.Append(Escape(row.CourseTitle)).Append(',');
                csv.Append(row.Attempts).Append(',');
                csv.Append(row.Passed).Append(',');
                csv.Append(row.Failed).Append(',');
                csv.AppendLine(row.PassRate.ToString());
            }
            SendCsv("AssessmentReport", csv.ToString());
        }

        // Runs when the Export Certificate button is clicked.
        protected void btnExportCertificate_Click(object sender, EventArgs e)
        {
            DateTime? from;
            DateTime? to;
            int courseId;
            int levelId;
            int categoryId;
            if (!TryExportFilters(out from, out to, out courseId, out levelId, out categoryId))
            {
                return;
            }

            List<CertificateReportRow> rows = ReportBLL.GetCertificateReport(from, to, courseId, levelId, categoryId);
            System.Text.StringBuilder csv = new System.Text.StringBuilder();
            csv.AppendLine("Course,Certificates Issued");
            foreach (CertificateReportRow row in rows)
            {
                csv.Append(Escape(row.Title)).Append(',');
                csv.AppendLine(row.Issued.ToString());
            }
            SendCsv("CertificateReport", csv.ToString());
        }

        // Shared filter parsing for exports: same validation as the grids.
        // Handles try export filters.
        private bool TryExportFilters(out DateTime? from, out DateTime? to, out int courseId, out int levelId, out int categoryId)
        {
            courseId = 0;
            levelId = 0;
            categoryId = 0;
            try
            {
                if (!TryParseRange(out from, out to))
                {
                    return false;
                }

                courseId = ParseId(Request.Form[ddlCourse.UniqueID]);
                levelId = ParseId(Request.Form[ddlLevel.UniqueID]);
                categoryId = ParseId(Request.Form[ddlCategory.UniqueID]);
                return true;
            }
            catch (ArgumentException ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
                from = null;
                to = null;
                return false;
            }
            catch (Exception)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = "Export is temporarily unavailable.";
                from = null;
                to = null;
                return false;
            }
        }

        // RFC 4180 field escaping plus spreadsheet-formula guard: a value
        // starting with = + - @ tab or CR is prefixed so Excel/Sheets
        // treat it as text. Only report data is exported: never passwords,
        // hashes, tokens or auth data.
        // Handles escape.
        private string Escape(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            if (value.Length > 0 && "=+-@\t\r".IndexOf(value[0]) >= 0)
            {
                value = "'" + value;
            }
            if (value.IndexOfAny(new char[] { ',', '"', '\r', '\n' }) < 0)
            {
                return value;
            }
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // Handles send csv.
        private void SendCsv(string baseName, string csv)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "text/csv";
            Response.Charset = string.Empty;
            Response.AddHeader("Content-Disposition", "attachment;filename=" + baseName + "_" + DateTime.UtcNow.ToString("yyyyMMdd") + ".csv");
            Response.Write(csv);
            Response.Flush();
            // Stop the page from rendering its HTML after the file bytes.
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        // Handles bind filters.
        private void BindFilters()
        {
            ddlCourse.DataSource = CourseBLL.GetAllCourses();
            ddlCourse.DataTextField = "Title";
            ddlCourse.DataValueField = "CourseId";
            ddlCourse.DataBind();
            ddlCourse.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All courses", "0"));

            ddlLevel.DataSource = LearnerLevelBLL.GetAllLevels();
            ddlLevel.DataTextField = "LevelName";
            ddlLevel.DataValueField = "LearnerLevelId";
            ddlLevel.DataBind();
            ddlLevel.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All levels", "0"));

            ddlCategory.DataSource = CategoryBLL.GetAllCategories();
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataValueField = "CategoryId";
            ddlCategory.DataBind();
            ddlCategory.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All categories", "0"));
        }

        // Handles bind reports.
        private void BindReports()
        {
            DateTime? from;
            DateTime? to;
            if (!TryParseRange(out from, out to))
            {
                return;
            }

            // Filter dropdowns post raw IDs (event validation is off for
            // this page), so every ID is re-validated in ReportBLL and an
            // invalid value becomes a friendly message, never a SQL error.
            // Values are read from the posted form directly so a tampered
            // option cannot silently reset the filter.
            int courseId = ParseId(Request.Form[ddlCourse.UniqueID]);
            int levelId = ParseId(Request.Form[ddlLevel.UniqueID]);
            int categoryId = ParseId(Request.Form[ddlCategory.UniqueID]);

            try
            {
                gvCourse.DataSource = ReportBLL.GetCourseReport(from, to, courseId, levelId, categoryId);
                gvCourse.DataBind();

                gvLearner.DataSource = ReportBLL.GetLearnerProgressReport(from, to, courseId, levelId, categoryId);
                gvLearner.DataBind();

                List<AssessmentReportRow> all = ReportBLL.GetAssessmentReport(from, to, courseId, levelId, categoryId);
                List<AssessmentReportRow> section = new List<AssessmentReportRow>();
                List<AssessmentReportRow> final = new List<AssessmentReportRow>();
                foreach (AssessmentReportRow row in all)
                {
                    if (row.IsFinal)
                    {
                        final.Add(row);
                    }
                    else
                    {
                        section.Add(row);
                    }
                }
                gvSectionQuiz.DataSource = section;
                gvSectionQuiz.DataBind();
                gvFinalQuiz.DataSource = final;
                gvFinalQuiz.DataBind();

                gvCertificate.DataSource = ReportBLL.GetCertificateReport(from, to, courseId, levelId, categoryId);
                gvCertificate.DataBind();
            }
            catch (ArgumentException ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
            catch (Exception)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = "Reports are temporarily unavailable.";
            }
        }

        // Handles try parse range.
        private bool TryParseRange(out DateTime? from, out DateTime? to)
        {
            from = null;
            to = null;

            if (!string.IsNullOrWhiteSpace(txtFrom.Text))
            {
                DateTime parsed;
                if (!DateTime.TryParse(txtFrom.Text, out parsed))
                {
                    lblMessage.CssClass = "form-error";
                    lblMessage.Text = "Please select a valid date range.";
                    return false;
                }
                from = parsed.Date;
            }

            if (!string.IsNullOrWhiteSpace(txtTo.Text))
            {
                DateTime parsed;
                if (!DateTime.TryParse(txtTo.Text, out parsed))
                {
                    lblMessage.CssClass = "form-error";
                    lblMessage.Text = "Please select a valid date range.";
                    return false;
                }
                to = parsed.Date;
            }

            return true;
        }

        // Handles parse id.
        private int ParseId(string value)
        {
            int id;
            if (int.TryParse(value, out id) && id > 0)
            {
                return id;
            }
            return 0;
        }
    }
}
