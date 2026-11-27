using System;

// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Models
{
    public class Certificate
    {
        public int CertificateId { get; set; }
        public int EnrollmentId { get; set; }
        public string CertificateCode { get; set; }
        public DateTime IssuedAt { get; set; }
    }
}
