using System;
using System.Security.Cryptography;

// BullEdge: Locks passwords with PBKDF2 hashing and checks them on login.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Helpers
{
    /// <summary>
    /// Password hashing with PBKDF2 (unique random salt per password).
    /// Stored format: Base64(salt[16] + hash[32]).
    /// </summary>
    public static class PasswordHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 10000;

        // Checks hash password (yes/no answer).
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Password must not be empty.");
            }

            byte[] salt = new byte[SaltSize];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = ComputeHash(password, salt);

            byte[] combined = new byte[SaltSize + HashSize];
            Buffer.BlockCopy(salt, 0, combined, 0, SaltSize);
            Buffer.BlockCopy(hash, 0, combined, SaltSize, HashSize);

            return Convert.ToBase64String(combined);
        }

        // Makes sure the given password matches the saved one.
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            try
            {
                byte[] combined = Convert.FromBase64String(storedHash);
                if (combined.Length != SaltSize + HashSize)
                {
                    return false;
                }

                byte[] salt = new byte[SaltSize];
                byte[] expectedHash = new byte[HashSize];
                Buffer.BlockCopy(combined, 0, salt, 0, SaltSize);
                Buffer.BlockCopy(combined, SaltSize, expectedHash, 0, HashSize);

                byte[] actualHash = ComputeHash(password, salt);

                int difference = 0;
                for (int i = 0; i < HashSize; i++)
                {
                    difference = difference | (actualHash[i] ^ expectedHash[i]);
                }
                return difference == 0;
            }
            catch
            {
                return false;
            }
        }

        // Handles compute hash.
        private static byte[] ComputeHash(string password, byte[] salt)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }
    }
}
