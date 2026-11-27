using System;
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
    public partial class Quizzes : Page
    {
        private int SelectedCourseId
        {
            get
            {
                int id;
                if (int.TryParse(ddlCourse.SelectedValue, out id))
                {
                    return id;
                }
                return 0;
            }
        }

        private int SelectedSectionId
        {
            get
            {
                int id;
                if (int.TryParse(ddlSection.SelectedValue, out id))
                {
                    return id;
                }
                return 0;
            }
        }

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Manage Quizzes";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                ddlCourse.DataSource = CourseBLL.GetAllCourses();
                ddlCourse.DataTextField = "Title";
                ddlCourse.DataValueField = "CourseId";
                ddlCourse.DataBind();

                int preselectSection;
                if (int.TryParse(Request.QueryString["SectionId"], out preselectSection))
                {
                    var presection = SectionBLL.GetSectionById(preselectSection);
                    if (presection != null)
                    {
                        ListItem courseItem = ddlCourse.Items.FindByValue(presection.CourseId.ToString());
                        if (courseItem != null)
                        {
                            ddlCourse.ClearSelection();
                            courseItem.Selected = true;
                        }
                    }
                }

                BindSections();

                if (int.TryParse(Request.QueryString["SectionId"], out preselectSection))
                {
                    ListItem sectionItem = ddlSection.Items.FindByValue(preselectSection.ToString());
                    if (sectionItem != null)
                    {
                        ddlSection.ClearSelection();
                        sectionItem.Selected = true;
                    }
                }

                LoadPanels();
            }
        }

        // Handles ddl course_ selected index changed.
        protected void ddlCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSections();
            LoadPanels();
        }

        // Handles ddl section_ selected index changed.
        protected void ddlSection_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPanels();
        }

        // Runs when the Save Quiz button is clicked.
        protected void btnSaveQuiz_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedSectionId <= 0)
                {
                    throw new InvalidOperationException("Select a section first.");
                }

                int passing = 70;
                int.TryParse(txtPassing.Text, out passing);

                Quiz existing = QuizBLL.GetSectionQuizAnyStatus(SelectedSectionId);
                if (existing == null)
                {
                    int quizId = QuizBLL.CreateQuiz(SelectedSectionId, txtQuizTitle.Text, txtQuizDescription.Text, passing);
                    lnkQuestions.NavigateUrl = "~/Admin/Questions.aspx?QuizId=" + quizId;
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "Section quiz created.";
                }
                else
                {
                    QuizBLL.UpdateQuiz(existing.QuizId, txtQuizTitle.Text, txtQuizDescription.Text, passing);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "Section quiz updated.";
                }

                LoadPanels();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Runs when the Toggle Quiz button is clicked.
        protected void btnToggleQuiz_Click(object sender, EventArgs e)
        {
            try
            {
                Quiz existing = SelectedSectionId > 0 ? QuizBLL.GetSectionQuizAnyStatus(SelectedSectionId) : null;
                if (existing == null)
                {
                    throw new InvalidOperationException("No section quiz exists yet. Save it first.");
                }

                QuizBLL.SetQuizActiveStatus(existing.QuizId, !existing.IsActive);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = existing.IsActive ? "Section quiz deactivated." : "Section quiz activated.";
                LoadPanels();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Runs when the Save Final button is clicked.
        protected void btnSaveFinal_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedCourseId <= 0)
                {
                    throw new InvalidOperationException("Select a course first.");
                }

                int passing = 70;
                int.TryParse(txtFinalPassing.Text, out passing);

                Quiz existing = QuizDAL.GetFinalAssessmentByCourse(SelectedCourseId);
                if (existing == null)
                {
                    // GetFinalAssessmentByCourse only returns active rows.
                    // Check for an inactive final before creating a duplicate.
                    QuizBLL.CreateFinalAssessment(SelectedCourseId, txtFinalTitle.Text, txtFinalDescription.Text, passing);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "Final assessment created.";
                }
                else
                {
                    QuizBLL.UpdateFinalAssessment(existing.QuizId, txtFinalTitle.Text, txtFinalDescription.Text, passing);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "Final assessment updated.";
                }

                LoadPanels();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles bind sections.
        private void BindSections()
        {
            if (SelectedCourseId > 0)
            {
                ddlSection.DataSource = SectionBLL.GetAllSectionsByCourse(SelectedCourseId);
                ddlSection.DataTextField = "Title";
                ddlSection.DataValueField = "SectionId";
                ddlSection.DataBind();
            }
            else
            {
                ddlSection.Items.Clear();
            }
        }

        // Gets d panels.
        private void LoadPanels()
        {
            Quiz sectionQuiz = SelectedSectionId > 0 ? QuizBLL.GetSectionQuizAnyStatus(SelectedSectionId) : null;
            if (sectionQuiz != null)
            {
                litSectionQuiz.Text = "Current: " + Server.HtmlEncode(sectionQuiz.Title) + " (ID " + sectionQuiz.QuizId + ")";
                txtQuizTitle.Text = sectionQuiz.Title;
                txtQuizDescription.Text = sectionQuiz.Description;
                txtPassing.Text = sectionQuiz.PassingScore.ToString();
                lnkQuestions.NavigateUrl = "~/Admin/Questions.aspx?QuizId=" + sectionQuiz.QuizId;
            }
            else
            {
                litSectionQuiz.Text = "No quiz for this section yet.";
                lnkQuestions.NavigateUrl = "~/Admin/Questions.aspx";
            }

            Quiz final = SelectedCourseId > 0 ? QuizDAL.GetFinalAssessmentByCourse(SelectedCourseId) : null;
            if (final != null)
            {
                litFinal.Text = "Current: " + Server.HtmlEncode(final.Title) + " (ID " + final.QuizId + ")";
                txtFinalTitle.Text = final.Title;
                txtFinalDescription.Text = final.Description;
                txtFinalPassing.Text = final.PassingScore.ToString();
            }
            else
            {
                litFinal.Text = "No final assessment for this course yet.";
            }
        }
    }
}
