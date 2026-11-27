using System;
using System.Web.UI;
using BullEdge.Helpers;

// BullEdge: Reusable page piece (shown on many pages).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Controls
{
    public partial class Navbar : UserControl
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            bool loggedIn = AuthHelper.IsLoggedIn();
            bool isLearner = AuthHelper.IsLearner();
            bool isAdmin = AuthHelper.IsAdmin();

            phGuest.Visible = !loggedIn;
            phLearner.Visible = isLearner;
            phAdmin.Visible = isAdmin;

            // Set navbar CSS class based on user state
            if (isLearner)
            {
                navBar.Attributes["class"] = "navbar";
                litUserName.Text = SessionHelper.FullName == null ? string.Empty : SessionHelper.FullName;
                navbarBrand.HRef = ResolveUrl("~/Learner/Dashboard.aspx");
            }
            else if (isAdmin)
            {
                navBar.Attributes["class"] = "navbar admin-navbar";
                navbarBrand.HRef = ResolveUrl("~/Admin/Dashboard.aspx");
            }
            else
            {
                navBar.Attributes["class"] = "navbar";
                navbarBrand.HRef = ResolveUrl("~/Default.aspx");
            }
        }

        // Updates the displayed learner name immediately (e.g., after profile save).
        // Call this after updating SessionHelper.FullName to avoid stale display on the same postback.
        public void UpdateUserName(string fullName)
        {
            litUserName.Text = fullName ?? string.Empty;
        }
    }
}