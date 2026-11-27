using System;

// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Models
{
    public class EnrollmentAdminRow
    {
        public int EnrollmentId { get; set; }
        public int UserId { get; set; }
        public string LearnerName { get; set; }
        public string LearnerEmail { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; }
        public DateTime EnrolledAt { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int ProgressPercent { get; set; }
        public int CompletedSections { get; set; }
        public int TotalSections { get; set; }
        public string Status { get; set; }
    }
}
