using System;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class Enrollments : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Manage Enrollments";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                ddlCourse.DataSource = CourseBLL.GetAllCourses();
                ddlCourse.DataTextField = "Title";
                ddlCourse.DataValueField = "CourseId";
                ddlCourse.DataBind();
                ddlCourse.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All courses", "0"));

                ddlNewCourse.DataSource = CourseBLL.GetAllCourses();
                ddlNewCourse.DataTextField = "Title";
                ddlNewCourse.DataValueField = "CourseId";
                ddlNewCourse.DataBind();

                BindGrid();
            }
        }

        // Gets status badge.
        protected string GetStatusBadge(object status)
        {
            string value = status == null ? string.Empty : status.ToString();
            if (value == "Completed")
            {
                return "<span class='badge badge-green'>Completed</span>";
            }
            if (value == "In Progress")
            {
                return "<span class='badge badge-blue'>In Progress</span>";
            }
            return "<span class='badge badge-gray'>Not Started</span>";
        }

        // Runs when the Search button is clicked.
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        // Runs when the Clear button is clicked.
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlCourse.ClearSelection();
            ddlStatus.ClearSelection();
            BindGrid();
        }

        // Runs when the Enroll button is clicked.
        protected void btnEnroll_Click(object sender, EventArgs e)
        {
            try
            {
                int courseId = Convert.ToInt32(ddlNewCourse.SelectedValue);
                EnrollmentBLL.EnrollLearnerByAdmin(txtLearnerEmail.Text, courseId);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Learner enrolled successfully.";
                txtLearnerEmail.Text = string.Empty;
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
            int courseId = 0;
            int.TryParse(ddlCourse.SelectedValue, out courseId);
            gvEnrollments.DataSource = EnrollmentBLL.GetEnrollmentRows(txtSearch.Text, courseId, ddlStatus.SelectedValue);
            gvEnrollments.DataBind();
        }
    }
}
