using System;
using System.Collections.Generic;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.
using DbProgress = BullEdge.Models.Progress;

namespace BullEdge.Learner
{
    public partial class Learning : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Learning";

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                LoadOverview();
            }
        }

        // Gets d overview.
        private void LoadOverview()
        {
            int courseId;
            if (!int.TryParse(Request.QueryString["courseId"], out courseId))
            {
                Response.Redirect("~/Learner/MyCourses.aspx", true);
                return;
            }

            // The course id is validated; the enrollment is resolved from
            // the authenticated session user, never from the browser.
            Course course = CourseDAL.GetCourseById(courseId);
            if (course == null)
            {
                Response.Redirect("~/Learner/MyCourses.aspx", true);
                return;
            }

            int? currentUserId = SessionHelper.CurrentUserId;
            if (!currentUserId.HasValue)
            {
                AuthHelper.RequireLogin();
                return;
            }

            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(currentUserId.Value, courseId);
            if (enrollment == null)
            {
                Response.Redirect("~/Guest/CourseDetails.aspx?id=" + courseId, true);
                return;
            }

            litCourseTitle.Text = course.Title;

            string levelName = "General";
            LearnerLevel level = LearnerLevelBLL.GetLevelById(course.LearnerLevelId);
            if (level != null)
            {
                levelName = level.LevelName;
            }

            List<Section> sections = SectionBLL.GetSectionsByCourse(courseId);
            litCourseMeta.Text = levelName + " · " + sections.Count + " sections";

            int percent = ProgressBLL.GetCourseProgressPercent(enrollment.EnrollmentId);
            litPercent.Text = percent.ToString();
            pnlBar.Style["width"] = percent + "%";

            Section current = ProgressBLL.GetCurrentSection(currentUserId.Value, courseId);
            List<CurriculumRow> rows = new List<CurriculumRow>();
            foreach (Section section in sections)
            {
                DbProgress row = ProgressDAL.GetByEnrollmentAndSection(enrollment.EnrollmentId, section.SectionId);
                bool done = row != null && row.IsCompleted;
                bool isCurrent = current != null && current.SectionId == section.SectionId;
                bool unlocked = ProgressBLL.IsSectionUnlocked(currentUserId.Value, section.SectionId);

                CurriculumRow item = new CurriculumRow();
                item.Title = section.Title;
                if (done)
                {
                    item.RowCss = "cur-item done";
                    item.IconSvg = IconCheck();
                    item.StatusText = "Completed";
                }
                else if (isCurrent)
                {
                    item.RowCss = "cur-item current";
                    item.IconSvg = IconPlay();
                    item.StatusText = "Current section";
                    // Surface the quiz state so learners know what remains.
                    BullEdge.Models.Quiz quiz = QuizBLL.GetQuizBySection(section.SectionId);
                    if (quiz != null)
                    {
                        BullEdge.Models.QuizResult best = QuizResultDAL.GetBestResultForEnrollment(enrollment.EnrollmentId, quiz.QuizId);
                        if (best == null || !best.IsPassed)
                        {
                            item.StatusText = "Current section · Quiz pending";
                        }
                    }
                }
                else if (unlocked)
                {
                    item.RowCss = "cur-item current";
                    item.IconSvg = IconPlay();
                    item.StatusText = "Available";
                }
                else
                {
                    item.RowCss = "cur-item locked";
                    item.IconSvg = IconLock();
                    item.StatusText = "Locked — complete the previous section first.";
                }
                item.CanOpen = unlocked;
                item.Url = "~/Learner/Lesson.aspx?sectionId=" + section.SectionId;
                rows.Add(item);
            }

            rptCurriculum.DataSource = rows;
            rptCurriculum.DataBind();

            // Final assessment row: locked until all sections are complete,
            // actionable when ready, marked done once passed.
            BullEdge.Models.Quiz final = QuizBLL.GetFinalAssessmentByCourse(courseId);
            if (final != null && final.IsActive)
            {
                pnlFinal.Visible = true;
                BullEdge.Models.Enrollment fe = BullEdge.Data_Access_Layer.EnrollmentDAL.GetUserEnrollment(currentUserId.Value, courseId);
                BullEdge.Models.QuizResult best = null;
                if (fe != null)
                {
                    best = QuizResultDAL.GetBestResultForEnrollment(fe.EnrollmentId, final.QuizId);
                }
                if (best != null && best.IsPassed)
                {
                    litFinalIcon.Text = IconCheck();
                    litFinalStatus.Text = "Completed";
                    hypCert.Visible = true;
                    BullEdge.Models.Certificate certificate = CertificateBLL.GetCertificateByUserAndCourse(currentUserId.Value, courseId);
                    if (certificate != null)
                    {
                        hypCert.NavigateUrl = "~/Learner/Certificate.aspx?id=" + certificate.CertificateId;
                    }
                }
                else if (ProgressBLL.IsReadyForFinalAssessment(currentUserId.Value, courseId))
                {
                    litFinalIcon.Text = IconPlay();
                    litFinalStatus.Text = "Available — all sections complete";
                    hypFinal.Visible = true;
                    hypFinal.NavigateUrl = "~/Learner/FinalAssessment.aspx?courseId=" + courseId;
                }
                else
                {
                    litFinalIcon.Text = IconLock();
                    litFinalStatus.Text = "Locked — complete all course sections first.";
                }
            }
        }

        // Handles icon check.
        private static string IconCheck()
        {
            return "<svg width=\"20\" height=\"20\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"m5 13 4 4L19 7\"/></svg>";
        }

        // Handles icon play.
        private static string IconPlay()
        {
            return "<svg width=\"20\" height=\"20\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><polygon points=\"5 3 19 12 5 21 5 3\"/></svg>";
        }

        // Handles icon lock.
        private static string IconLock()
        {
            return "<svg width=\"20\" height=\"20\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><rect x=\"3\" y=\"11\" width=\"18\" height=\"11\" rx=\"2\"/><path d=\"M7 11V7a5 5 0 0 1 10 0v4\"/></svg>";
        }

        private sealed class CurriculumRow
        {
            public string Title { get; set; }
            public string RowCss { get; set; }
            public string IconSvg { get; set; }
            public string StatusText { get; set; }
            public bool CanOpen { get; set; }
            public string Url { get; set; }
        }
    }
}
