using System;
using System.Collections.Generic;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.
using DbCertificate = BullEdge.Models.Certificate;

namespace BullEdge.Learner
{
    public partial class Dashboard : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Learner Dashboard";
            litAvatar.Text = GetInitials(SessionHelper.FullName);

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                try
                {
                    LoadDashboard();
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

        // Gets d dashboard.
        private void LoadDashboard()
        {
            // Load dashboard information using the authenticated learner's
            // Session ID instead of accepting a UserId from the browser.
            int? currentUserId = SessionHelper.CurrentUserId;
            if (!currentUserId.HasValue)
            {
                AuthHelper.RequireLogin();
                return;
            }
            int userId = currentUserId.Value;

            // One enrollment query drives the whole page; lookups are cached
            // in dictionaries so courses and levels are not re-queried per row.
            List<Enrollment> enrollments = EnrollmentBLL.GetUserEnrollments(userId);
            Dictionary<int, string> levelNames = LoadLevelNames();

            if (enrollments.Count == 0)
            {
                pnlEmpty.Visible = true;
                return;
            }

            List<DashboardCourseItem> active = new List<DashboardCourseItem>();
            List<DashboardCourseItem> mine = new List<DashboardCourseItem>();
            int totalPercent = 0;
            int inProgress = 0;
            int completed = 0;

            foreach (Enrollment enrollment in enrollments)
            {
                Course course = CourseDAL.GetCourseById(enrollment.CourseId);
                if (course == null)
                {
                    continue;
                }

                // Calculate/display progress from server-side learning records.
                // The browser must never be trusted to provide the percentage.
                int percent = ProgressBLL.GetCourseProgressPercent(enrollment.EnrollmentId);
                bool isDone = ProgressBLL.IsCourseCompleted(userId, course.CourseId);

                if (isDone)
                {
                    completed++;
                }
                else
                {
                    inProgress++;
                }
                totalPercent = totalPercent + percent;

                DashboardCourseItem item = BuildItem(course, levelNames, percent, isDone, userId, enrollment);
                mine.Add(item);
                if (!isDone)
                {
                    active.Add(item);
                }
            }

            if (active.Count > 0)
            {
                pnlContinue.Visible = true;
                rptContinue.DataSource = active;
                rptContinue.DataBind();
            }

            pnlMyCourses.Visible = true;
            rptMyCourses.DataSource = mine;
            rptMyCourses.DataBind();

            pnlSummary.Visible = true;
            litInProgress.Text = inProgress.ToString();
            litCompleted.Text = completed.ToString();
            litOverall.Text = (totalPercent / enrollments.Count).ToString();

            // Explore: published courses the learner is NOT enrolled in, max 3.
            List<CourseExploreItem> explore = LoadExploreItems(userId, levelNames);
            if (explore.Count > 0)
            {
                pnlExplore.Visible = true;
                rptExplore.DataSource = explore;
                rptExplore.DataBind();
            }

            List<CertificateItem> certificates = LoadCertificateItems(userId);
            if (certificates.Count > 0)
            {
                pnlCertificates.Visible = true;
                rptCertificates.DataSource = certificates;
                rptCertificates.DataBind();
            }
        }

        // Gets d level names.
        private static Dictionary<int, string> LoadLevelNames()
        {
            Dictionary<int, string> names = new Dictionary<int, string>();
            foreach (LearnerLevel level in LearnerLevelBLL.GetAllLevels())
            {
                names[level.LearnerLevelId] = level.LevelName;
            }
            return names;
        }

        // Gets level name.
        private static string GetLevelName(Dictionary<int, string> levelNames, int learnerLevelId)
        {
            if (levelNames.ContainsKey(learnerLevelId))
            {
                return levelNames[learnerLevelId];
            }
            return "General";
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

        // Gets the card visual: the uploaded thumbnail when there is one,
        // otherwise the coloured gradient with the course initials.
        protected string GetCourseVisual(object thumbUrl, object title, object initials)
        {
            return MediaFileHelper.BuildCourseVisual(thumbUrl as string, title as string, initials as string);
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

        // Builds item.
        private static DashboardCourseItem BuildItem(Course course, Dictionary<int, string> levelNames, int percent, bool isDone, int userId, Enrollment enrollment)
        {
            string levelName = GetLevelName(levelNames, course.LearnerLevelId);

            DashboardCourseItem item = new DashboardCourseItem();
            item.CourseId = course.CourseId;
            item.Title = course.Title;
            item.Initials = GetInitials(course.Title);
            item.ThumbUrl = MediaFileHelper.ResolveClientUrl(course.Thumbnail);
            item.LevelName = levelName;
            item.LevelCss = GetLevelCss(levelName);
            item.Percent = percent;

            if (isDone)
            {
                item.StatusText = "Completed";
                item.StatusCss = "badge badge-green";
                item.NextText = "Course completed";

                // Certificates live in the dedicated Your Certificates section,
                // so a completed course links back for review instead of
                // duplicating the View Certificate action here.
                item.ButtonText = "Review Course";
                item.ContinueUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;
            }
            else if (ProgressBLL.IsReadyForFinalAssessment(userId, course.CourseId))
            {
                item.StatusText = "Ready for Final Assessment";
                item.StatusCss = "badge badge-gold";
                item.NextText = "Final Assessment";
                item.ButtonText = "Take Final Assessment";
                item.ContinueUrl = "~/Learner/FinalAssessment.aspx?courseId=" + course.CourseId;
            }
            else
            {
                item.StatusText = percent == 0 ? "Not Started" : "In Progress";
                item.StatusCss = percent == 0 ? "badge badge-gray" : "badge badge-blue";

                // Next learning point: first incomplete section in display order.
                Section next = ProgressBLL.GetNextSection(userId, course.CourseId);
                item.NextText = next == null ? course.Title : next.Title;
                item.ButtonText = "Continue Learning";
                item.ContinueUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;
            }

            return item;
        }

        // Gets d explore items.
        private static List<CourseExploreItem> LoadExploreItems(int userId, Dictionary<int, string> levelNames)
        {
            Dictionary<int, string> categoryNames = new Dictionary<int, string>();
            foreach (Category category in CategoryBLL.GetAllCategories())
            {
                categoryNames[category.CategoryId] = category.CategoryName;
            }

            List<CourseExploreItem> explore = new List<CourseExploreItem>();
            foreach (Course course in CourseBLL.GetPublishedCourses())
            {
                if (explore.Count >= 3)
                {
                    break;
                }

                // Discovery shows published courses the learner has NOT joined.
                if (EnrollmentBLL.IsEnrolled(userId, course.CourseId))
                {
                    continue;
                }

                string levelName = GetLevelName(levelNames, course.LearnerLevelId);
                string categoryName = categoryNames.ContainsKey(course.CategoryId) ? categoryNames[course.CategoryId] : "General";

                CourseExploreItem item = new CourseExploreItem();
                item.Title = course.Title;
                item.Initials = GetInitials(course.Title);
                item.ThumbUrl = MediaFileHelper.ResolveClientUrl(course.Thumbnail);
                item.LevelName = levelName;
                item.LevelCss = GetLevelCss(levelName);
                item.CategoryName = categoryName;
                item.ShortDescription = course.ShortDescription;
                item.DetailsUrl = "~/Guest/CourseDetails.aspx?id=" + course.CourseId;
                explore.Add(item);
            }
            return explore;
        }

        // Gets d certificate items.
        private static List<CertificateItem> LoadCertificateItems(int userId)
        {
            List<CertificateItem> items = new List<CertificateItem>();
            foreach (DbCertificate certificate in CertificateBLL.GetUserCertificates(userId))
            {
                Enrollment enrollment = EnrollmentDAL.GetEnrollmentById(certificate.EnrollmentId);
                if (enrollment == null)
                {
                    continue;
                }

                Course course = CourseDAL.GetCourseById(enrollment.CourseId);
                if (course == null)
                {
                    continue;
                }

                CertificateItem item = new CertificateItem();
                item.Title = course.Title;
                item.CertificateUrl = "~/Learner/Certificate.aspx?id=" + certificate.CertificateId;
                items.Add(item);
            }
            return items;
        }

        private sealed class DashboardCourseItem
        {
            public int CourseId { get; set; }
            public string Title { get; set; }
            public string Initials { get; set; }
            public string ThumbUrl { get; set; }
            public string LevelName { get; set; }
            public string LevelCss { get; set; }
            public int Percent { get; set; }
            public string StatusText { get; set; }
            public string StatusCss { get; set; }
            public string NextText { get; set; }
            public string ButtonText { get; set; }
            public string ContinueUrl { get; set; }
        }

        private sealed class CourseExploreItem
        {
            public string Title { get; set; }
            public string Initials { get; set; }
            public string ThumbUrl { get; set; }
            public string LevelName { get; set; }
            public string LevelCss { get; set; }
            public string CategoryName { get; set; }
            public string ShortDescription { get; set; }
            public string DetailsUrl { get; set; }
        }

        private sealed class CertificateItem
        {
            public string Title { get; set; }
            public string CertificateUrl { get; set; }
        }
    }
}
