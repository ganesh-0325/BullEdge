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
    public partial class Users : Page
    {
        private Dictionary<int, string> roleNames;

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Manage Users";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        // Gets role name.
        protected string GetRoleName(object roleId)
        {
            if (roleNames == null)
            {
                roleNames = new Dictionary<int, string>();
                foreach (Role role in UserDAL.GetAllRoles())
                {
                    roleNames[role.RoleId] = role.RoleName;
                }
            }

            int id = Convert.ToInt32(roleId);
            string name;
            if (roleNames.TryGetValue(id, out name))
            {
                return name;
            }
            return "Unknown";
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
            ddlRole.ClearSelection();
            ddlStatus.ClearSelection();
            BindGrid();
        }

        // Handles gv users_ row command.
        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ToggleStatus")
            {
                return;
            }

            try
            {
                int userId = Convert.ToInt32(e.CommandArgument);
                User user = UserBLL.GetUserById(userId);
                if (user == null)
                {
                    throw new InvalidOperationException("User not found.");
                }

                if (user.IsActive)
                {
                    ViewState["DeactivateUserId"] = userId;
                    litConfirmText.Text = user.FullName + " (" + user.Email + ")";
                    pnlConfirm.Visible = true;
                }
                else
                {
                    UserBLL.ActivateUser(userId);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "Learner account activated.";
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Runs when the Confirm Deactivate button is clicked.
        protected void btnConfirmDeactivate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["DeactivateUserId"] == null)
                {
                    throw new InvalidOperationException("No account selected.");
                }

                int userId = (int)ViewState["DeactivateUserId"];
                UserBLL.DeactivateUser(userId);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Learner account deactivated.";
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }

            ViewState["DeactivateUserId"] = null;
            pnlConfirm.Visible = false;
            BindGrid();
        }

        // Runs when the Cancel Deactivate button is clicked.
        protected void btnCancelDeactivate_Click(object sender, EventArgs e)
        {
            ViewState["DeactivateUserId"] = null;
            pnlConfirm.Visible = false;
        }

        // Handles bind grid.
        private void BindGrid()
        {
            gvUsers.DataSource = UserBLL.SearchUsers(txtSearch.Text, ddlRole.SelectedValue, ddlStatus.SelectedValue);
            gvUsers.DataBind();
        }
    }
}
