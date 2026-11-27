using System;
using System.Web;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Account
{
    public partial class Login : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Login";

            if (!IsPostBack && AuthHelper.IsLoggedIn())
            {
                RedirectToDashboard(SessionHelper.RoleName);
            }
        }

        // Runs when the Login button is clicked.
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;

            Page.Validate("LoginGroup");
            if (!Page.IsValid)
            {
                return;
            }

            string email = txtEmail.Text == null ? string.Empty : txtEmail.Text.Trim();
            string password = txtPassword.Text;

            try
            {
                // Never touches the database directly; never reveals which part failed.
                User user = UserBLL.Authenticate(email, password);
                if (user == null)
                {
                    ShowLoginError();
                    return;
                }

                string roleName = UserDAL.GetRoleName(user.RoleId);
                SessionHelper.SetUser(user.UserId, user.RoleId, user.FullName, user.Email, roleName);
                RedirectAfterLogin(roleName);
            }
            catch (Exception)
            {
                ShowLoginError();
            }
        }

        // Handles show login error.
        private void ShowLoginError()
        {
            lblError.Text = "Invalid email or password.";
            pnlError.Visible = true;
        }

        // Handles redirect after login.
        private void RedirectAfterLogin(string roleName)
        {
            string returnUrl = Request.QueryString["ReturnUrl"];
            if (IsLocalUrl(returnUrl))
            {
                Response.Redirect(returnUrl, true);
                return;
            }
            RedirectToDashboard(roleName);
        }

        // Handles redirect to dashboard.
        private void RedirectToDashboard(string roleName)
        {
            if (roleName == AuthHelper.AdminRole)
            {
                Response.Redirect("~/Admin/Dashboard.aspx", true);
            }
            else
            {
                Response.Redirect("~/Learner/Dashboard.aspx", true);
            }
        }

        // Checks is local url (yes/no answer).
        private static bool IsLocalUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            string cleanUrl = url.Trim();
            return cleanUrl.StartsWith("/", StringComparison.Ordinal)
                && !cleanUrl.StartsWith("//", StringComparison.Ordinal)
                && !cleanUrl.StartsWith("/\\", StringComparison.Ordinal)
                && cleanUrl.IndexOf(':') < 0;
        }
    }
}
