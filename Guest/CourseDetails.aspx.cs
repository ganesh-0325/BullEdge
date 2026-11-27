using System;
using System.Web;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Guest
{
    public partial class CourseDetails : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Course Details";

            if (!IsPostBack)
            {
                LoadCourse();
            }
        }

        // Gets d course.
        private void LoadCourse()
        {
            // The course id may come from the URL, but it is always
            // validated against the database (published only).
            int courseId;
            bool hasId = int.TryParse(Request.QueryString["id"], out courseId);
            Course course = null;
            string unavailableReason = null;
            try
            {
                course = hasId ? CourseBLL.GetCourseById(courseId) : null;
            }
            catch
            {
                // Database unavailable: say so plainly instead of failing.
                course = null;
                unavailableReason = "Courses are temporarily unavailable. Please try again shortly.";
            }

            if (course == null)
            {
                if (unavailableReason == null)
                {
                    unavailableReason = hasId
                        ? "The course you asked for is not available. It may have been unpublished or removed."
                        : "No course was selected. Choose a course from the catalogue to see its details.";
                }

                ShowSample(unavailableReason);
                return;
            }

            pnlSample.Visible = false;
            pnlCourse.Visible = true;
            ViewState["CourseId"] = course.CourseId;

            Page.Title = "BullEdge | " + course.Title;
            BindCourse(course);
            ShowState(course);
        }

        // Handles the empty state shown when no course can be displayed.
        private void ShowSample(string reason)
        {
            pnlCourse.Visible = false;
            pnlSample.Visible = true;
            lblSampleReason.Text = reason;
        }

        // Handles bind course.
        private void BindCourse(Course course)
        {
            string levelName = "General";
            LearnerLevel level = LearnerLevelBLL.GetLevelById(course.LearnerLevelId);
            if (level != null)
            {
                levelName = level.LevelName;
            }

            string categoryName = "General";
            Category category = CategoryBLL.GetCategoryById(course.CategoryId);
            if (category != null)
            {
                categoryName = category.CategoryName;
            }

            int lessonCount = SectionBLL.CountSections(course.CourseId);

            lblLevelBadge.Text = levelName;
            lblLevelBadge.CssClass = GetLevelCss(levelName);
            litCategory.Text = categoryName;
            litTitle.Text = course.Title;
            litExcerpt.Text = FirstNonEmpty(course.ShortDescription, course.Description);
            litDescription.Text = FirstNonEmpty(course.Description, course.ShortDescription);
            litCourseVisual.Text = MediaFileHelper.BuildCourseVisual(course.Thumbnail, course.Title, GetInitials(course.Title));

            litMeta.Text = "<span>" + lessonCount + " " + (lessonCount == 1 ? "Lesson" : "Lessons") + "</span>"
                + "<span>" + course.DurationHours + " " + (course.DurationHours == 1 ? "Hour" : "Hours") + "</span>"
                + "<span>" + HttpUtility.HtmlEncode(levelName) + " Level</span>"
                + "<span>Free Enrollment</span>";

            litSumLevel.Text = levelName;
            litSumLessons.Text = lessonCount.ToString();
            litSumDuration.Text = course.DurationHours + " " + (course.DurationHours == 1 ? "Hour" : "Hours");
            litSumCategory.Text = categoryName;

            rptSections.DataSource = SectionBLL.GetSectionsByCourse(course.CourseId);
            rptSections.DataBind();
        }

        // Handles show state.
        private void ShowState(Course course)
        {
            pnlGuestAction.Visible = false;
            pnlEnrollAction.Visible = false;
            pnlEnrolledAction.Visible = false;
            pnlCompletedAction.Visible = false;
            pnlAdminAction.Visible = false;
            btnEnroll2.Visible = false;
            hypBuyPrimary.Visible = false;

            // Sticky buy-card facts come straight from the database.
            int sectionCount = SectionBLL.CountSections(course.CourseId);
            litIncludeLessons.Text = sectionCount.ToString();
            litIncludeLessonsText.Text = sectionCount == 1 ? "lesson" : "lessons";
            litIncludeHours.Text = course.DurationHours.ToString();
            litIncludeHoursText.Text = course.DurationHours == 1 ? "hour" : "hours";

            if (!AuthHelper.IsLoggedIn())
            {
                pnlGuestAction.Visible = true;
                hypBuyPrimary.Visible = true;
                hypBuyPrimary.Text = "Start Learning Free";
                hypBuyPrimary.NavigateUrl = "~/Account/Register.aspx";
                return;
            }

            if (AuthHelper.IsAdmin())
            {
                // Admins may view the course but never enroll as learners.
                pnlAdminAction.Visible = true;
                return;
            }

            // Use the authenticated learner's Session ID rather than trusting
            // a UserId supplied by the browser.
            int userId = SessionHelper.CurrentUserId.Value;
            Enrollment enrollment = EnrollmentBLL.GetEnrollment(userId, course.CourseId);

            if (enrollment == null)
            {
                pnlEnrollAction.Visible = true;
                btnEnroll2.Visible = true;
                return;
            }

            int percent = ProgressBLL.GetCourseProgressPercent(enrollment.EnrollmentId);
            bool done = enrollment.IsCompleted || percent >= 100;

            if (done)
            {
                pnlCompletedAction.Visible = true;
                Certificate certificate = CertificateBLL.GetCertificateByUserAndCourse(userId, course.CourseId);
                if (certificate != null)
                {
                    hypCertificate.Visible = true;
                    hypCertificate.NavigateUrl = "~/Learner/Certificate.aspx?id=" + certificate.CertificateId;
                    hypBuyPrimary.Visible = true;
                    hypBuyPrimary.Text = "View Certificate";
                    hypBuyPrimary.NavigateUrl = "~/Learner/Certificate.aspx?id=" + certificate.CertificateId;
                }
                else
                {
                    hypCertificate.Visible = false;
                    hypBuyPrimary.Visible = true;
                    hypBuyPrimary.Text = "Review Course";
                    hypBuyPrimary.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;
                }
                hypCompletedCourse.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;
                return;
            }

            pnlEnrolledAction.Visible = true;
            litEnrolledProgress.Text = percent == 0 ? "Not Started" : "Progress: " + percent + "%";
            hypContinue.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;
            hypBuyPrimary.Visible = true;
            hypBuyPrimary.Text = "Continue Learning";
            hypBuyPrimary.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;
        }

        // Runs when the Enroll button is clicked.
        protected void btnEnroll_Click(object sender, EventArgs e)
        {
            pnlEnrollSuccess.Visible = false;
            pnlEnrollError.Visible = false;

            if (!AuthHelper.IsLoggedIn())
            {
                Response.Redirect("~/Account/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), true);
                return;
            }

            if (AuthHelper.IsAdmin())
            {
                ShowEnrollError("Administrators cannot enroll as learners.");
                return;
            }

            if (!AuthHelper.IsLearner())
            {
                Response.Redirect("~/Default.aspx", true);
                return;
            }

            // Course id comes from server-side ViewState and is re-validated
            // against the database before any enrollment is created.
            object stored = ViewState["CourseId"];
            int courseId = stored == null ? 0 : (int)stored;
            Course course = CourseBLL.GetCourseById(courseId);
            if (course == null)
            {
                ShowEnrollError("This course is not available for enrollment.");
                return;
            }

            int userId = SessionHelper.CurrentUserId.Value;

            try
            {
                EnrollmentBLL.Enroll(userId, courseId);

                litSuccessText.Text = "You have successfully enrolled in " + course.Title + ".";
                hypSuccessContinue.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;
                ShowState(course);
                pnlEnrollSuccess.Visible = true;
            }
            catch (InvalidOperationException)
            {
                // Verify the learner is not already enrolled before creating
                // a new enrollment record.
                if (EnrollmentBLL.IsEnrolled(userId, courseId))
                {
                    ShowEnrollError("You are already enrolled in this course.");
                    ShowState(course);
                }
                else
                {
                    ShowEnrollError("This course is not available for enrollment.");
                }
            }
            catch (Exception)
            {
                // Re-check: a rapid double-click may have created the row
                // between validation and insert (unique constraint backstop).
                if (EnrollmentBLL.IsEnrolled(userId, courseId))
                {
                    ShowEnrollError("You are already enrolled in this course.");
                    ShowState(course);
                }
                else
                {
                    ShowEnrollError("Something went wrong. Please try again.");
                }
            }
        }

        // Handles show enroll error.
        private void ShowEnrollError(string message)
        {
            lblEnrollError.Text = message;
            pnlEnrollError.Visible = true;
        }

        // Handles first non empty.
        private static string FirstNonEmpty(string first, string second)
        {
            if (!string.IsNullOrWhiteSpace(first))
            {
                return first;
            }
            if (!string.IsNullOrWhiteSpace(second))
            {
                return second;
            }
            return string.Empty;
        }

        // Builds the expandable lesson list for one curriculum section
        // from live video, reading and quiz records.
        // Gets section details.
        protected string GetSectionDetails(object sectionIdObj)
        {
            int sectionId;
            if (sectionIdObj == null || !int.TryParse(sectionIdObj.ToString(), out sectionId))
            {
                return string.Empty;
            }

            System.Text.StringBuilder html = new System.Text.StringBuilder();
            html.Append("<ul class=\"acc-lessons\">");

            foreach (Video video in VideoBLL.GetVideosBySection(sectionId))
            {
                html.Append("<li><span>Video</span> ");
                html.Append(HttpUtility.HtmlEncode(video.Title));
                html.Append("</li>");
            }

            foreach (PDFResource resource in PDFResourceBLL.GetPDFResourcesBySection(sectionId))
            {
                html.Append("<li><span>Reading</span> ");
                html.Append(HttpUtility.HtmlEncode(resource.Title));
                html.Append("</li>");
            }

            Quiz quiz = QuizBLL.GetQuizBySection(sectionId);
            if (quiz != null)
            {
                html.Append("<li><span>Quiz</span> ");
                html.Append(HttpUtility.HtmlEncode(quiz.Title));
                html.Append("</li>");
            }

            html.Append("</ul>");
            return html.ToString();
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
    }
}
