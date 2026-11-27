using System;
using System.Text.RegularExpressions;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Contact form rules and message status workflow.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class ContactMessageBLL
    {
        private static readonly string[] AllowedCategories =
        {
            "General Enquiry",
            "Course Question",
            "Account Support",
            "Technical Issue",
            "Feedback"
        };

        private static readonly Regex EmailPattern = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        // Creates a new message.
        public static int CreateMessage(string fullName, string email, string subject, string category, string message)
        {
            string cleanName = fullName == null ? string.Empty : fullName.Trim();
            string cleanEmail = email == null ? string.Empty : email.Trim();
            string cleanSubject = subject == null ? string.Empty : subject.Trim();
            string cleanMessage = message == null ? string.Empty : message.Trim();
            string cleanCategory = category == null ? string.Empty : category.Trim();

            if (string.IsNullOrWhiteSpace(cleanName))
            {
                throw new ArgumentException("Please enter your name.");
            }

            if (cleanName.Length > 100)
            {
                throw new ArgumentException("Please keep your name under 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(cleanEmail) || !EmailPattern.IsMatch(cleanEmail))
            {
                throw new ArgumentException("Please enter a valid email address.");
            }

            if (string.IsNullOrWhiteSpace(cleanSubject))
            {
                throw new ArgumentException("Please enter a subject.");
            }

            if (cleanSubject.Length > 150)
            {
                throw new ArgumentException("Please keep the subject under 150 characters.");
            }

            if (string.IsNullOrWhiteSpace(cleanMessage))
            {
                throw new ArgumentException("Please enter your message.");
            }

            if (cleanMessage.Length < 10)
            {
                throw new ArgumentException("Please write a message of at least 10 characters.");
            }

            if (cleanMessage.Length > 2000)
            {
                throw new ArgumentException("Please keep your message under 2000 characters.");
            }

            if (Array.IndexOf(AllowedCategories, cleanCategory) < 0)
            {
                cleanCategory = AllowedCategories[0];
            }

            ContactMessage contactMessage = new ContactMessage();
            contactMessage.FullName = cleanName;
            contactMessage.Email = cleanEmail;
            contactMessage.Subject = cleanSubject;
            contactMessage.Category = cleanCategory;
            contactMessage.Message = cleanMessage;
            contactMessage.IsRead = false;

            return ContactMessageDAL.CreateMessage(contactMessage);
        }

        // Kept for existing callers.
        // Handles submit message.
        public static int SubmitMessage(string fullName, string email, string subject, string category, string message)
        {
            return CreateMessage(fullName, email, subject, category, message);
        }

        // Gets message by id.
        public static ContactMessage GetMessageById(int contactMessageId)
        {
            if (contactMessageId <= 0)
            {
                return null;
            }
            return ContactMessageDAL.GetMessageById(contactMessageId);
        }

        public static System.Collections.Generic.List<ContactMessage> SearchMessages(string keyword, string statusFilter)
        {
            string cleanKeyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim();
            if (cleanKeyword != null && cleanKeyword.Length > 100)
            {
                cleanKeyword = cleanKeyword.Substring(0, 100);
            }

            string status = null;
            if (statusFilter == "New" || statusFilter == "Read" || statusFilter == "Replied" || statusFilter == "Closed")
            {
                status = statusFilter;
            }

            return ContactMessageDAL.SearchMessages(cleanKeyword, status);
        }

        // Updates message status.
        public static void SetMessageStatus(int contactMessageId, string status)
        {
            if (ContactMessageDAL.GetMessageById(contactMessageId) == null)
            {
                throw new InvalidOperationException("Message not found.");
            }

            if (status != "New" && status != "Read" && status != "Replied" && status != "Closed")
            {
                throw new ArgumentException("Invalid message status.");
            }

            ContactMessageDAL.SetMessageStatus(contactMessageId, status);
        }
    }
}
