using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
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
    public partial class FinalAssessment : Page
    {
        // Handles page_ init.
        protected void Page_Init(object sender, EventArgs e)
        {
            // Dynamic answer controls must exist before ViewState loads,
            // on every request including postbacks, with stable IDs.
            BuildQuestions();
        }

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Final Assessment";

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                LoadAssessment();
            }
        }

        // Handles current user id.
        private int CurrentUserId()
        {
            int? id = SessionHelper.CurrentUserId;
            if (!id.HasValue)
            {
                AuthHelper.RequireLogin();
                return 0;
            }
            return id.Value;
        }

        // Handles current course id.
        private int CurrentCourseId()
        {
            int courseId;
            if (!int.TryParse(Request.QueryString["courseId"], out courseId))
            {
                throw new InvalidOperationException("Course not found.");
            }
            return courseId;
        }

        // Builds questions.
        private void BuildQuestions()
        {
            int? userId = SessionHelper.CurrentUserId;
            if (!userId.HasValue)
            {
                return;
            }

            int courseId;
            if (!int.TryParse(Request.QueryString["courseId"], out courseId))
            {
                return;
            }

            DbQuiz final;
            try
            {
                // Full server-side access check before rendering anything.
                final = QuizBLL.ValidateFinalAssessmentAccess(userId.Value, courseId);
            }
            catch
            {
                return;
            }

            int number = 0;
            int total = QuizBLL.GetQuestionsForLearner(final.QuizId).Count;
            foreach (Question question in QuizBLL.GetQuestionsForLearner(final.QuizId))
            {
                number++;

                Panel card = new Panel();
                card.CssClass = "quiz-qcard";

                Literal heading = new Literal();
                heading.Text = "<h3>Question " + number + " of " + total + "</h3><p>"
                    + HttpUtility.HtmlEncode(question.QuestionText) + "</p>";
                card.Controls.Add(heading);

                // Options come from the learner-safe query: IsCorrect is
                // never selected from the database, so it cannot leak.
                RadioButtonList options = new RadioButtonList();
                options.ID = "fq_" + question.QuestionId;
                options.CssClass = "quiz-options";
                options.RepeatLayout = RepeatLayout.Flow;
                options.RepeatDirection = RepeatDirection.Vertical;
                foreach (LearnerOption option in QuizBLL.GetOptionsForLearner(question.QuestionId))
                {
                    options.Items.Add(new ListItem(option.OptionText, option.OptionId.ToString()));
                }
                card.Controls.Add(options);

                phQuestions.Controls.Add(card);
            }
        }

        // Gets d assessment.
        private void LoadAssessment()
        {
            int userId = CurrentUserId();

            int courseId;
            if (!int.TryParse(Request.QueryString["courseId"], out courseId))
            {
                Response.Redirect("~/Learner/MyCourses.aspx", true);
                return;
            }

            DbQuiz final;
            try
            {
                final = QuizBLL.ValidateFinalAssessmentAccess(userId, courseId);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
                return;
            }
            catch (Exception)
            {
                ShowError("Something went wrong. Please try again.");
                return;
            }

            Course course = CourseDAL.GetCourseById(courseId);
            List<Question> questions = QuizBLL.GetQuestionsForLearner(final.QuizId);

            litAssessmentTitle.Text = final.Title;
            litCourseName.Text = course == null ? string.Empty : course.Title;
            litAssessmentMeta.Text = questions.Count + " questions · Passing score: " + final.PassingScore + "%";
            hypBack.NavigateUrl = "~/Learner/Learning.aspx?courseId=" + courseId;
            pnlAssessment.Visible = true;
        }

        // Runs when the Submit button is clicked.
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            HideError();

            try
            {
                int userId = CurrentUserId();
                int courseId = CurrentCourseId();

                DbQuiz final = QuizBLL.ValidateFinalAssessmentAccess(userId, courseId);

                // Collect only submitted option IDs. Anything missing counts
                // as incorrect; the server grades everything from scratch.
                Dictionary<int, int> answers = new Dictionary<int, int>();
                foreach (Question question in QuizBLL.GetQuestionsForLearner(final.QuizId))
                {
                    RadioButtonList options = (RadioButtonList)phQuestions.FindControl("fq_" + question.QuestionId);
                    if (options == null)
                    {
                        continue;
                    }

                    int optionId;
                    if (int.TryParse(options.SelectedValue, out optionId))
                    {
                        answers.Add(question.QuestionId, optionId);
                    }
                }

                QuizResultModel result = QuizResultBLL.SubmitFinalAssessment(userId, courseId, final.QuizId, answers);
                Response.Redirect("~/Learner/FinalAssessmentResult.aspx?resultId=" + result.QuizResultId + "&answered=" + answers.Count, true);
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

        // Handles show error.
        private void ShowError(string message)
        {
            lblError.Text = message;
            pnlError.Visible = true;
        }

        // Handles hide error.
        private void HideError()
        {
            pnlError.Visible = false;
        }
    }
}
