using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for user (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.
using AuthHelper = BullEdge.Helpers.AuthHelper;

namespace BullEdge.Data_Access_Layer
{
    public static class UserDAL
    {
        private const string UserColumns = "UserId, RoleId, FullName, Email, PasswordHash, ProfileImage, IsActive, CreatedAt, UpdatedAt";

        // Builds user.
        private static User MapUser(SqlDataReader reader)
        {
            User user = new User();
            user.UserId = DbHelper.GetInt32(reader, "UserId");
            user.RoleId = DbHelper.GetInt32(reader, "RoleId");
            user.FullName = DbHelper.GetString(reader, "FullName");
            user.Email = DbHelper.GetString(reader, "Email");
            user.PasswordHash = DbHelper.GetString(reader, "PasswordHash");
            user.ProfileImage = DbHelper.GetString(reader, "ProfileImage");
            user.IsActive = DbHelper.GetBoolean(reader, "IsActive");
            user.CreatedAt = DbHelper.GetDateTime(reader, "CreatedAt");
            user.UpdatedAt = DbHelper.GetNullableDateTime(reader, "UpdatedAt");
            return user;
        }

        // Gets user by id.
        public static User GetUserById(int userId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + UserColumns + " FROM Users WHERE UserId = @UserId",
                DbHelper.MakeParam("@UserId", userId)))
            {
                if (reader.Read())
                {
                    return MapUser(reader);
                }
                return null;
            }
        }

        // Gets user by email.
        public static User GetUserByEmail(string email)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + UserColumns + " FROM Users WHERE Email = @Email",
                DbHelper.MakeParam("@Email", email)))
            {
                if (reader.Read())
                {
                    return MapUser(reader);
                }
                return null;
            }
        }

        // Handles email exists.
        public static bool EmailExists(string email)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Email = @Email",
                DbHelper.MakeParam("@Email", email));
            return System.Convert.ToInt32(result) > 0;
        }

        // Handles email exists excluding.
        public static bool EmailExistsExcluding(string email, int excludeUserId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Email = @Email AND UserId <> @UserId",
                DbHelper.MakeParam("@Email", email),
                DbHelper.MakeParam("@UserId", excludeUserId));
            return System.Convert.ToInt32(result) > 0;
        }

        // Updates email.
        public static void UpdateEmail(int userId, string email)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Users SET Email = @Email, UpdatedAt = GETUTCDATE() WHERE UserId = @UserId",
                DbHelper.MakeParam("@Email", email),
                DbHelper.MakeParam("@UserId", userId));
        }

        // Creates a new user.
        public static int CreateUser(User user)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO Users (RoleId, FullName, Email, PasswordHash, ProfileImage, IsActive, CreatedAt) " +
                "VALUES (@RoleId, @FullName, @Email, @PasswordHash, @ProfileImage, @IsActive, GETUTCDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@RoleId", user.RoleId),
                DbHelper.MakeParam("@FullName", user.FullName),
                DbHelper.MakeParam("@Email", user.Email),
                DbHelper.MakeParam("@PasswordHash", user.PasswordHash),
                DbHelper.MakeParam("@ProfileImage", (object)user.ProfileImage),
                DbHelper.MakeParam("@IsActive", user.IsActive));
            return System.Convert.ToInt32(result);
        }

        // Updates user.
        public static void UpdateUser(User user)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Users SET FullName = @FullName, ProfileImage = @ProfileImage, UpdatedAt = GETUTCDATE() WHERE UserId = @UserId",
                DbHelper.MakeParam("@FullName", user.FullName),
                DbHelper.MakeParam("@ProfileImage", (object)user.ProfileImage),
                DbHelper.MakeParam("@UserId", user.UserId));
        }

        // Updates password.
        public static void UpdatePassword(int userId, string passwordHash)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Users SET PasswordHash = @PasswordHash, UpdatedAt = GETUTCDATE() WHERE UserId = @UserId",
                DbHelper.MakeParam("@PasswordHash", passwordHash),
                DbHelper.MakeParam("@UserId", userId));
        }

        // Updates user active status.
        public static void SetUserActiveStatus(int userId, bool isActive)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Users SET IsActive = @IsActive, UpdatedAt = GETUTCDATE() WHERE UserId = @UserId",
                DbHelper.MakeParam("@IsActive", isActive),
                DbHelper.MakeParam("@UserId", userId));
        }

        // Gets users.
        public static List<User> GetUsers()
        {
            List<User> users = new List<User>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + UserColumns + " FROM Users ORDER BY CreatedAt DESC"))
            {
                while (reader.Read())
                {
                    users.Add(MapUser(reader));
                }
            }
            return users;
        }

        // Handles search users.
        public static List<User> SearchUsers(string keyword, string roleName, bool? isActive)
        {
            List<User> users = new List<User>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT U.UserId, U.RoleId, U.FullName, U.Email, U.PasswordHash, U.ProfileImage, U.IsActive, U.CreatedAt, U.UpdatedAt " +
                "FROM Users U LEFT JOIN Roles R ON R.RoleId = U.RoleId " +
                "WHERE (@Keyword IS NULL OR U.FullName LIKE '%' + @Keyword + '%' OR U.Email LIKE '%' + @Keyword + '%') " +
                "AND (@RoleName IS NULL OR R.RoleName = @RoleName) " +
                "AND (@IsActive IS NULL OR U.IsActive = @IsActive) " +
                "ORDER BY U.CreatedAt DESC",
                DbHelper.MakeParam("@Keyword", (object)keyword),
                DbHelper.MakeParam("@RoleName", (object)roleName),
                DbHelper.MakeParam("@IsActive", (object)isActive)))
            {
                while (reader.Read())
                {
                    users.Add(MapUser(reader));
                }
            }
            return users;
        }

        // Handles count active admins.
        public static int CountActiveAdmins()
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users U INNER JOIN Roles R ON R.RoleId = U.RoleId " +
                "WHERE R.RoleName = @RoleName AND U.IsActive = 1",
                DbHelper.MakeParam("@RoleName", AuthHelper.AdminRole));
            return System.Convert.ToInt32(result);
        }

        // Gets learners.
        public static List<User> GetLearners()
        {
            return GetUsersByRole(AuthHelper.LearnerRole);
        }
        // Gets admins.
        public static List<User> GetAdmins()
        {
            return GetUsersByRole("Admin");
        }

        // Gets users by role.
        private static List<User> GetUsersByRole(string roleName)
        {
            List<User> users = new List<User>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + UserColumns + " FROM Users WHERE RoleId = (SELECT RoleId FROM Roles WHERE RoleName = @RoleName) ORDER BY CreatedAt DESC",
                DbHelper.MakeParam("@RoleName", roleName)))
            {
                while (reader.Read())
                {
                    users.Add(MapUser(reader));
                }
            }
            return users;
        }

        // Gets role name.
        public static string GetRoleName(int roleId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT RoleName FROM Roles WHERE RoleId = @RoleId",
                DbHelper.MakeParam("@RoleId", roleId));
            if (result == null || result == System.DBNull.Value)
            {
                return null;
            }
            return (string)result;
        }

        // Gets role id by name.
        public static int GetRoleIdByName(string roleName)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT RoleId FROM Roles WHERE RoleName = @RoleName",
                DbHelper.MakeParam("@RoleName", roleName));
            if (result == null || result == System.DBNull.Value)
            {
                return 0;
            }
            return System.Convert.ToInt32(result);
        }

        // Gets all roles.
        public static List<Role> GetAllRoles()
        {
            List<Role> roles = new List<Role>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT RoleId, RoleName FROM Roles ORDER BY RoleName"))
            {
                while (reader.Read())
                {
                    Role role = new Role();
                    role.RoleId = DbHelper.GetInt32(reader, "RoleId");
                    role.RoleName = DbHelper.GetString(reader, "RoleName");
                    roles.Add(role);
                }
            }
            return roles;
        }
    }
}
