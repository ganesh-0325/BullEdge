using System;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for password reset (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class PasswordResetDAL
    {
        // Creates a new reset.
        public static int CreateReset(int userId, string tokenHash, DateTime expiresAt)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO PasswordResets (UserId, TokenHash, ExpiresAt, UsedAt, CreatedAt) " +
                "VALUES (@UserId, @TokenHash, @ExpiresAt, NULL, GETUTCDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@UserId", userId),
                DbHelper.MakeParam("@TokenHash", tokenHash),
                DbHelper.MakeParam("@ExpiresAt", expiresAt));
            return System.Convert.ToInt32(result);
        }

        // Gets by token hash.
        public static PasswordReset GetByTokenHash(string tokenHash)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT ResetId, UserId, TokenHash, ExpiresAt, UsedAt, CreatedAt FROM PasswordResets WHERE TokenHash = @TokenHash",
                DbHelper.MakeParam("@TokenHash", tokenHash)))
            {
                if (reader.Read())
                {
                    PasswordReset reset = new PasswordReset();
                    reset.ResetId = DbHelper.GetInt32(reader, "ResetId");
                    reset.UserId = DbHelper.GetInt32(reader, "UserId");
                    reset.TokenHash = DbHelper.GetString(reader, "TokenHash");
                    reset.ExpiresAt = DbHelper.GetDateTime(reader, "ExpiresAt");
                    reset.UsedAt = DbHelper.GetNullableDateTime(reader, "UsedAt");
                    reset.CreatedAt = DbHelper.GetDateTime(reader, "CreatedAt");
                    return reset;
                }
                return null;
            }
        }

        // Updates used.
        public static void MarkUsed(int resetId)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE PasswordResets SET UsedAt = GETUTCDATE() WHERE ResetId = @ResetId",
                DbHelper.MakeParam("@ResetId", resetId));
        }

        // Handles invalidate user tokens.
        public static void InvalidateUserTokens(int userId)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE PasswordResets SET UsedAt = GETUTCDATE() WHERE UserId = @UserId AND UsedAt IS NULL",
                DbHelper.MakeParam("@UserId", userId));
        }
    }
}
