using System;
using System.Web.UI;
using BullEdge.Helpers;

// BullEdge: Shared page shell (menu + footer + styles).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge
{
    public partial class LearnerMaster : MasterPage
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            // Consistent protection layer for every page using this MasterPage.
            // Individual protected pages still enforce authorization themselves.
            AuthHelper.RequireLearner();
            AuthHelper.NoCache();
        }
    }
}
