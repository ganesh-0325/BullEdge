using System;
using System.Web.UI;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Guest
{
    public partial class About : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | About";

            if (!IsPostBack)
            {
                LoadPageData();
            }
        }

        // Gets d page data.
        private void LoadPageData()
        {
            // Static educational content; nothing to load yet.
        }
    }
}
