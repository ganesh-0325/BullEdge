
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    public class Video
    {
        public int VideoId { get; set; }
        public int SectionId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string VideoUrl { get; set; }
        public int? DurationMinutes { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
