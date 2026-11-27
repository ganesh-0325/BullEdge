
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    public class Option
    {
        public int OptionId { get; set; }
        public int QuestionId { get; set; }
        public string OptionText { get; set; }
        public bool IsCorrect { get; set; }
        public int DisplayOrder { get; set; }
    }
}
