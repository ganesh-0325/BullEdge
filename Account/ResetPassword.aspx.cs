using System;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Account
{
    public partial class ResetPassword : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Set a New Password";

            if (!IsPostBack)
            {
                // The token arrives by query string only because a proper
                // single-use expiring token system now backs this page.
                // Invalid or spent tokens never reveal the form.
                string token = Request.QueryString["token"];
                if (PasswordResetBLL.ValidateToken(token) == null)
                {
                    pnlForm.Visible = false;
                    pnlError.Visible = true;
                    lblError.Text = "This reset link is invalid or has expired. Please request a new one.";
                }
            }
        }

        // Runs when the Reset button is clicked.
        protected void btnReset_Click(object sender, EventArgs e)
        {
            // Re-validate on postback: the token could have expired or been
            // consumed between loading the form and submitting it.
            string token = Request.QueryString["token"];
            if (PasswordResetBLL.ValidateToken(token) == null)
            {
                pnlForm.Visible = false;
                pnlError.Visible = true;
                lblError.Text = "This reset link is invalid or has expired. Please request a new one.";
                return;
            }

            try
            {
                PasswordResetBLL.ResetPassword(token, txtNew.Text, txtConfirm.Text);
                pnlForm.Visible = false;
                pnlError.Visible = false;
                pnlSuccess.Visible = true;
            }
            catch (ArgumentException ex)
            {
                pnlError.Visible = true;
                lblError.Text = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                pnlForm.Visible = false;
                pnlError.Visible = true;
                lblError.Text = ex.Message;
            }
            catch (Exception)
            {
                pnlError.Visible = true;
                lblError.Text = "Your password could not be updated. Please try again later.";
            }
        }
    }
}
