using System;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class SectionEdit : Page
    {
        private int SectionId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["SectionId"], out id))
                {
                    return id;
                }
                return 0;
            }
        }

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Edit Section";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                LoadSection();
            }
        }

        // Runs when the Save button is clicked.
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int order = 0;
                int.TryParse(txtOrder.Text, out order);
                SectionBLL.UpdateSection(SectionId, txtTitle.Text, txtDescription.Text, order);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Section saved.";
                LoadSection();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Gets d section.
        private void LoadSection()
        {
            var section = SectionBLL.GetSectionById(SectionId);
            if (section == null)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = "Section not found.";
                return;
            }

            var course = CourseBLL.GetCourseForAdmin(section.CourseId);
            litCourse.Text = course != null ? "Course: " + Server.HtmlEncode(course.Title) : string.Empty;

            txtTitle.Text = section.Title;
            txtDescription.Text = section.Description;
            txtOrder.Text = section.DisplayOrder.ToString();

            lnkVideos.NavigateUrl = "~/Admin/Videos.aspx?SectionId=" + section.SectionId;
            lnkPdfs.NavigateUrl = "~/Admin/PDFResources.aspx?SectionId=" + section.SectionId;
            lnkQuiz.NavigateUrl = "~/Admin/Quizzes.aspx?SectionId=" + section.SectionId;
        }
    }
}
