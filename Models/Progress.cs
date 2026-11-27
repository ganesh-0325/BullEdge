using System;

// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Models
{
    public class Progress
    {
        public int ProgressId { get; set; }
        public int EnrollmentId { get; set; }
        public int SectionId { get; set; }
        public bool VideoCompleted { get; set; }
        public bool PDFCompleted { get; set; }
        public bool QuizCompleted { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
