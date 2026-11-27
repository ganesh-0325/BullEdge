using System;
using System.Collections.Generic;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Learner
{
    public partial class MyCourses : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | My Courses";

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                try
                {
                    LoadCourses();
                }
                catch (System.Threading.ThreadAbortException)
                {
                    throw;
                }
                catch
                {
                    Response.Redirect("~/Error/Error.aspx", true);
                }
            }
        }

        // Gets d courses.
        private void LoadCourses()
        {
            // Only display courses belonging to the authenticated learner.
            // Never display another learner's enrollments.
            int? currentUserId = SessionHelper.CurrentUserId;
            if (!currentUserId.HasValue)
            {
                AuthHelper.RequireLogin();
                return;
            }
            int userId = currentUserId.Value;

            List<Enrollment> enrollments = EnrollmentBLL.GetUserEnrollments(userId);
            if (enrollments.Count == 0)
            {
                pnlEmpty.Visible = true;
                return;
            }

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

            List<MyCourseRow> inProgress = new List<MyCourseRow>();
            List<MyCourseRow> notStarted = new List<MyCourseRow>();
            List<MyCourseRow> completed = new List<MyCourseRow>();
            int visualIndex = 0;

            foreach (Enrollment enrollment in enrollments)
            {
                Course course = CourseDAL.GetCourseById(enrollment.CourseId);
                if (course == null)
                {
                    continue;
                }

                // Progress always comes from the database, never the browser.
                int percent = ProgressBLL.GetCourseProgressPercent(enrollment.EnrollmentId);
                bool done = ProgressBLL.IsCourseCompleted(userId, course.CourseId);

                MyCourseRow row = new MyCourseRow();
                row.Title = course.Title;
                row.Initials = GetInitials(course.Title);
                row.VisualCss = GetVisualCss(visualIndex);
                visualIndex++;
                row.LevelName = levelNames.ContainsKey(course.LearnerLevelId) ? levelNames[course.LearnerLevelId] : "General";
                row.LevelCss = GetLevelCss(row.LevelName);
                row.CategoryName = categoryNames.ContainsKey(course.CategoryId) ? categoryNames[course.CategoryId] : "General";
                row.Percent = percent;
                row.SectionsText = ProgressBLL.GetCompletedSectionCount(userId, course.CourseId) + " / " + ProgressBLL.GetTotalSectionCount(course.CourseId) + " Sections";
                Section nextSection = ProgressBLL.GetNextSection(userId, course.CourseId);
                row.CurrentSection = done ? "Completed" : (nextSection == null ? "—" : nextSection.Title);
                row.ContinueUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;

                if (done)
                {
                    row.StatusText = "Completed";
                    row.StatusCss = "badge badge-green";

                    // A completed course links straight to its certificate
                    // when one was issued; otherwise it opens for review.
                    BullEdge.Models.Certificate issued = CertificateBLL.GetCertificateByUserAndCourse(userId, course.CourseId);
                    if (issued != null)
                    {
                        row.ButtonText = "View Certificate";
                        row.ContinueUrl = "~/Learner/Certificate.aspx?id=" + issued.CertificateId;
                    }
                    else
                    {
                        row.ButtonText = "Continue Learning";
                    }
                    completed.Add(row);
                }
                else if (percent == 0)
                {
                    row.ButtonText = "Continue Learning";
                    notStarted.Add(row);
                }
                else if (ProgressBLL.IsReadyForFinalAssessment(userId, course.CourseId))
                {
                    row.StatusText = "Ready for Final Assessment";
                    row.StatusCss = "badge badge-gold";
                    row.ButtonText = "Take Final Assessment";
                    row.ContinueUrl = "~/Learner/FinalAssessment.aspx?courseId=" + course.CourseId;
                    inProgress.Add(row);
                }
                else
                {
                    row.StatusText = "In Progress";
                    row.StatusCss = "badge badge-blue";
                    row.ButtonText = "Continue Learning";
                    inProgress.Add(row);
                }
            }

            if (inProgress.Count > 0)
            {
                pnlInProgress.Visible = true;
                rptInProgress.DataSource = inProgress;
                rptInProgress.DataBind();
            }

            if (notStarted.Count > 0)
            {
                pnlNotStarted.Visible = true;
                rptNotStarted.DataSource = notStarted;
                rptNotStarted.DataBind();
            }

            if (completed.Count > 0)
            {
                pnlCompleted.Visible = true;
                rptCompleted.DataSource = completed;
                rptCompleted.DataBind();
            }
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

        private sealed class MyCourseRow
        {
            public string Title { get; set; }
            public string Initials { get; set; }
            public string VisualCss { get; set; }
            public string LevelName { get; set; }
            public string LevelCss { get; set; }
            public string CategoryName { get; set; }
            public int Percent { get; set; }
            public string StatusText { get; set; }
            public string StatusCss { get; set; }
            public string ButtonText { get; set; }
            public string SectionsText { get; set; }
            public string CurrentSection { get; set; }
            public string ContinueUrl { get; set; }
        }
    }
}
