using System;
using System.Collections.Generic;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.
using DbQuiz = BullEdge.Models.Quiz;
using QuizResultModel = BullEdge.Models.QuizResult;

namespace BullEdge.Learner
{
    public partial class FinalAssessmentResult : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Final Assessment Result";

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                LoadResult();
            }
        }

        // Gets d result.
        private void LoadResult()
        {
            int resultId;
            if (!int.TryParse(Request.QueryString["resultId"], out resultId))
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

            // Ownership first: unknown ids go home, foreign rows go denied.
            QuizResultModel result = QuizResultBLL.GetQuizResult(userId, resultId);
            if (result == null)
            {
                if (!QuizResultBLL.QuizResultExists(resultId))
                {
                    Response.Redirect("~/Learner/MyCourses.aspx", true);
                }
                else
                {
                    Response.Redirect("~/Error/AccessDenied.aspx", true);
                }
                return;
            }

            DbQuiz quiz = QuizBLL.GetQuizById(result.QuizId);
            Enrollment enrollment = EnrollmentDAL.GetEnrollmentById(result.EnrollmentId);
            Course course = enrollment == null ? null : CourseDAL.GetCourseById(enrollment.CourseId);

            // A section-level result id never belongs on this page.
            if (quiz == null || quiz.SectionId.HasValue || course == null || enrollment.UserId != userId)
            {
                Response.Redirect("~/Learner/MyCourses.aspx", true);
                return;
            }

            litAssessmentTitle.Text = quiz.Title;
            litCourseLine.Text = course.Title;

            // Percentage is derived here from stored points; the stored
            // score itself is never recomputed from client values.
            int percent = result.MaxScore == 0 ? 0 : (result.Score * 100) / result.MaxScore;
            litScore.Text = percent.ToString();

            List<Question> questions = QuizBLL.GetQuestionsForLearner(quiz.QuizId);
            litDetail.Text = result.Score + " of " + result.MaxScore + " points · " + questions.Count + " questions";
            litPassing.Text = quiz.PassingScore.ToString();

            int answered;
            if (int.TryParse(Request.QueryString["answered"], out answered) && answered >= 0 && answered <= questions.Count)
            {
                litAnswered.Text = "You answered " + answered + " of " + questions.Count + " questions.";
            }
            else
            {
                litAnswered.Text = string.Empty;
            }

            if (result.IsPassed)
            {
                lblPassBadge.Text = "Passed";
                lblPassBadge.CssClass = "badge badge-green";
                litCourseStatus.Text = "Completed";
                hypContinue.Visible = true;
                hypContinue.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;

                // Issue lazily and idempotently: refreshing this page recalculates
                // eligibility and returns the same single certificate, so a pass
                // can never mint duplicates no matter how often it is viewed.
                BullEdge.Models.Certificate certificate = CertificateBLL.GenerateCertificate(userId, course.CourseId);
                litCertNote.Text = "Your BullEdge certificate is ready.";

                // Auto-redirect to certificate page for immediate access
                Response.Redirect("~/Learner/Certificate.aspx?id=" + certificate.CertificateId, true);
            }
            else
            {
                lblPassBadge.Text = "Not Passed";
                lblPassBadge.CssClass = "badge badge-gray";
                litCourseStatus.Text = "In Progress";
                hypRetry.Visible = true;
                hypRetry.NavigateUrl = "~/Learner/FinalAssessment.aspx?courseId=" + course.CourseId;
            }

            hypReview.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;

            rptAttempts.DataSource = QuizResultBLL.GetUserQuizAttempts(userId, result.QuizId);
            rptAttempts.DataBind();
        }
    }
}
