
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    /// <summary>
    /// Quiz option as shown to learners. Never contains IsCorrect.
    /// Correct answers stay server-side and are only used when grading.
    /// </summary>
    public class LearnerOption
    {
        public int OptionId { get; set; }
        public string OptionText { get; set; }
        public int DisplayOrder { get; set; }
    }
}
