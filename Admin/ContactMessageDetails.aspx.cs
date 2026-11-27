using System;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class ContactMessageDetails : Page
    {
        private int MessageId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["messageId"], out id))
                {
                    return id;
                }
                return 0;
            }
        }

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Contact Message";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                LoadMessage();
            }
        }

        // Runs when the Read button is clicked.
        protected void btnRead_Click(object sender, EventArgs e)
        {
            SetStatus("Read", "Message marked as read.");
        }

        // Runs when the Replied button is clicked.
        protected void btnReplied_Click(object sender, EventArgs e)
        {
            SetStatus("Replied", "Message marked as replied.");
        }

        // Runs when the Close button is clicked.
        protected void btnClose_Click(object sender, EventArgs e)
        {
            SetStatus("Closed", "Message closed.");
        }

        // Updates status.
        private void SetStatus(string status, string confirmation)
        {
            try
            {
                ContactMessageBLL.SetMessageStatus(MessageId, status);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = confirmation;
                LoadMessage();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Gets d message.
        private void LoadMessage()
        {
            ContactMessage message = ContactMessageBLL.GetMessageById(MessageId);
            if (message == null)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = "Message not found.";
                return;
            }

            pnlDetails.Visible = true;
            litFrom.Text = message.FullName;
            litEmail.Text = message.Email;
            litSubject.Text = message.Subject;
            litCategory.Text = string.IsNullOrWhiteSpace(message.Category) ? "-" : message.Category;
            litSubmitted.Text = message.CreatedAt.ToString("MMMM d, yyyy");
            litBody.Text = message.Message;

            if (message.Status == "New")
            {
                litStatus.Text = "<span class='badge badge-green'>New</span>";
            }
            else if (message.Status == "Replied")
            {
                litStatus.Text = "<span class='badge badge-blue'>Replied</span>";
            }
            else if (message.Status == "Closed")
            {
                litStatus.Text = "<span class='badge badge-gray'>Closed</span>";
            }
            else
            {
                litStatus.Text = "<span class='badge badge-gold'>Read</span>";
            }
        }
    }
}
