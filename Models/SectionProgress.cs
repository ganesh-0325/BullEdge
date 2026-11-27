
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    /// <summary>
    /// Per-section learning state for one learner, computed server-side
    /// from enrollment, progress rows, resources and quiz results.
    /// Drives lesson gating, status display and completion.
    /// </summary>
    public class SectionProgress
    {
        public int EnrollmentId { get; set; }
        public int SectionId { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsUnlocked { get; set; }
        public bool VideoRequired { get; set; }
        public bool VideoDone { get; set; }
        public bool PdfRequired { get; set; }
        public bool PdfDone { get; set; }
        public bool QuizRequired { get; set; }
        public bool QuizPassed { get; set; }
        public bool CanComplete { get; set; }
    }
}
