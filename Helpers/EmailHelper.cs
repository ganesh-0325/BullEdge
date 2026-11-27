using System;
using System.IO;
using System.Net.Mail;
using System.Web;

// BullEdge: Sends password-reset emails (real SMTP or local pickup folder).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Helpers
{
    // Outbound mail for account recovery. Delivery honors Web.config
    // <system.net><mailSettings> when an administrator configures a real
    // SMTP server; otherwise mail is written to App_Data/MailDrop so the
    // flow stays fully working (and testable) without inventing delivery.
    public static class EmailHelper
    {
        // Handles send password reset.
        public static void SendPasswordReset(string toEmail, string resetUrl)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                throw new ArgumentException("Recipient email is required.");
            }

            string from = "support@bulledge.local";
            try
            {
                string configured = BLL.SettingsBLL.GetValue(BLL.SettingsBLL.ContactEmail, from);
                if (!string.IsNullOrWhiteSpace(configured))
                {
                    from = configured;
                }
            }
            catch
            {
            }

            MailMessage message = new MailMessage();
            try
            {
                message.From = new MailAddress(from, "BullEdge");
                message.To.Add(new MailAddress(toEmail));
                message.Subject = "BullEdge password reset";
                message.IsBodyHtml = false;
                message.Body =
                    "You requested a password reset for your BullEdge account." + Environment.NewLine +
                    Environment.NewLine +
                    "Use the link below within 1 hour. It can be used only once." + Environment.NewLine +
                    resetUrl + Environment.NewLine +
                    Environment.NewLine +
                    "If you did not request this, you can ignore this email.";

                SmtpClient client = new SmtpClient();
                try
                {
                    // Default dev behavior: drop .eml files locally instead
                    // of requiring a live SMTP server. A real server takes
                    // over as soon as Web.config defines one.
                    if (client.DeliveryMethod == SmtpDeliveryMethod.Network
                        && string.IsNullOrWhiteSpace(client.Host))
                    {
                        string drop = HttpContext.Current.Server.MapPath("~/App_Data/MailDrop/");
                        if (!Directory.Exists(drop))
                        {
                            Directory.CreateDirectory(drop);
                        }
                        client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                        client.PickupDirectoryLocation = drop;
                    }
                    client.Send(message);
                }
                finally
                {
                    client.Dispose();
                }
            }
            finally
            {
                message.Dispose();
            }
        }
    }
}
