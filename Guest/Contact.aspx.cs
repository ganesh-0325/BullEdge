using System;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Guest
{
    public partial class Contact : Page
    {
        private const int NameMaxLength = 100;
        private const int EmailMaxLength = 254;
        private const int SubjectMaxLength = 150;
        private const int MessageMinLength = 10;
        private const int MessageMaxLength = 2000;

        private static readonly string[] AllowedCategories =
        {
            "General Enquiry",
            "Course Question",
            "Account Support",
            "Technical Issue",
            "Feedback"
        };

        private static readonly Regex EmailPattern = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Contact";

            if (!IsPostBack)
            {
                LoadPageData();

                // Post/Redirect/Get: a fresh GET after sending shows the
                // success message, and refresh cannot resubmit the form.
                if (Request.QueryString["sent"] == "1")
                {
                    pnlSuccess.Visible = true;
                }
            }
        }

        // Gets d page data.
        private void LoadPageData()
        {
            pnlSuccess.Visible = false;
            pnlError.Visible = false;

            try
            {
                litContactEmail.Text = BullEdge.BLL.SettingsBLL.GetValue(
                    BullEdge.BLL.SettingsBLL.ContactEmail,
                    "support@bulledge.local");
            }
            catch
            {
            }
        }

        // Runs when the Send button is clicked.
        protected void btnSend_Click(object sender, EventArgs e)
        {
            pnlSuccess.Visible = false;
            pnlError.Visible = false;

            if (!ValidateContactForm())
            {
                return;
            }

            try
            {
                BullEdge.BLL.ContactMessageBLL.CreateMessage(
                    txtName.Text,
                    txtEmail.Text,
                    txtSubject.Text,
                    ddlCategory.SelectedValue,
                    txtMessage.Text);
            }
            catch (ArgumentException ex)
            {
                ShowErrorMessage(ex.Message);
                return;
            }
            catch (Exception)
            {
                // Generic message: never expose database details.
                ShowErrorMessage("Your message could not be sent. Please try again later.");
                return;
            }

            // No email delivery is claimed; no email service is configured.
            Response.Redirect("Contact.aspx?sent=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        // Makes sure contact form is valid.
        private bool ValidateContactForm()
        {
            // Request validation is disabled on this page so messages with
            // markup can be submitted for the XSS test; every place that
            // renders this input HTML-encodes it (see admin detail page).
            Page.Validate("ContactGroup");

            if (!Page.IsValid)
            {
                return false;
            }

            string name = txtName.Text == null ? string.Empty : txtName.Text.Trim();
            string email = txtEmail.Text == null ? string.Empty : txtEmail.Text.Trim();
            string subject = txtSubject.Text == null ? string.Empty : txtSubject.Text.Trim();
            string message = txtMessage.Text == null ? string.Empty : txtMessage.Text.Trim();
            string category = ddlCategory.SelectedValue;

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowErrorMessage("Please enter your name.");
                return false;
            }

            if (name.Length > NameMaxLength)
            {
                ShowErrorMessage("Please keep your name under 100 characters.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(email) || !EmailPattern.IsMatch(email))
            {
                ShowErrorMessage("Please enter a valid email address.");
                return false;
            }

            if (email.Length > EmailMaxLength)
            {
                ShowErrorMessage("Please enter a shorter email address.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(subject))
            {
                ShowErrorMessage("Please enter a subject.");
                return false;
            }

            if (subject.Length > SubjectMaxLength)
            {
                ShowErrorMessage("Please keep the subject under 150 characters.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                ShowErrorMessage("Please enter your message.");
                return false;
            }

            if (message.Length < MessageMinLength)
            {
                ShowErrorMessage("Please write a message of at least 10 characters.");
                return false;
            }

            if (message.Length > MessageMaxLength)
            {
                ShowErrorMessage("Please keep your message under 2000 characters.");
                return false;
            }

            if (Array.IndexOf(AllowedCategories, category) < 0)
            {
                ddlCategory.SelectedIndex = 0;
            }

            return true;
        }

        // Handles show success message.
        private void ShowSuccessMessage()
        {
            pnlSuccess.Visible = true;
        }

        // Handles show error message.
        private void ShowErrorMessage(string message)
        {
            lblError.Text = HttpUtility.HtmlEncode(message);
            pnlError.Visible = true;
        }

        // Deletes contact form.
        private void ClearContactForm()
        {
            txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtSubject.Text = string.Empty;
            txtMessage.Text = string.Empty;
            ddlCategory.SelectedIndex = 0;
        }
    }
}
