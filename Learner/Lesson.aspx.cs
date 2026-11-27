using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.
using DbProgress = BullEdge.Models.Progress;
using DbQuiz = BullEdge.Models.Quiz;

namespace BullEdge.Learner
{
    public partial class Lesson : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Lesson";

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                LoadLesson();
            }
        }

        // Gets d lesson.
        private void LoadLesson()
        {
            int sectionId;
            if (!int.TryParse(Request.QueryString["sectionId"], out sectionId))
            {
                Response.Redirect("~/Learner/MyCourses.aspx", true);
                return;
            }

            Section section = SectionDAL.GetSectionById(sectionId);
            if (section == null)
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
            int userId = currentUserId.Value;

            // Ownership: enrollment resolved from the session user only.
            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, section.CourseId);
            if (enrollment == null)
            {
                Response.Redirect("~/Guest/CourseDetails.aspx?id=" + section.CourseId, true);
                return;
            }

            Course course = CourseDAL.GetCourseById(section.CourseId);
            litCourseName.Text = course == null ? string.Empty : course.Title;
            litSectionTitle.Text = section.Title;
            List<Section> allSections = SectionBLL.GetSectionsByCourse(section.CourseId);
            int position = 0;
            foreach (Section ordered in allSections)
            {
                if (ordered.DisplayOrder <= section.DisplayOrder)
                {
                    position++;
                }
            }
            litSectionNumber.Text = "Section " + position + " of " + allSections.Count;

            // Course progress is calculated server-side from database records.
            int coursePercent = ProgressBLL.GetCompletionPercentage(userId, section.CourseId);
            litCoursePercent.Text = coursePercent.ToString();
            pnlCourseBar.Style["width"] = coursePercent + "%";

            if (!ProgressBLL.IsSectionUnlocked(userId, sectionId))
            {
                // Locked sections never render content; the learner is sent
                // back to wherever they are actually allowed to learn.
                pnlContent.Visible = false;
                pnlLocked.Visible = true;
                Section current = ProgressBLL.GetCurrentSection(userId, section.CourseId);
                if (current != null)
                {
                    hypCurrent.NavigateUrl = "~/Learner/Lesson.aspx?sectionId=" + current.SectionId;
                }
                else
                {
                    hypCurrent.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + section.CourseId;
                }
                return;
            }

            pnlLocked.Visible = false;
            pnlContent.Visible = true;
            pnlActivity.Visible = true;

            SectionProgress status = ProgressBLL.GetSectionProgress(userId, sectionId);

            lblStatusBadge.Text = status.IsCompleted ? "Completed" : (HasStarted(status) ? "In Progress" : "Not Started");
            lblStatusBadge.CssClass = status.IsCompleted ? "badge badge-green" : (HasStarted(status) ? "badge badge-blue" : "badge badge-gray");

            BindCurriculum(userId, section);
            BindVideos(sectionId, status);
            BindPdfs(sectionId, status);
            BindQuiz(userId, sectionId, status);
            BindNavigation(userId, section, status);
            BindSectionActivity(status);
        }

        // Checks has started (yes/no answer).
        private static bool HasStarted(SectionProgress status)
        {
            return status.VideoDone || status.PdfDone || status.QuizPassed;
        }

        // Handles bind section activity.
        private void BindSectionActivity(SectionProgress status)
        {
            // Absent resources render nothing, so the checklist only ever
            // shows activities this section actually requires.
            litActVideo.Text = ActivityRow("Video", status.VideoRequired, status.VideoDone);
            litActPdf.Text = ActivityRow("Reading", status.PdfRequired, status.PdfDone);
            litActQuiz.Text = ActivityRow("Quiz", status.QuizRequired, status.QuizPassed);
        }

        // Each row pairs an icon with text so meaning never depends on color alone.
        // Handles activity row.
        private static string ActivityRow(string label, bool required, bool done)
        {
            if (!required)
            {
                return string.Empty;
            }
            if (done)
            {
                return "<span class=\"act-icon act-done\">" + IconCheckSmall() + "</span><span>" + label + " — Completed</span>";
            }
            return "<span class=\"act-icon act-todo\">" + IconCircle() + "</span><span>" + label + " — Not completed</span>";
        }

        // Handles icon check small.
        private static string IconCheckSmall()
        {
            return "<svg width=\"16\" height=\"16\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"m5 13 4 4L19 7\"/></svg>";
        }

        // Handles icon circle.
        private static string IconCircle()
        {
            return "<svg width=\"16\" height=\"16\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.8\"><circle cx=\"12\" cy=\"12\" r=\"8\"/></svg>";
        }

        // Handles bind curriculum.
        private void BindCurriculum(int userId, Section current)
        {
            List<Section> sections = SectionBLL.GetSectionsByCourse(current.CourseId);
            Section active = ProgressBLL.GetCurrentSection(userId, current.CourseId);

            List<CurriculumRow> rows = new List<CurriculumRow>();
            foreach (Section section in sections)
            {
                DbProgress row = ProgressDAL.GetByEnrollmentAndSection(
                    EnrollmentDAL.GetUserEnrollment(userId, current.CourseId).EnrollmentId, section.SectionId);
                bool done = row != null && row.IsCompleted;
                bool unlocked = ProgressBLL.IsSectionUnlocked(userId, section.SectionId);
                bool isCurrent = active != null && active.SectionId == section.SectionId;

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
                    item.StatusText = "Locked";
                }
                // No self-link: the section being viewed never gets an Open
                // button pointing back at itself.
                item.CanOpen = unlocked && section.SectionId != current.SectionId;
                item.Url = "~/Learner/Lesson.aspx?sectionId=" + section.SectionId;
                rows.Add(item);
            }

            rptCurriculum.DataSource = rows;
            rptCurriculum.DataBind();
        }

        // Handles bind videos.
        private void BindVideos(int sectionId, SectionProgress status)
        {
            List<Video> videos = VideoBLL.GetVideosBySection(sectionId);
            if (videos.Count == 0)
            {
                pnlVideoSection.Visible = false;
                return;
            }

            pnlVideoSection.Visible = true;

            List<VideoRow> rows = new List<VideoRow>();
            foreach (Video video in videos)
            {
                VideoRow row = new VideoRow();
                row.Title = video.Title;
                row.DurationText = video.DurationMinutes.HasValue ? ("About " + video.DurationMinutes.Value + " min") : "Video";
                row.PlayerHtml = BuildPlayerHtml(video.VideoUrl);
                rows.Add(row);
            }
            rptVideos.DataSource = rows;
            rptVideos.DataBind();

            lblVideoBadge.Text = status.VideoDone ? "Completed" : "Not Started";
            lblVideoBadge.CssClass = status.VideoDone ? "badge badge-green" : "badge badge-gray";

            pnlVideoAction.Visible = true;
            btnMarkVideo.Visible = !status.VideoDone;
            litVideoState.Text = status.VideoDone ? "Video: Completed." : "Video: not completed yet.";
        }

        // Handles bind pdfs.
        private void BindPdfs(int sectionId, SectionProgress status)
        {
            List<PDFResource> resources = PDFResourceBLL.GetPDFResourcesBySection(sectionId);
            if (resources.Count == 0)
            {
                pnlPdfSection.Visible = false;
                return;
            }

            pnlPdfSection.Visible = true;

            // Reading unlocks only after the section video is complete,
            // so the intended Video → PDF → Quiz order is preserved.
            bool videoGateOpen = !status.VideoRequired || status.VideoDone;
            if (!videoGateOpen)
            {
                lblPdfBadge.Text = "Locked";
                lblPdfBadge.CssClass = "badge badge-gray";
                pnlPdfLocked.Visible = true;
                return;
            }

            lblPdfBadge.Text = status.PdfDone ? "Completed" : "Not Started";
            lblPdfBadge.CssClass = status.PdfDone ? "badge badge-green" : "badge badge-gray";

            // Clear the stale lock panel carried over in ViewState when the
            // video was completed during this same postback.
            pnlPdfLocked.Visible = false;

            rptPdfs.DataSource = resources;
            rptPdfs.DataBind();

            pnlPdfAction.Visible = true;
            btnMarkPdf.Visible = !status.PdfDone;
            litPdfState.Text = status.PdfDone ? "Reading: Completed." : "Reading: not completed yet.";
        }

        // Handles bind quiz.
        private void BindQuiz(int userId, int sectionId, SectionProgress status)
        {
            DbQuiz quiz = QuizBLL.GetQuizBySection(sectionId);
            if (quiz == null)
            {
                pnlQuizSection.Visible = false;
                return;
            }

            pnlQuizSection.Visible = true;

            litQuizName.Text = quiz.Title;

            if (status.QuizPassed)
            {
                lblQuizBadge.Text = "Passed";
                lblQuizBadge.CssClass = "badge badge-green";
                litQuizHint.Text = string.Empty;
                hypStartQuiz.Visible = false;
                return;
            }

            lblQuizBadge.Text = "Not passed yet";
            lblQuizBadge.CssClass = "badge badge-gray";

            // The quiz stays locked until required video and reading are done,
            // so learners always understand what to do next.
            if (status.VideoRequired && !status.VideoDone)
            {
                litQuizHint.Text = "Complete the video first.";
                hypStartQuiz.Visible = false;
            }
            else if (status.PdfRequired && !status.PdfDone)
            {
                litQuizHint.Text = "Complete the reading first.";
                hypStartQuiz.Visible = false;
            }
            else
            {
                litQuizHint.Text = "Quiz Ready — test what you learned.";
                hypStartQuiz.NavigateUrl = "~/Learner/Quiz.aspx?quizId=" + quiz.QuizId;
                hypStartQuiz.Visible = true;
            }
        }

        // Handles bind navigation.
        private void BindNavigation(int userId, Section current, SectionProgress status)
        {
            List<Section> sections = SectionBLL.GetSectionsByCourse(current.CourseId);

            Section previous = null;
            Section next = null;
            foreach (Section section in sections)
            {
                if (section.DisplayOrder < current.DisplayOrder
                    && (previous == null || section.DisplayOrder > previous.DisplayOrder))
                {
                    previous = section;
                }
                if (section.DisplayOrder > current.DisplayOrder
                    && (next == null || section.DisplayOrder < next.DisplayOrder))
                {
                    next = section;
                }
            }

            if (previous != null)
            {
                hypPrev.Visible = true;
                hypPrev.NavigateUrl = "~/Learner/Lesson.aspx?sectionId=" + previous.SectionId;
            }

            if (status.IsCompleted)
            {
                if (next != null)
                {
                    hypNext.Visible = true;
                    hypNext.NavigateUrl = "~/Learner/Lesson.aspx?sectionId=" + next.SectionId;
                }
                else
                {
                    hypNext.Visible = true;
                    hypNext.Text = "Back to Overview";
                    hypNext.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + current.CourseId;
                }
                litCompleteHint.Text = string.Empty;
                return;
            }

            if (status.CanComplete)
            {
                btnComplete.Visible = true;
                litCompleteHint.Text = string.Empty;
            }
            else
            {
                litCompleteHint.Text = "Complete all required activities above to unlock completion.";
            }
        }

        // Runs when the Mark Video button is clicked.
        protected void btnMarkVideo_Click(object sender, EventArgs e)
        {
            HideFeedback();
            try
            {
                int sectionId = CurrentSectionId();
                int userId = SessionHelper.CurrentUserId.Value;
                ProgressBLL.MarkVideoComplete(userId, sectionId);
                ShowMessage("Video marked as complete.");
                LoadLesson();
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (Exception)
            {
                ShowError("Something went wrong. Please try again.");
            }
        }

        // Runs when the Mark Pdf button is clicked.
        protected void btnMarkPdf_Click(object sender, EventArgs e)
        {
            HideFeedback();
            try
            {
                int sectionId = CurrentSectionId();
                int userId = SessionHelper.CurrentUserId.Value;
                ProgressBLL.MarkPDFComplete(userId, sectionId);
                ShowMessage("Reading marked as complete.");
                LoadLesson();
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (Exception)
            {
                ShowError("Something went wrong. Please try again.");
            }
        }

        // Runs when the Complete button is clicked.
        protected void btnComplete_Click(object sender, EventArgs e)
        {
            HideFeedback();
            try
            {
                int sectionId = CurrentSectionId();
                int userId = SessionHelper.CurrentUserId.Value;
                ProgressBLL.CompleteSection(userId, sectionId);

                // Auto-advance like a course player: move straight into the
                // next unlocked lesson instead of dropping back to overview.
                Section section = SectionDAL.GetSectionById(sectionId);
                Section next = ProgressBLL.GetNextSection(userId, section.CourseId);
                if (next != null)
                {
                    Response.Redirect("~/Learner/Lesson.aspx?sectionId=" + next.SectionId, true);
                }
                Response.Redirect("~/Learner/Learning.aspx?courseId=" + section.CourseId, true);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (System.Threading.ThreadAbortException)
            {
                throw;
            }
            catch (Exception)
            {
                ShowError("Something went wrong. Please try again.");
            }
        }

        // Handles current section id.
        private int CurrentSectionId()
        {
            int sectionId;
            if (!int.TryParse(Request.QueryString["sectionId"], out sectionId))
            {
                throw new InvalidOperationException("Section not found.");
            }
            return sectionId;
        }

        // Handles show message.
        private void ShowMessage(string message)
        {
            litMsg.Text = message;
            pnlMsg.Visible = true;
        }

        // Handles show error.
        private void ShowError(string message)
        {
            lblErr.Text = message;
            pnlErr.Visible = true;
        }

        // Handles hide feedback.
        private void HideFeedback()
        {
            pnlMsg.Visible = false;
            pnlErr.Visible = false;
        }

        // Placeholders ("#" or empty, meaning no file attached yet) render
        // as plain text so learners never get a dead link.
        // Checks is media available (yes/no answer).
        protected static bool IsMediaAvailable(object path)
        {
            string value = path == null ? string.Empty : path.ToString().Trim();
            return value.Length > 0 && value != "#";
        }

        // Builds player html.
        private static string BuildPlayerHtml(string videoUrl)
        {
            string rawUrl = videoUrl == null ? string.Empty : videoUrl.Trim();
            if (rawUrl.Length == 0 || rawUrl == "#")
            {
                return "<span class=\"text-secondary\">Video coming soon.</span>";
            }

            string safeUrl = HttpUtility.HtmlEncode(rawUrl);
            string lowerUrl = safeUrl.ToLowerInvariant();

            string mediaType = null;
            if (lowerUrl.EndsWith(".mp4"))
            {
                mediaType = "video/mp4";
            }
            else if (lowerUrl.EndsWith(".webm"))
            {
                mediaType = "video/webm";
            }
            else if (lowerUrl.EndsWith(".ogg") || lowerUrl.EndsWith(".ogv"))
            {
                mediaType = "video/ogg";
            }

            if (mediaType != null)
            {
                return "<video controls preload=\"none\" style=\"width:100%;max-width:640px;\"><source src=\"" + safeUrl + "\" type=\"" + mediaType + "\"></video>";
            }

            return "<a href=\"" + safeUrl + "\" target=\"_blank\" class=\"btn btn-sm btn-outline\">Open video</a>";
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

        private sealed class VideoRow
        {
            public string Title { get; set; }
            public string DurationText { get; set; }
            public string PlayerHtml { get; set; }
        }
    }
}
