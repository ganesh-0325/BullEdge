
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    /// <summary>
    /// Platform-wide progress totals for one learner, computed server-side
    /// from enrollment and section records. Display only.
    /// </summary>
    public class LearnerProgressSummary
    {
        public int EnrolledCount { get; set; }
        public int InProgressCount { get; set; }
        public int CompletedCount { get; set; }
        public int NotStartedCount { get; set; }
        public int OverallPercent { get; set; }
    }
}
