using System;
using System.Web.UI;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Account
{
    public partial class Logout : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Logout";

            // Works for learners and admins; harmless for guests.
            // Clears session values, abandons the session, redirects home.
            AuthHelper.Logout();
        }
    }
}
