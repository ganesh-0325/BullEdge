using System;
using System.Web;

// BullEdge: Login/logout checks: decides who may open which page.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Helpers
{
    /// <summary>
    /// Server-side authentication and authorization checks.
    /// Always enforced in code-behind, never only by hiding links.
    /// Roles come only from the server-side session, never from the browser.
    /// </summary>
    public static class AuthHelper
    {
        public const string LearnerRole = "Learner";
        public const string AdminRole = "Admin";

        // Checks is logged in (yes/no answer).
        public static bool IsLoggedIn()
        {
            return SessionHelper.UserId.HasValue;
        }

        // Checks is learner (yes/no answer).
        public static bool IsLearner()
        {
            return IsLoggedIn() && SessionHelper.RoleName == LearnerRole;
        }

        // Checks is admin (yes/no answer).
        public static bool IsAdmin()
        {
            return IsLoggedIn() && SessionHelper.RoleName == AdminRole;
        }

        // Handles require login.
        public static void RequireLogin()
        {
            if (!IsLoggedIn())
            {
                string returnUrl = HttpContext.Current.Request.RawUrl;
                HttpContext.Current.Response.Redirect("~/Account/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(returnUrl), true);
            }
        }

        // Handles require learner.
        public static void RequireLearner()
        {
            // Guests go to Login first.
            RequireLogin();

            // Admins never impersonate learners: send them to their own area.
            if (IsAdmin())
            {
                HttpContext.Current.Response.Redirect("~/Admin/Dashboard.aspx", true);
                return;
            }

            if (!IsLearner())
            {
                HttpContext.Current.Response.Redirect("~/Default.aspx", true);
            }
        }

        // Handles require admin.
        public static void RequireAdmin()
        {
            // Guests go to Login first.
            RequireLogin();

            // Learners see Access Denied instead of any admin functionality.
            if (!IsAdmin())
            {
                HttpContext.Current.Response.Redirect("~/Error/AccessDenied.aspx", true);
            }
        }

        /// <summary>
        /// Prevents protected pages from remaining usable through the
        /// browser Back button after logout or role changes.
        /// </summary>
        // Handles no cache.
        public static void NoCache()
        {
            HttpResponse response = HttpContext.Current.Response;
            response.Cache.SetCacheability(HttpCacheability.NoCache);
            response.Cache.SetNoStore();
            response.Cache.SetExpires(DateTime.UtcNow.AddYears(-1));
            response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        }

        // Handles logout.
        public static void Logout()
        {
            SessionHelper.Clear();
            if (HttpContext.Current.Session != null)
            {
                HttpContext.Current.Session.Abandon();
            }
            HttpContext.Current.Response.Redirect("~/Default.aspx", true);
        }
    }
}
