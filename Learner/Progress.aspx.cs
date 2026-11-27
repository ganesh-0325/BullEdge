using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using BullEdge.BLL;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Learner
{
    public partial class Progress : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | My Progress";

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                LoadProgress();
            }
        }

        // Handles ddl filter_ selected index changed.
        protected void ddlFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProgress();
        }

        // Gets d progress.
        private void LoadProgress()
        {
            // All progress values below are calculated server-side from
            // enrollment and section records. Nothing comes from the browser
            // except the display filter, which only affects listing.
            try
            {
                int? currentUserId = SessionHelper.CurrentUserId;
                if (!currentUserId.HasValue)
                {
                    AuthHelper.RequireLogin();
                    return;
                }
                int userId = currentUserId.Value;

                LearnerProgressSummary summary = ProgressBLL.GetLearnerProgressSummary(userId);
                if (summary.EnrolledCount == 0)
                {
                    pnlEmpty.Visible = true;
                    return;
                }

                pnlSummary.Visible = true;
                litEnrolled.Text = summary.EnrolledCount.ToString();
                litInProgress.Text = summary.InProgressCount.ToString();
                litCompleted.Text = summary.CompletedCount.ToString();
                litOverall.Text = summary.OverallPercent.ToString();

                if (summary.InProgressCount == 0 && summary.NotStartedCount == 0)
                {
                    pnlCaughtUp.Visible = true;
                }

                pnlFilter.Visible = true;

                string filter = ddlFilter.SelectedValue;
                List<CourseProgressRow> rows = LoadCourseRows(userId, filter);
                rptCourses.DataSource = rows;
                rptCourses.DataBind();
            }
            catch (System.Threading.ThreadAbortException)
            {
                throw;
            }
            catch (Exception)
            {
                pnlError.Visible = true;
                lblError.Text = "Something went wrong while loading your progress. Please try again.";
            }
        }

        // Gets d course rows.
        private static List<CourseProgressRow> LoadCourseRows(int userId, string filter)
        {
            Dictionary<int, string> levelNames = new Dictionary<int, string>();
            foreach (LearnerLevel level in LearnerLevelBLL.GetAllLevels())
            {
                levelNames[level.LearnerLevelId] = level.LevelName;
            }

            Dictionary<int, string> categoryNames = new Dictionary<int, string>();
            foreach (Category category in CategoryBLL.GetAllCategories())
            {
                categoryNames[category.CategoryId] = category.CategoryName;
            }

            List<CourseProgressRow> rows = new List<CourseProgressRow>();
            int visualIndex = 0;

            foreach (Enrollment enrollment in EnrollmentBLL.GetUserEnrollments(userId))
            {
                Course course = CourseDAL.GetCourseById(enrollment.CourseId);
                if (course == null)
                {
                    continue;
                }

                int percent = ProgressBLL.GetCourseProgressPercent(enrollment.EnrollmentId);
                bool done = ProgressBLL.IsCourseCompleted(userId, course.CourseId);
                string bucket = done ? "Completed" : (percent == 0 ? "NotStarted" : "InProgress");

                if (filter != "All" && bucket != filter)
                {
                    continue;
                }

                int total = ProgressBLL.GetTotalSectionCount(course.CourseId);
                int finished = ProgressBLL.GetCompletedSectionCount(userId, course.CourseId);

                Section current = ProgressBLL.GetCurrentSection(userId, course.CourseId);
                string currentName = done ? "Completed" : (current == null ? "—" : current.Title);

                string levelName = levelNames.ContainsKey(course.LearnerLevelId) ? levelNames[course.LearnerLevelId] : "General";

                CourseProgressRow row = new CourseProgressRow();
                row.Title = course.Title;
                row.Initials = GetInitials(course.Title);
                row.VisualCss = GetVisualCss(visualIndex);
                visualIndex++;
                row.LevelName = levelName;
                row.LevelCss = GetLevelCss(levelName);
                row.CategoryName = categoryNames.ContainsKey(course.CategoryId) ? categoryNames[course.CategoryId] : "General";
                row.Percent = percent;
                row.DoneCount = finished;
                row.TotalCount = total;
                row.CurrentName = currentName;
                row.ContinueUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;

                if (done)
                {
                    row.StatusText = "Completed";
                    row.StatusCss = "badge badge-green";
                    row.ButtonText = "Continue Learning";
                }
                else if (ProgressBLL.IsReadyForFinalAssessment(userId, course.CourseId))
                {
                    row.StatusText = "Ready for Final Assessment";
                    row.StatusCss = "badge badge-gold";
                    row.ButtonText = "Take Final Assessment";
                    row.ContinueUrl = "~/Learner/FinalAssessment.aspx?courseId=" + course.CourseId;
                }
                else if (percent == 0)
                {
                    row.StatusText = "Not Started";
                    row.StatusCss = "badge badge-gray";
                    row.ButtonText = "Continue Learning";
                }
                else
                {
                    row.StatusText = "In Progress";
                    row.StatusCss = "badge badge-blue";
                    row.ButtonText = "Continue Learning";
                }

                rows.Add(row);
            }

            return rows;
        }

        // Gets initials.
        private static string GetInitials(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return "B";
            }
            string[] words = title.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 1)
            {
                return words[0].Substring(0, 1).ToUpperInvariant();
            }
            return (words[0].Substring(0, 1) + words[1].Substring(0, 1)).ToUpperInvariant();
        }

        // Gets visual css.
        private static string GetVisualCss(int index)
        {
            string[] visuals = new string[] { "course-visual navy", "course-visual blue", "course-visual gold", "course-visual green" };
            return visuals[index % visuals.Length];
        }

        // Gets level css.
        private static string GetLevelCss(string levelName)
        {
            if (levelName == "Beginner")
            {
                return "badge badge-green";
            }
            if (levelName == "Advanced")
            {
                return "badge badge-gold";
            }
            if (levelName == "Intermediate")
            {
                return "badge badge-blue";
            }
            return "badge badge-gray";
        }

        private sealed class CourseProgressRow
        {
            public string Title { get; set; }
            public string Initials { get; set; }
            public string VisualCss { get; set; }
            public string LevelName { get; set; }
            public string LevelCss { get; set; }
            public string CategoryName { get; set; }
            public int Percent { get; set; }
            public int DoneCount { get; set; }
            public int TotalCount { get; set; }
            public string CurrentName { get; set; }
            public string StatusText { get; set; }
            public string StatusCss { get; set; }
            public string ButtonText { get; set; }
            public string ContinueUrl { get; set; }
        }
    }
}
