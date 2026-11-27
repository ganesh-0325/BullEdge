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
    public partial class Quiz : Page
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
            Page.Title = "BullEdge | Quiz";

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                LoadHeader();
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

        // Builds questions.
        private void BuildQuestions()
        {
            int? userId = SessionHelper.CurrentUserId;
            if (!userId.HasValue)
            {
                return;
            }

            int quizId;
            if (!int.TryParse(Request.QueryString["quizId"], out quizId))
            {
                return;
            }

            DbQuiz quiz;
            try
            {
                // Full server-side access check before rendering anything.
                quiz = QuizBLL.ValidateQuizAccess(userId.Value, quizId);
            }
            catch
            {
                return;
            }

            int number = 0;
            int total = QuizBLL.GetQuestionsForLearner(quiz.QuizId).Count;
            foreach (Question question in QuizBLL.GetQuestionsForLearner(quiz.QuizId))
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
                options.ID = "q_" + question.QuestionId;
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

        // Gets d header.
        private void LoadHeader()
        {
            int userId = CurrentUserId();

            int quizId;
            if (!int.TryParse(Request.QueryString["quizId"], out quizId))
            {
                Response.Redirect("~/Learner/MyCourses.aspx", true);
                return;
            }

            DbQuiz quiz;
            try
            {
                quiz = QuizBLL.ValidateQuizAccess(userId, quizId);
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

            Section section = SectionDAL.GetSectionById(quiz.SectionId.Value);
            Course course = section == null ? null : CourseDAL.GetCourseById(section.CourseId);
            List<Question> questions = QuizBLL.GetQuestionsForLearner(quizId);

            litQuizTitle.Text = quiz.Title;
            litQuizMeta.Text = (course == null ? string.Empty : course.Title + " · ")
                + (section == null ? string.Empty : section.Title + " · ")
                + questions.Count + " questions · Passing score: " + quiz.PassingScore + "%";
            hypBack.NavigateUrl = "~/Learner/Lesson.aspx?sectionId=" + quiz.SectionId.Value;
            pnlQuiz.Visible = true;
        }

        // Runs when the Submit button is clicked.
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            HideError();

            try
            {
                int userId = CurrentUserId();

                int quizId;
                if (!int.TryParse(Request.QueryString["quizId"], out quizId))
                {
                    ShowError("Quiz not found.");
                    return;
                }

                // Collect only submitted option IDs. Anything missing counts
                // as incorrect; the server grades everything from scratch.
                Dictionary<int, int> answers = new Dictionary<int, int>();
                foreach (Question question in QuizBLL.GetQuestionsForLearner(quizId))
                {
                    RadioButtonList options = (RadioButtonList)phQuestions.FindControl("q_" + question.QuestionId);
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

                QuizResultModel result = QuizResultBLL.SubmitQuizAttempt(userId, quizId, answers);
                Response.Redirect("~/Learner/QuizResult.aspx?resultId=" + result.QuizResultId + "&answered=" + answers.Count, true);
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
