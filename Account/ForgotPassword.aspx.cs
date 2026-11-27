using System;
using System.Web.UI;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Account
{
    public partial class ForgotPassword : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Forgot Password";
        }

        // Runs when the Send button is clicked.
        protected void btnSend_Click(object sender, EventArgs e)
        {
            Page.Validate("ForgotGroup");
            if (!Page.IsValid)
            {
                return;
            }

            // Issues a single-use expiring token email when the address
            // belongs to an active account. The response is identical
            // either way, so addresses cannot be enumerated. Delivery uses
            // the configured SMTP server, or the local mail drop folder.
            string resetBase = Request.Url.GetLeftPart(UriPartial.Authority)
                + ResolveUrl("~/Account/ResetPassword.aspx?token=");
            BullEdge.BLL.PasswordResetBLL.RequestReset(txtEmail.Text, resetBase);

            pnlForm.Visible = false;
            pnlSent.Visible = true;
        }
    }
}
