using System;
using System.Collections.Generic;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class Settings : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | System Settings";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                LoadSettings();
            }
        }

        // Runs when the Save button is clicked.
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SettingsBLL.SaveSettings(
                    txtPlatformName.Text,
                    txtTagline.Text,
                    txtEmail.Text,
                    txtPhone.Text,
                    txtAddress.Text,
                    txtFooter.Text);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Settings updated successfully.";
            }
            catch (ArgumentException ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
            catch (Exception)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = "Settings could not be saved. Please try again later.";
            }
        }

        // Gets d settings.
        private void LoadSettings()
        {
            try
            {
                Dictionary<string, string> values = SettingsBLL.GetSettings();
                txtPlatformName.Text = Get(values, SettingsBLL.PlatformName);
                txtTagline.Text = Get(values, SettingsBLL.PlatformTagline);
                txtEmail.Text = Get(values, SettingsBLL.ContactEmail);
                txtPhone.Text = Get(values, SettingsBLL.ContactPhone);
                txtAddress.Text = Get(values, SettingsBLL.ContactAddress);
                txtFooter.Text = Get(values, SettingsBLL.FooterCopyright);
            }
            catch (Exception)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = "Settings are temporarily unavailable.";
            }
        }

        // Gets data.
        private string Get(Dictionary<string, string> values, string key)
        {
            string value;
            if (values.TryGetValue(key, out value) && value != null)
            {
                return value;
            }
            return string.Empty;
        }
    }
}
