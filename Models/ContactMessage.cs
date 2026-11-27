using System;

// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Models
{
    public class ContactMessage
    {
        public int ContactMessageId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Category { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
