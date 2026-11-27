using System;
using System.Web.UI;

// BullEdge: Reusable page piece (shown on many pages).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Controls
{
    public partial class Footer : UserControl
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            // Footer shows the configured copyright text; the static
            // default stays if settings are unavailable.
            try
            {
                string copyright = BullEdge.BLL.SettingsBLL.GetValue(
                    BullEdge.BLL.SettingsBLL.FooterCopyright,
                    "© 2026 BullEdge. All rights reserved.");
                litCopyright.Text = copyright;
            }
            catch
            {
            }
        }
    }
}
