using System;
using System.Collections.Generic;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class UserDetails : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | User Details";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                LoadUser();
            }
        }

        // Gets d user.
        private void LoadUser()
        {
            int userId;
            if (!int.TryParse(Request.QueryString["userId"], out userId) || userId <= 0)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = "User not found.";
                return;
            }

            User user = UserBLL.GetUserById(userId);
            if (user == null)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = "User not found.";
                return;
            }

            pnlDetails.Visible = true;
            litName.Text = user.FullName;
            litEmail.Text = user.Email;
            litRegistered.Text = user.CreatedAt.ToString("MMMM d, yyyy");

            string roleName = UserDAL.GetRoleName(user.RoleId);
            litRole.Text = string.IsNullOrWhiteSpace(roleName) ? "Unknown" : roleName;

            if (user.IsActive)
            {
                litStatus.Text = "<span class='badge badge-green'>Active</span>";
            }
            else
            {
                litStatus.Text = "<span class='badge badge-gray'>Inactive</span>";
            }

            if (roleName != AuthHelper.LearnerRole)
            {
                return;
            }

            pnlLearning.Visible = true;

            List<EnrollmentAdminRow> mine = EnrollmentBLL.GetUserEnrollmentRows(userId);
            int completed = 0;
            int inProgress = 0;
            foreach (EnrollmentAdminRow row in mine)
            {
                if (row.Status == "Completed")
                {
                    completed++;
                }
                else if (row.Status == "In Progress")
                {
                    inProgress++;
                }
            }

            litEnrolled.Text = mine.Count.ToString();
            litCompleted.Text = completed.ToString();
            litInProgress.Text = inProgress.ToString();

            gvEnrollments.DataSource = mine;
            gvEnrollments.DataBind();
        }
    }
}
