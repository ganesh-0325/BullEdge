using System;
using System.Security.Cryptography;
using System.Text;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: One-time expiring reset tokens, no address guessing.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class PasswordResetBLL
    {
        private const int TokenBytes = 32;
        private const int ExpiryHours = 1;

        // Starts a reset without revealing whether the address is
        // registered: unknown or inactive accounts silently do nothing.
        // Email failures are swallowed for the same reason.
        // Handles request reset.
        public static void RequestReset(string email, string resetUrlBase)
        {
            string cleanEmail = email == null ? string.Empty : email.Trim();
            if (string.IsNullOrWhiteSpace(cleanEmail))
            {
                return;
            }

            User user = UserDAL.GetUserByEmail(cleanEmail);
            if (user == null || !user.IsActive)
            {
                return;
            }

            // A fresh request retires older unused tokens for this user.
            PasswordResetDAL.InvalidateUserTokens(user.UserId);

            string token = GenerateToken();
            PasswordResetDAL.CreateReset(user.UserId, HashToken(token), DateTime.UtcNow.AddHours(ExpiryHours));

            try
            {
                EmailHelper.SendPasswordReset(user.Email, resetUrlBase + token);
            }
            catch
            {
            }
        }

        // Returns the owning user when the token is genuine, unexpired and
        // unused; otherwise null. The raw token is never stored or logged.
        // Makes sure token is valid.
        public static User ValidateToken(string token)
        {
            PasswordReset reset = FindValidReset(token);
            if (reset == null)
            {
                return null;
            }
            User user = UserDAL.GetUserById(reset.UserId);
            if (user == null || !user.IsActive)
            {
                return null;
            }
            return user;
        }

        // Handles reset password.
        public static void ResetPassword(string token, string newPassword, string confirmPassword)
        {
            PasswordReset reset = FindValidReset(token);
            if (reset == null)
            {
                throw new InvalidOperationException("This reset link is invalid or has expired.");
            }

            User user = UserDAL.GetUserById(reset.UserId);
            if (user == null || !user.IsActive)
            {
                throw new InvalidOperationException("This reset link is invalid or has expired.");
            }

            if (string.IsNullOrEmpty(newPassword))
            {
                throw new ArgumentException("Please meet all password requirements.");
            }

            if (!newPassword.Equals(confirmPassword))
            {
                throw new ArgumentException("New password and confirmation password do not match.");
            }

            UserBLL.ValidatePassword(newPassword);
            UserDAL.UpdatePassword(user.UserId, PasswordHelper.HashPassword(newPassword));
            PasswordResetDAL.MarkUsed(reset.ResetId);
            PasswordResetDAL.InvalidateUserTokens(user.UserId);
        }

        // Gets d valid reset.
        private static PasswordReset FindValidReset(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
            }

            PasswordReset reset = PasswordResetDAL.GetByTokenHash(HashToken(token.Trim()));
            if (reset == null || reset.UsedAt.HasValue || reset.ExpiresAt <= DateTime.UtcNow)
            {
                return null;
            }
            return reset;
        }

        // Creates a new token.
        private static string GenerateToken()
        {
            byte[] bytes = new byte[TokenBytes];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
        }

        // Checks hash token (yes/no answer).
        private static string HashToken(string token)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(token));
                StringBuilder builder = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
