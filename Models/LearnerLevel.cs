
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    public class LearnerLevel
    {
        public int LearnerLevelId { get; set; }
        public string LevelName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
