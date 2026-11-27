using System.Web;
using System.Web.SessionState;

// BullEdge: Remembers who is logged in (safe server-side memory, never browser data).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Helpers
{
    /// <summary>
    /// Server-side session store for the authenticated user.
    /// Identity always comes from this session, never from the browser.
    /// </summary>
    public static class SessionHelper
    {
        private const string KeyUserId = "BullEdge_UserId";
        private const string KeyRoleId = "BullEdge_RoleId";
        private const string KeyFullName = "BullEdge_FullName";
        private const string KeyEmail = "BullEdge_Email";
        private const string KeyRoleName = "BullEdge_RoleName";

        private static HttpSessionState CurrentSession
        {
            get { return HttpContext.Current.Session; }
        }

        public static int? UserId
        {
            get
            {
                object value = CurrentSession[KeyUserId];
                if (value == null)
                {
                    return null;
                }
                return (int)value;
            }
            set { CurrentSession[KeyUserId] = value; }
        }

        /// <summary>
        /// Alias used by protected pages: always the authenticated user's
        /// server-side Session ID, never a UserId supplied by the browser.
        /// </summary>
        public static int? CurrentUserId
        {
            get { return UserId; }
        }

        public static int? RoleId
        {
            get
            {
                object value = CurrentSession[KeyRoleId];
                if (value == null)
                {
                    return null;
                }
                return (int)value;
            }
            set { CurrentSession[KeyRoleId] = value; }
        }

        public static string FullName
        {
            get
            {
                object value = CurrentSession[KeyFullName];
                if (value == null)
                {
                    return null;
                }
                return (string)value;
            }
            set { CurrentSession[KeyFullName] = value; }
        }

        public static string Email
        {
            get
            {
                object value = CurrentSession[KeyEmail];
                if (value == null)
                {
                    return null;
                }
                return (string)value;
            }
            set { CurrentSession[KeyEmail] = value; }
        }

        public static string RoleName
        {
            get
            {
                object value = CurrentSession[KeyRoleName];
                if (value == null)
                {
                    return null;
                }
                return (string)value;
            }
            set { CurrentSession[KeyRoleName] = value; }
        }

        // Updates user.
        public static void SetUser(int userId, int roleId, string fullName, string email, string roleName)
        {
            CurrentSession[KeyUserId] = userId;
            CurrentSession[KeyRoleId] = roleId;
            CurrentSession[KeyFullName] = fullName;
            CurrentSession[KeyEmail] = email;
            CurrentSession[KeyRoleName] = roleName;
        }

        // Deletes it.
        public static void Clear()
        {
            CurrentSession.Remove(KeyUserId);
            CurrentSession.Remove(KeyRoleId);
            CurrentSession.Remove(KeyFullName);
            CurrentSession.Remove(KeyEmail);
            CurrentSession.Remove(KeyRoleName);
        }
    }
}
