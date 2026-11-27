using System;

// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Models
{
    public class QuizResult
    {
        public int QuizResultId { get; set; }
        public int EnrollmentId { get; set; }
        public int QuizId { get; set; }
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public bool IsPassed { get; set; }
        public DateTime AttemptedAt { get; set; }
    }
}
