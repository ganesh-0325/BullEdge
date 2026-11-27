
// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.
namespace BullEdge.Models
{
    public class DashboardStats
    {
        public int TotalLearners { get; set; }
        public int ActiveLearners { get; set; }
        public int InactiveLearners { get; set; }
        public int LearnersWithEnrollments { get; set; }
        public int LearnersWithCompletions { get; set; }
        public int TotalCourses { get; set; }
        public int PublishedCourses { get; set; }
        public int TotalEnrollments { get; set; }
        public int CompletedEnrollments { get; set; }
        public int InProgressEnrollments { get; set; }
        public int NotStartedEnrollments { get; set; }
        public int CertificatesIssued { get; set; }
        public int ActiveAdmins { get; set; }
    }
}
