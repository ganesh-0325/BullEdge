using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for contact message (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class ContactMessageDAL
    {
        private const string MessageColumns = "ContactMessageId, FullName, Email, Subject, Category, Message, IsRead, Status, CreatedAt";

        // Builds message.
        private static ContactMessage MapMessage(SqlDataReader reader)
        {
            ContactMessage message = new ContactMessage();
            message.ContactMessageId = DbHelper.GetInt32(reader, "ContactMessageId");
            message.FullName = DbHelper.GetString(reader, "FullName");
            message.Email = DbHelper.GetString(reader, "Email");
            message.Subject = DbHelper.GetString(reader, "Subject");
            message.Category = DbHelper.GetString(reader, "Category");
            message.Message = DbHelper.GetString(reader, "Message");
            message.IsRead = DbHelper.GetBoolean(reader, "IsRead");
            message.Status = DbHelper.GetString(reader, "Status");
            if (string.IsNullOrWhiteSpace(message.Status))
            {
                message.Status = message.IsRead ? "Read" : "New";
            }
            message.CreatedAt = DbHelper.GetDateTime(reader, "CreatedAt");
            return message;
        }

        // Creates a new message.
        public static int CreateMessage(ContactMessage message)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO ContactMessages (FullName, Email, Subject, Category, Message, IsRead, Status, CreatedAt) " +
                "VALUES (@FullName, @Email, @Subject, @Category, @Message, 0, 'New', GETUTCDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@FullName", message.FullName),
                DbHelper.MakeParam("@Email", message.Email),
                DbHelper.MakeParam("@Subject", message.Subject),
                DbHelper.MakeParam("@Category", (object)message.Category),
                DbHelper.MakeParam("@Message", message.Message));
            return System.Convert.ToInt32(result);
        }

        // Kept for existing callers.
        // Creates a new insert.
        public static int Insert(ContactMessage message)
        {
            return CreateMessage(message);
        }

        // Gets message by id.
        public static ContactMessage GetMessageById(int contactMessageId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + MessageColumns + " FROM ContactMessages WHERE ContactMessageId = @ContactMessageId",
                DbHelper.MakeParam("@ContactMessageId", contactMessageId)))
            {
                if (reader.Read())
                {
                    return MapMessage(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets one row by its ID.
        public static ContactMessage GetById(int contactMessageId)
        {
            return GetMessageById(contactMessageId);
        }

        // Gets messages.
        public static List<ContactMessage> GetMessages()
        {
            List<ContactMessage> messages = new List<ContactMessage>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + MessageColumns + " FROM ContactMessages ORDER BY CreatedAt DESC"))
            {
                while (reader.Read())
                {
                    messages.Add(MapMessage(reader));
                }
            }
            return messages;
        }

        // Kept for existing callers.
        // Gets all.
        public static List<ContactMessage> GetAll()
        {
            return GetMessages();
        }

        // Updates message status.
        public static void UpdateMessageStatus(int contactMessageId, bool isRead)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE ContactMessages SET IsRead = @IsRead, Status = CASE WHEN @IsRead = 1 AND Status = 'New' THEN 'Read' WHEN @IsRead = 0 THEN 'New' ELSE Status END WHERE ContactMessageId = @ContactMessageId",
                DbHelper.MakeParam("@IsRead", isRead),
                DbHelper.MakeParam("@ContactMessageId", contactMessageId));
        }

        // Handles search messages.
        public static List<ContactMessage> SearchMessages(string keyword, string status)
        {
            List<ContactMessage> messages = new List<ContactMessage>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + MessageColumns + " FROM ContactMessages " +
                "WHERE (@Keyword IS NULL OR FullName LIKE '%' + @Keyword + '%' OR Email LIKE '%' + @Keyword + '%' OR Subject LIKE '%' + @Keyword + '%') " +
                "AND (@Status IS NULL OR Status = @Status) " +
                "ORDER BY CreatedAt DESC",
                DbHelper.MakeParam("@Keyword", (object)keyword),
                DbHelper.MakeParam("@Status", (object)status)))
            {
                while (reader.Read())
                {
                    messages.Add(MapMessage(reader));
                }
            }
            return messages;
        }

        // Updates message status.
        public static void SetMessageStatus(int contactMessageId, string status)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE ContactMessages SET Status = @Status, IsRead = CASE WHEN @Status = 'New' THEN 0 ELSE 1 END WHERE ContactMessageId = @ContactMessageId",
                DbHelper.MakeParam("@Status", status),
                DbHelper.MakeParam("@ContactMessageId", contactMessageId));
        }
    }
}
