using System;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Account
{
    public partial class Register : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Register";

            if (!IsPostBack && AuthHelper.IsLoggedIn())
            {
                Response.Redirect("~/Default.aspx", true);
            }
        }

        // Runs when the Register button is clicked.
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;

            Page.Validate("RegisterGroup");
            if (!Page.IsValid)
            {
                return;
            }

            string fullName = txtFullName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (password != confirmPassword)
            {
                ShowRegisterError("Passwords do not match.");
                return;
            }

            try
            {
                // Flow: validate -> duplicate check -> hash -> Learner role -> DAL -> SQL.
                // The role is assigned inside UserBLL; the page never submits one.
                UserBLL.RegisterLearner(fullName, email, password);
                pnlForm.Visible = false;
                pnlSuccess.Visible = true;
            }
            catch (ArgumentException ex)
            {
                ShowRegisterError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowRegisterError(ex.Message);
            }
            catch (Exception)
            {
                ShowRegisterError("Something went wrong. Please try again.");
            }
        }

        // Handles show register error.
        private void ShowRegisterError(string message)
        {
            lblError.Text = message;
            pnlError.Visible = true;
        }
    }
}
