
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    public class AssessmentReportRow
    {
        public int QuizId { get; set; }
        public string Title { get; set; }
        public string CourseTitle { get; set; }
        public bool IsFinal { get; set; }
        public int Attempts { get; set; }
        public int Passed { get; set; }
        public int Failed { get; set; }
        public int PassRate { get; set; }
    }
}
