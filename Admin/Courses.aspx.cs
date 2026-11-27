using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class Courses : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Manage Courses";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        // Handles gv courses_ row command.
        protected void gvCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "TogglePublish" && e.CommandName != "ToggleActive")
            {
                return;
            }

            try
            {
                int id = Convert.ToInt32(e.CommandArgument);
                var course = CourseBLL.GetCourseForAdmin(id);
                if (course == null)
                {
                    throw new InvalidOperationException("Course not found.");
                }

                if (e.CommandName == "TogglePublish")
                {
                    if (course.IsPublished)
                    {
                        CourseBLL.UnpublishCourse(id);
                        lblMessage.CssClass = "form-success";
                        lblMessage.Text = "Course unpublished. Learners can no longer see it.";
                    }
                    else
                    {
                        CourseBLL.PublishCourse(id);
                        lblMessage.CssClass = "form-success";
                        lblMessage.Text = "Course published.";
                    }
                }
                else
                {
                    CourseBLL.SetCourseActiveStatus(id, !course.IsActive);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = course.IsActive ? "Course deactivated." : "Course activated.";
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
            gvCourses.DataSource = CourseBLL.GetAllCourses();
            gvCourses.DataBind();
        }
    }
}
