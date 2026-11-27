using System;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Controls;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Learner
{
    public partial class Settings : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Settings";

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        // Loads the user's profile data.
        private void LoadProfile()
        {
            int userId = SessionHelper.CurrentUserId.Value;
            User user = UserBLL.GetUserById(userId);
            if (user == null)
            {
                AuthHelper.Logout();
                return;
            }

            txtName.Text = user.FullName;
            txtEmail.Text = user.Email;

            string roleName = UserDAL.GetRoleName(user.RoleId);
            litRole.Text = string.IsNullOrWhiteSpace(roleName) ? "Learner" : roleName;
            litSince.Text = user.CreatedAt.ToString("MMMM yyyy");
        }

        // Runs when the Save Profile button is clicked.
        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = SessionHelper.CurrentUserId.Value;
                UserBLL.UpdateAccountProfile(userId, txtName.Text, txtEmail.Text);

                User updated = UserBLL.GetUserById(userId);
                SessionHelper.FullName = updated.FullName;
                SessionHelper.Email = updated.Email;

                // Update the navbar's user name literal immediately so it renders
                // with the new name on this same postback (navbar Page_Load already ran).
                UpdateNavbarUserName(updated.FullName);

                ShowSuccess("Profile updated successfully.");
                LoadProfile();
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (Exception)
            {
                ShowError("Your profile could not be updated. Please try again later.");
            }
        }

        // Updates the navbar's user name display to reflect the new name
        // on the current postback without requiring a second click.
        private void UpdateNavbarUserName(string fullName)
        {
            var navbar = this.Master.FindControl("Navbar1") as Navbar;
            if (navbar != null)
            {
                navbar.UpdateUserName(fullName);
            }
        }

        // Runs when the Change button is clicked.
        protected void btnChange_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = SessionHelper.CurrentUserId.Value;
                UserBLL.ChangePasswordWithVerification(userId, txtCurrent.Text, txtNew.Text, txtConfirm.Text);

                txtCurrent.Text = string.Empty;
                txtNew.Text = string.Empty;
                txtConfirm.Text = string.Empty;
                ShowSuccess("Your password has been changed successfully.");
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (Exception)
            {
                ShowError("Your password could not be changed. Please try again later.");
            }
        }

        private void ShowSuccess(string message)
        {
            lblSuccess.Text = message;
            pnlSuccess.Visible = true;
            pnlError.Visible = false;
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            pnlError.Visible = true;
            pnlSuccess.Visible = false;
        }
    }
}
