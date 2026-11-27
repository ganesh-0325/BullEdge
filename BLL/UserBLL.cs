using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: User rules: register, login, profile, password, activate/deactivate.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class UserBLL
    {
        private static readonly Regex EmailPattern = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private const string PasswordRuleMessage = "Password must be at least 8 characters long and include uppercase, lowercase, number and special character.";

        // Makes sure password is valid.
        public static void ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                throw new ArgumentException(PasswordRuleMessage);
            }

            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c))
                {
                    hasUpper = true;
                }
                else if (char.IsLower(c))
                {
                    hasLower = true;
                }
                else if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
                else
                {
                    hasSpecial = true;
                }
            }

            if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
            {
                throw new ArgumentException(PasswordRuleMessage);
            }
        }

        // Makes sure email is valid.
        public static void ValidateEmail(string email)
        {
            string cleanEmail = email == null ? string.Empty : email.Trim();
            if (string.IsNullOrWhiteSpace(cleanEmail) || !EmailPattern.IsMatch(cleanEmail))
            {
                throw new ArgumentException("Please enter a valid email address.");
            }
        }

        // Creates a new learner.
        public static int RegisterLearner(string fullName, string email, string password)
        {
            string cleanName = fullName == null ? string.Empty : fullName.Trim();
            string cleanEmail = email == null ? string.Empty : email.Trim();

            if (string.IsNullOrWhiteSpace(cleanName))
            {
                throw new ArgumentException("Please enter your full name.");
            }

            if (cleanName.Length > 100)
            {
                throw new ArgumentException("Please keep your name under 100 characters.");
            }

            ValidateEmail(cleanEmail);

            ValidatePassword(password);

            if (UserDAL.EmailExists(cleanEmail))
            {
                throw new InvalidOperationException("An account with this email already exists.");
            }

            // Registration always creates a Learner. The role can never come from the page.
            int learnerRoleId = UserDAL.GetRoleIdByName(AuthHelper.LearnerRole);
            if (learnerRoleId == 0)
            {
                throw new InvalidOperationException("Learner role is not configured.");
            }

            User user = new User();
            user.RoleId = learnerRoleId;
            user.FullName = cleanName;
            user.Email = cleanEmail;
            user.PasswordHash = PasswordHelper.HashPassword(password);
            user.ProfileImage = null;
            user.IsActive = true;

            return UserDAL.CreateUser(user);
        }

        // Handles authenticate.
        public static User Authenticate(string email, string password)
        {
            string cleanEmail = email == null ? string.Empty : email.Trim();
            if (string.IsNullOrWhiteSpace(cleanEmail) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            User user = UserDAL.GetUserByEmail(cleanEmail);
            if (user == null || !user.IsActive)
            {
                return null;
            }

            if (!PasswordHelper.VerifyPassword(password, user.PasswordHash))
            {
                return null;
            }

            return user;
        }

        // Gets user by id.
        public static User GetUserById(int userId)
        {
            if (userId <= 0)
            {
                return null;
            }
            return UserDAL.GetUserById(userId);
        }

        // Handles email exists.
        public static bool EmailExists(string email)
        {
            string cleanEmail = email == null ? string.Empty : email.Trim();
            if (string.IsNullOrWhiteSpace(cleanEmail))
            {
                return false;
            }
            return UserDAL.EmailExists(cleanEmail);
        }

        // Updates profile.
        public static void UpdateProfile(int userId, string fullName, string profileImage)
        {            User user = UserDAL.GetUserById(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            string cleanName = fullName == null ? string.Empty : fullName.Trim();
            if (string.IsNullOrWhiteSpace(cleanName))
            {
                throw new ArgumentException("Please enter your full name.");
            }

            if (cleanName.Length > 100)
            {
                throw new ArgumentException("Please keep your name under 100 characters.");
            }

            user.FullName = cleanName;
            user.ProfileImage = string.IsNullOrWhiteSpace(profileImage) ? null : profileImage.Trim();
            UserDAL.UpdateUser(user);
        }

        // Learner self-service profile update. Only name and email are
        // writable here; role, status and timestamps stay untouched.
        // The caller must supply the session UserId, never browser input.
        // Updates account profile.
        public static void UpdateAccountProfile(int userId, string fullName, string email)
        {
            User user = UserDAL.GetUserById(userId);
            if (user == null || !user.IsActive)
            {
                throw new InvalidOperationException("Account not found.");
            }

            string cleanName = fullName == null ? string.Empty : fullName.Trim();
            if (string.IsNullOrWhiteSpace(cleanName))
            {
                throw new ArgumentException("Full name is required.");
            }
            if (cleanName.Length > 100)
            {
                throw new ArgumentException("Please keep your name under 100 characters.");
            }

            string cleanEmail = email == null ? string.Empty : email.Trim();
            ValidateEmail(cleanEmail);

            // Uniqueness is enforced server-side, excluding the learner's
            // own row so keeping the same address always succeeds.
            if (!cleanEmail.Equals(user.Email, StringComparison.OrdinalIgnoreCase)
                && UserDAL.EmailExistsExcluding(cleanEmail, userId))
            {
                throw new InvalidOperationException("This email address is already in use.");
            }

            user.FullName = cleanName;
            UserDAL.UpdateUser(user);
            UserDAL.UpdateEmail(userId, cleanEmail);
        }

        // Password change with all self-service rules. Reuses the existing
        // ChangePassword (current-password check + policy) and PasswordHelper.
        // Updates password with verification.
        public static void ChangePasswordWithVerification(int userId, string currentPassword, string newPassword, string confirmPassword)
        {
            User user = UserDAL.GetUserById(userId);
            if (user == null || !user.IsActive)
            {
                throw new InvalidOperationException("Account not found.");
            }

            if (string.IsNullOrEmpty(currentPassword))
            {
                throw new ArgumentException("Your current password is incorrect.");
            }

            if (string.IsNullOrEmpty(newPassword))
            {
                throw new ArgumentException("Please meet all password requirements.");
            }

            if (!newPassword.Equals(confirmPassword))
            {
                throw new ArgumentException("New password and confirmation password do not match.");
            }

            // The new password must differ from the current one.
            if (PasswordHelper.VerifyPassword(newPassword, user.PasswordHash))
            {
                throw new ArgumentException("The new password must be different from the current password.");
            }

            ChangePassword(userId, currentPassword, newPassword);
        }

        // Updates password.
        public static void ChangePassword(int userId, string currentPassword, string newPassword)
        {
            User user = UserDAL.GetUserById(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            if (!PasswordHelper.VerifyPassword(currentPassword, user.PasswordHash))
            {
                throw new ArgumentException("The current password is incorrect.");
            }

            try
            {
                ValidatePassword(newPassword);
            }
            catch (ArgumentException)
            {
                throw new ArgumentException("The new password must be at least 8 characters long and include uppercase, lowercase, number and special character.");
            }

            UserDAL.UpdatePassword(userId, PasswordHelper.HashPassword(newPassword));
        }

        // Updates active status.
        public static void SetActiveStatus(int userId, bool isActive)
        {
            if (UserDAL.GetUserById(userId) == null)
            {
                throw new InvalidOperationException("User not found.");
            }
            UserDAL.SetUserActiveStatus(userId, isActive);
        }

        // Gets all users.
        public static List<User> GetAllUsers()
        {
            return UserDAL.GetUsers();
        }

        // Handles search users.
        public static List<User> SearchUsers(string keyword, string roleFilter, string statusFilter)
        {
            string cleanKeyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim();
            if (cleanKeyword != null && cleanKeyword.Length > 100)
            {
                cleanKeyword = cleanKeyword.Substring(0, 100);
            }

            string roleName = null;
            if (roleFilter == AuthHelper.LearnerRole || roleFilter == AuthHelper.AdminRole)
            {
                roleName = roleFilter;
            }

            bool? isActive = null;
            if (statusFilter == "active")
            {
                isActive = true;
            }
            else if (statusFilter == "inactive")
            {
                isActive = false;
            }

            return UserDAL.SearchUsers(cleanKeyword, roleName, isActive);
        }

        // Handles activate user.
        public static void ActivateUser(int userId)
        {
            User user = UserDAL.GetUserById(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            if (user.IsActive)
            {
                return;
            }

            UserDAL.SetUserActiveStatus(userId, true);
        }

        // Handles deactivate user.
        public static void DeactivateUser(int userId)
        {
            User user = UserDAL.GetUserById(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            if (!user.IsActive)
            {
                return;
            }

            string roleName = UserDAL.GetRoleName(user.RoleId);
            if (roleName == AuthHelper.AdminRole && UserDAL.CountActiveAdmins() <= 1)
            {
                throw new InvalidOperationException("You cannot deactivate the last active administrator account.");
            }

            UserDAL.SetUserActiveStatus(userId, false);
        }

        // Handles count active admins.
        public static int CountActiveAdmins()
        {
            return UserDAL.CountActiveAdmins();
        }

        // Gets learners.
        public static List<User> GetLearners()
        {
            return UserDAL.GetLearners();
        }

        // Gets admins.
        public static List<User> GetAdmins()
        {
            return UserDAL.GetAdmins();
        }
    }
}
