
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    public class Section
    {
        public int SectionId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
