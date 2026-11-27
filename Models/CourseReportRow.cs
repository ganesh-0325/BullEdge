
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    public class CourseReportRow
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string LevelName { get; set; }
        public string CategoryName { get; set; }
        public int Enrolled { get; set; }
        public int Completed { get; set; }
        public int InProgress { get; set; }
        public int NotStarted { get; set; }
        public int CompletionRate { get; set; }
    }
}
