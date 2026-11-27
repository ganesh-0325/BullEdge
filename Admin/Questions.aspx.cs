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

namespace BullEdge.Admin
{
    public partial class Questions : Page
    {
        private int SelectedQuizId
        {
            get
            {
                int id;
                if (int.TryParse(ddlQuiz.SelectedValue, out id))
                {
                    return id;
                }
                return 0;
            }
        }

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Manage Questions";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                ddlCourse.DataSource = CourseBLL.GetAllCourses();
                ddlCourse.DataTextField = "Title";
                ddlCourse.DataValueField = "CourseId";
                ddlCourse.DataBind();

                int preselectQuiz;
                if (int.TryParse(Request.QueryString["QuizId"], out preselectQuiz))
                {
                    Quiz quiz = QuizBLL.GetQuizById(preselectQuiz);
                    if (quiz != null)
                    {
                        int courseId = ResolveCourseId(quiz);
                        if (courseId > 0)
                        {
                            ListItem courseItem = ddlCourse.Items.FindByValue(courseId.ToString());
                            if (courseItem != null)
                            {
                                ddlCourse.ClearSelection();
                                courseItem.Selected = true;
                            }
                        }
                    }
                }

                BindQuizzes();

                if (int.TryParse(Request.QueryString["QuizId"], out preselectQuiz))
                {
                    ListItem quizItem = ddlQuiz.Items.FindByValue(preselectQuiz.ToString());
                    if (quizItem != null)
                    {
                        ddlQuiz.ClearSelection();
                        quizItem.Selected = true;
                    }
                }

                BindGrid();
            }
        }

        // Handles ddl course_ selected index changed.
        protected void ddlCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindQuizzes();
            BindGrid();
        }

        // Handles ddl quiz_ selected index changed.
        protected void ddlQuiz_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        // Runs when the Add button is clicked.
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedQuizId <= 0)
                {
                    throw new InvalidOperationException("Select a quiz first.");
                }

                int points = 1;
                int.TryParse(txtPoints.Text, out points);
                int order = 0;
                int.TryParse(txtOrder.Text, out order);

                QuestionBLL.CreateQuestion(SelectedQuizId, txtQuestion.Text, points, order);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Question added. Now add at least two options.";
                txtQuestion.Text = string.Empty;
                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles gv questions_ row command.
        protected void gvQuestions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int questionId = Convert.ToInt32(e.CommandArgument);
                Question question = QuestionBLL.GetQuestionById(questionId);
                if (question == null || question.QuizId != SelectedQuizId)
                {
                    throw new InvalidOperationException("Question does not belong to the selected quiz.");
                }

                if (e.CommandName == "ToggleActive")
                {
                    QuestionBLL.SetQuestionActiveStatus(questionId, !question.IsActive);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = question.IsActive ? "Question deactivated." : "Question activated.";
                }
                else if (e.CommandName == "DeleteQuestion")
                {
                    QuestionBLL.DeleteQuestion(questionId);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "Question deleted.";
                }
                else
                {
                    return;
                }

                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles bind quizzes.
        private void BindQuizzes()
        {
            List<QuizOption> options = new List<QuizOption>();
            int courseId;
            if (int.TryParse(ddlCourse.SelectedValue, out courseId) && courseId > 0)
            {
                foreach (Section section in SectionBLL.GetAllSectionsByCourse(courseId))
                {
                    Quiz sectionQuiz = QuizBLL.GetSectionQuizAnyStatus(section.SectionId);
                    if (sectionQuiz != null)
                    {
                        options.Add(new QuizOption(sectionQuiz.QuizId, "Section: " + section.Title + " - " + sectionQuiz.Title));
                    }
                }

                Quiz final = QuizDAL.GetFinalAssessmentByCourse(courseId);
                if (final != null)
                {
                    options.Add(new QuizOption(final.QuizId, "Final: " + final.Title));
                }
            }

            ddlQuiz.DataSource = options;
            ddlQuiz.DataTextField = "Label";
            ddlQuiz.DataValueField = "QuizId";
            ddlQuiz.DataBind();
        }

        // Handles resolve course id.
        private int ResolveCourseId(Quiz quiz)
        {
            if (quiz.CourseId.HasValue)
            {
                return quiz.CourseId.Value;
            }

            if (quiz.SectionId.HasValue)
            {
                Section section = SectionBLL.GetSectionById(quiz.SectionId.Value);
                if (section != null)
                {
                    return section.CourseId;
                }
            }

            return 0;
        }

        // Handles bind grid.
        private void BindGrid()
        {
            if (SelectedQuizId > 0)
            {
                gvQuestions.DataSource = QuestionBLL.GetAllQuestionsByQuiz(SelectedQuizId);
            }
            else
            {
                gvQuestions.DataSource = null;
            }
            gvQuestions.DataBind();
        }

        private class QuizOption
        {
            public QuizOption(int quizId, string label)
            {
                QuizId = quizId;
                Label = label;
            }

            public int QuizId { get; set; }
            public string Label { get; set; }
        }
    }
}
