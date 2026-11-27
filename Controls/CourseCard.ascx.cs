using System;
using System.Web.UI;

// BullEdge: Reusable page piece (shown on many pages).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Controls
{
    public partial class CourseCard : UserControl
    {
        public string CourseTitle { get; set; }
        public string CourseDescription { get; set; }
        public string CourseLevel { get; set; }
        public string CourseDuration { get; set; }
        public string ImageUrl { get; set; }
        public string ViewUrl { get; set; }

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}
