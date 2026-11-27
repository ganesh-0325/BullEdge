using System;
using System.Web.UI;
using BullEdge.Helpers;

// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge
{
    public partial class AccessDenied : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Access Denied";

            // Role-aware return destination from the server-side session only.
            if (AuthHelper.IsLearner())
            {
                hypReturn.NavigateUrl = "~/Learner/Dashboard.aspx";
                hypReturn.Text = "Return to Dashboard";
            }
            else if (AuthHelper.IsAdmin())
            {
                hypReturn.NavigateUrl = "~/Admin/Dashboard.aspx";
                hypReturn.Text = "Return to Dashboard";
            }
            else
            {
                hypReturn.NavigateUrl = "~/Account/Login.aspx";
                hypReturn.Text = "Go to Login";
            }
        }
    }
}
