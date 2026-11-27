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
    public partial class Options : Page
    {
        private int SelectedQuestionId
        {
            get
            {
                int id;
                if (int.TryParse(ddlQuestion.SelectedValue, out id))
                {
                    return id;
                }
                return 0;
            }
        }

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Manage Answer Options";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                BindQuizList();

                int preselectQuestion;
                if (int.TryParse(Request.QueryString["QuestionId"], out preselectQuestion))
                {
                    Question question = QuestionBLL.GetQuestionById(preselectQuestion);
                    if (question != null)
                    {
                        ListItem quizItem = ddlQuiz.Items.FindByValue(question.QuizId.ToString());
                        if (quizItem != null)
                        {
                            ddlQuiz.ClearSelection();
                            quizItem.Selected = true;
                        }
                    }
                }

                BindQuestions();

                if (int.TryParse(Request.QueryString["QuestionId"], out preselectQuestion))
                {
                    ListItem questionItem = ddlQuestion.Items.FindByValue(preselectQuestion.ToString());
                    if (questionItem != null)
                    {
                        ddlQuestion.ClearSelection();
                        questionItem.Selected = true;
                    }
                }

                BindGrid();
            }
        }

        // Handles ddl quiz_ selected index changed.
        protected void ddlQuiz_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindQuestions();
            BindGrid();
        }

        // Handles ddl question_ selected index changed.
        protected void ddlQuestion_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        // Runs when the Add button is clicked.
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedQuestionId <= 0)
                {
                    throw new InvalidOperationException("Select a question first.");
                }

                int order = 0;
                int.TryParse(txtOrder.Text, out order);
                if (order < 0)
                {
                    order = 0;
                }

                OptionBLL.CreateOption(SelectedQuestionId, txtOption.Text, chkCorrect.Checked, order);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Option added.";
                txtOption.Text = string.Empty;
                chkCorrect.Checked = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles gv options_ row command.
        protected void gvOptions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int optionId = Convert.ToInt32(e.CommandArgument);
                Option option = OptionBLL.GetOptionById(optionId);
                if (option == null || option.QuestionId != SelectedQuestionId)
                {
                    throw new InvalidOperationException("Option does not belong to the selected question.");
                }

                if (e.CommandName == "MarkCorrect")
                {
                    OptionBLL.SetCorrectOption(SelectedQuestionId, optionId);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "Correct answer updated.";
                }
                else if (e.CommandName == "DeleteOption")
                {
                    OptionBLL.DeleteOption(optionId);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "Option deleted.";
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

        // Handles bind quiz list.
        private void BindQuizList()
        {
            List<QuizChoice> choices = new List<QuizChoice>();
            foreach (Course course in CourseBLL.GetAllCourses())
            {
                foreach (Section section in SectionBLL.GetAllSectionsByCourse(course.CourseId))
                {
                    Quiz sectionQuiz = QuizBLL.GetSectionQuizAnyStatus(section.SectionId);
                    if (sectionQuiz != null)
                    {
                        choices.Add(new QuizChoice(sectionQuiz.QuizId, course.Title + " / " + section.Title));
                    }
                }

                Quiz final = QuizDAL.GetFinalAssessmentByCourse(course.CourseId);
                if (final != null)
                {
                    choices.Add(new QuizChoice(final.QuizId, course.Title + " / Final"));
                }
            }

            ddlQuiz.DataSource = choices;
            ddlQuiz.DataTextField = "Label";
            ddlQuiz.DataValueField = "QuizId";
            ddlQuiz.DataBind();
        }

        // Handles bind questions.
        private void BindQuestions()
        {
            int quizId;
            if (int.TryParse(ddlQuiz.SelectedValue, out quizId) && quizId > 0)
            {
                ddlQuestion.DataSource = QuestionBLL.GetQuestionsByQuiz(quizId);
                ddlQuestion.DataTextField = "QuestionText";
                ddlQuestion.DataValueField = "QuestionId";
                ddlQuestion.DataBind();
            }
            else
            {
                ddlQuestion.Items.Clear();
            }
        }

        // Handles bind grid.
        private void BindGrid()
        {
            if (SelectedQuestionId > 0)
            {
                Question question = QuestionBLL.GetQuestionById(SelectedQuestionId);
                if (question != null)
                {
                    string text = question.QuestionText;
                    litQuestion.Text = text != null && text.Length > 120 ? Server.HtmlEncode(text.Substring(0, 120)) + "..." : Server.HtmlEncode(text ?? string.Empty);
                }

                gvOptions.DataSource = OptionBLL.GetOptionsByQuestion(SelectedQuestionId);
            }
            else
            {
                gvOptions.DataSource = null;
            }
            gvOptions.DataBind();
        }

        private class QuizChoice
        {
            public QuizChoice(int quizId, string label)
            {
                QuizId = quizId;
                Label = label;
            }

            public int QuizId { get; set; }
            public string Label { get; set; }
        }
    }
}
