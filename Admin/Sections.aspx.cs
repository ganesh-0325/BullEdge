using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class Sections : Page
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

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Manage Sections";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                ddlCourse.DataSource = CourseBLL.GetAllCourses();
                ddlCourse.DataTextField = "Title";
                ddlCourse.DataValueField = "CourseId";
                ddlCourse.DataBind();

                int preselect;
                if (int.TryParse(Request.QueryString["CourseId"], out preselect))
                {
                    ListItem item = ddlCourse.Items.FindByValue(preselect.ToString());
                    if (item != null)
                    {
                        ddlCourse.ClearSelection();
                        item.Selected = true;
                    }
                }

                BindGrid();
            }
        }

        // Handles ddl course_ selected index changed.
        protected void ddlCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        // Runs when the Add button is clicked.
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedCourseId <= 0)
                {
                    throw new InvalidOperationException("Select a course first.");
                }

                SectionBLL.CreateSection(SelectedCourseId, txtTitle.Text, txtDescription.Text);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Section added.";
                txtTitle.Text = string.Empty;
                txtDescription.Text = string.Empty;
                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles gv sections_ row command.
        protected void gvSections_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int sectionId = Convert.ToInt32(e.CommandArgument);
                var section = SectionBLL.GetSectionById(sectionId);
                if (section == null || section.CourseId != SelectedCourseId)
                {
                    throw new InvalidOperationException("Section does not belong to the selected course.");
                }

                if (e.CommandName == "ToggleActive")
                {
                    SectionBLL.SetSectionActiveStatus(sectionId, !section.IsActive);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = section.IsActive ? "Section deactivated." : "Section activated.";
                }
                else if (e.CommandName == "DeleteSection")
                {
                    SectionBLL.DeleteSection(sectionId);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "Section deleted.";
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

        // Handles bind grid.
        private void BindGrid()
        {
            if (SelectedCourseId > 0)
            {
                gvSections.DataSource = SectionBLL.GetAllSectionsByCourse(SelectedCourseId);
            }
            else
            {
                gvSections.DataSource = null;
            }
            gvSections.DataBind();
        }
    }
}
