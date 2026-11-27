
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    public class PDFResource
    {
        public int PDFResourceId { get; set; }
        public int SectionId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string FilePath { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
