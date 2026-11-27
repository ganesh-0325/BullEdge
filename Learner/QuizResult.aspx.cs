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
    public partial class QuizResult : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Quiz Result";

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
            Section section = (quiz == null || !quiz.SectionId.HasValue) ? null : SectionDAL.GetSectionById(quiz.SectionId.Value);
            Course course = section == null ? null : CourseDAL.GetCourseById(section.CourseId);
            if (course == null)
            {
                // Course-level final assessments have no section; resolve
                // the course through the result's own enrollment instead.
                Enrollment er = EnrollmentDAL.GetEnrollmentById(result.EnrollmentId);
                if (er != null)
                {
                    course = CourseDAL.GetCourseById(er.CourseId);
                }
            }

            litQuizTitle.Text = quiz == null ? "Quiz Result" : quiz.Title;
            litCourseLine.Text = (course == null ? string.Empty : course.Title + " · ")
                + (section == null ? string.Empty : section.Title);

            // Percentage is derived here from stored points; the stored
            // score itself is never recomputed from client values.
            int percent = result.MaxScore == 0 ? 0 : (result.Score * 100) / result.MaxScore;
            litScore.Text = percent.ToString();

            List<Question> questions = quiz == null
                ? new List<Question>()
                : QuizBLL.GetQuestionsForLearner(quiz.QuizId);
            litDetail.Text = result.Score + " of " + result.MaxScore + " points · " + questions.Count + " questions";
            litPassing.Text = quiz == null ? "—" : quiz.PassingScore.ToString();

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
                pnlPassed.Visible = true;
                pnlFailed.Visible = false;
                pnlPassedActions.Visible = true;
                pnlFailedActions.Visible = false;

                Section next = section == null
                    ? null
                    : FindNextSection(section);
                if (next != null)
                {
                    hypContinue.Visible = true;
                    hypContinue.NavigateUrl = "~/Learner/Lesson.aspx?sectionId=" + next.SectionId;
                    hypContinue.Text = "Continue to Next Section";
                }
                else if (section != null)
                {
                    hypContinue.Visible = true;
                    hypContinue.Text = "Back to Course";
                    hypContinue.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + section.CourseId;
                }
                else if (course != null)
                {
                    hypContinue.Visible = true;
                    hypContinue.Text = "Continue Learning";
                    hypContinue.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;
                }
            }
            else
            {
                lblPassBadge.Text = "Not Passed";
                lblPassBadge.CssClass = "badge badge-gray";
                pnlPassed.Visible = false;
                pnlFailed.Visible = true;
                pnlPassedActions.Visible = false;
                pnlFailedActions.Visible = true;
                if (section != null)
                {
                    hypRetry.Visible = true;
                    hypRetry.NavigateUrl = "~/Learner/Quiz.aspx?quizId=" + result.QuizId;
                }
                else if (course != null)
                {
                    hypRetry.Visible = true;
                    hypRetry.NavigateUrl = "~/Learner/FinalAssessment.aspx?courseId=" + course.CourseId;
                }
            }

            if (section != null)
            {
                hypLesson.NavigateUrl = "~/Learner/Lesson.aspx?sectionId=" + section.SectionId;
            }
            else if (course != null)
            {
                hypLesson.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + course.CourseId;
            }
            else
            {
                hypLesson.NavigateUrl = "~/Learner/MyCourses.aspx";
            }

            rptAttempts.DataSource = QuizResultBLL.GetUserQuizAttempts(userId, result.QuizId);
            rptAttempts.DataBind();
        }

        // Gets d next section.
        private static Section FindNextSection(Section current)
        {
            List<Section> sections = SectionBLL.GetSectionsByCourse(current.CourseId);
            Section next = null;
            foreach (Section section in sections)
            {
                if (section.DisplayOrder > current.DisplayOrder
                    && (next == null || section.DisplayOrder < next.DisplayOrder))
                {
                    next = section;
                }
            }
            return next;
        }
    }
}
