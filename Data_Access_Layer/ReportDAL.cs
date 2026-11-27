using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Fast count/sum report queries for dashboard and reports.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class ReportDAL
    {
        // All dashboard totals in one roundtrip. Status split reuses the same
        // completion rule as the learner system: an enrollment is Completed
        // only when IsCompleted is set; otherwise any finished section means
        // In Progress, and none means Not Started.
        // Gets dashboard stats.
        public static DashboardStats GetDashboardStats()
        {
            DashboardStats stats = new DashboardStats();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " +
                "(SELECT COUNT(*) FROM Users U INNER JOIN Roles R ON R.RoleId = U.RoleId WHERE R.RoleName = 'Learner') AS TotalLearners, " +
                "(SELECT COUNT(*) FROM Users U INNER JOIN Roles R ON R.RoleId = U.RoleId WHERE R.RoleName = 'Learner' AND U.IsActive = 1) AS ActiveLearners, " +
                "(SELECT COUNT(DISTINCT E.UserId) FROM Enrollments E) AS LearnersWithEnrollments, " +
                "(SELECT COUNT(DISTINCT E.UserId) FROM Enrollments E WHERE E.IsCompleted = 1) AS LearnersWithCompletions, " +
                "(SELECT COUNT(*) FROM Courses) AS TotalCourses, " +
                "(SELECT COUNT(*) FROM Courses WHERE IsPublished = 1 AND IsActive = 1) AS PublishedCourses, " +
                "(SELECT COUNT(*) FROM Enrollments) AS TotalEnrollments, " +
                "(SELECT COUNT(*) FROM Enrollments WHERE IsCompleted = 1) AS CompletedEnrollments, " +
                "(SELECT COUNT(*) FROM Enrollments E WHERE E.IsCompleted = 0 AND EXISTS (SELECT 1 FROM Progress P WHERE P.EnrollmentId = E.EnrollmentId AND P.IsCompleted = 1)) AS InProgressEnrollments, " +
                "(SELECT COUNT(*) FROM Enrollments E WHERE E.IsCompleted = 0 AND NOT EXISTS (SELECT 1 FROM Progress P WHERE P.EnrollmentId = E.EnrollmentId AND P.IsCompleted = 1)) AS NotStartedEnrollments, " +
                "(SELECT COUNT(*) FROM Certificates) AS CertificatesIssued, " +
                "(SELECT COUNT(*) FROM Users U INNER JOIN Roles R ON R.RoleId = U.RoleId WHERE R.RoleName = 'Admin' AND U.IsActive = 1) AS ActiveAdmins"))
            {
                if (reader.Read())
                {
                    stats.TotalLearners = DbHelper.GetInt32(reader, "TotalLearners");
                    stats.ActiveLearners = DbHelper.GetInt32(reader, "ActiveLearners");
                    stats.InactiveLearners = stats.TotalLearners - stats.ActiveLearners;
                    stats.LearnersWithEnrollments = DbHelper.GetInt32(reader, "LearnersWithEnrollments");
                    stats.LearnersWithCompletions = DbHelper.GetInt32(reader, "LearnersWithCompletions");
                    stats.TotalCourses = DbHelper.GetInt32(reader, "TotalCourses");
                    stats.PublishedCourses = DbHelper.GetInt32(reader, "PublishedCourses");
                    stats.TotalEnrollments = DbHelper.GetInt32(reader, "TotalEnrollments");
                    stats.CompletedEnrollments = DbHelper.GetInt32(reader, "CompletedEnrollments");
                    stats.InProgressEnrollments = DbHelper.GetInt32(reader, "InProgressEnrollments");
                    stats.NotStartedEnrollments = DbHelper.GetInt32(reader, "NotStartedEnrollments");
                    stats.CertificatesIssued = DbHelper.GetInt32(reader, "CertificatesIssued");
                    stats.ActiveAdmins = DbHelper.GetInt32(reader, "ActiveAdmins");
                }
            }
            return stats;
        }

        // Per-course enrollment aggregates. Date range applies to the
        // enrollment date. ISNULL guards SUM over courses with no rows.
        // Gets course report.
        public static List<CourseReportRow> GetCourseReport(DateTime? from, DateTime? to, int courseId, int levelId, int categoryId)
        {
            List<CourseReportRow> rows = new List<CourseReportRow>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT C.CourseId, C.Title, L.LevelName, G.CategoryName, " +
                "COUNT(E.EnrollmentId) AS Enrolled, " +
                "ISNULL(SUM(CASE WHEN E.IsCompleted = 1 THEN 1 ELSE 0 END), 0) AS Completed, " +
                "ISNULL(SUM(CASE WHEN E.IsCompleted = 0 AND ISNULL(P.Done, 0) > 0 THEN 1 ELSE 0 END), 0) AS InProgress, " +
                "ISNULL(SUM(CASE WHEN E.IsCompleted = 0 AND ISNULL(P.Done, 0) = 0 THEN 1 ELSE 0 END), 0) AS NotStarted " +
                "FROM Courses C " +
                "INNER JOIN LearnerLevels L ON L.LearnerLevelId = C.LearnerLevelId " +
                "INNER JOIN Categories G ON G.CategoryId = C.CategoryId " +
                "LEFT JOIN Enrollments E ON E.CourseId = C.CourseId " +
                "AND (@From IS NULL OR E.EnrolledAt >= @From) " +
                "AND (@To IS NULL OR E.EnrolledAt < DATEADD(day, 1, @To)) " +
                "LEFT JOIN (SELECT EnrollmentId, COUNT(*) AS Done FROM Progress WHERE IsCompleted = 1 GROUP BY EnrollmentId) P ON P.EnrollmentId = E.EnrollmentId " +
                "WHERE (@CourseId = 0 OR C.CourseId = @CourseId) " +
                "AND (@LevelId = 0 OR C.LearnerLevelId = @LevelId) " +
                "AND (@CategoryId = 0 OR C.CategoryId = @CategoryId) " +
                "GROUP BY C.CourseId, C.Title, L.LevelName, G.CategoryName " +
                "ORDER BY C.Title",
                DbHelper.MakeParam("@From", (object)from),
                DbHelper.MakeParam("@To", (object)to),
                DbHelper.MakeParam("@CourseId", courseId),
                DbHelper.MakeParam("@LevelId", levelId),
                DbHelper.MakeParam("@CategoryId", categoryId)))
            {
                while (reader.Read())
                {
                    CourseReportRow row = new CourseReportRow();
                    row.CourseId = DbHelper.GetInt32(reader, "CourseId");
                    row.Title = DbHelper.GetString(reader, "Title");
                    row.LevelName = DbHelper.GetString(reader, "LevelName");
                    row.CategoryName = DbHelper.GetString(reader, "CategoryName");
                    row.Enrolled = DbHelper.GetInt32(reader, "Enrolled");
                    row.Completed = DbHelper.GetInt32(reader, "Completed");
                    row.InProgress = DbHelper.GetInt32(reader, "InProgress");
                    row.NotStarted = DbHelper.GetInt32(reader, "NotStarted");
                    rows.Add(row);
                }
            }
            return rows;
        }

        // Per-quiz attempt aggregates from saved historical results.
        // Section quizzes (SectionId set) and final assessments (SectionId
        // NULL, CourseId set) are returned separately via IsFinal.
        // Gets assessment report.
        public static List<AssessmentReportRow> GetAssessmentReport(DateTime? from, DateTime? to, int courseId, int levelId, int categoryId)
        {
            List<AssessmentReportRow> rows = new List<AssessmentReportRow>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT Q.QuizId, Q.Title, C.Title AS CourseTitle, " +
                "CASE WHEN Q.SectionId IS NULL THEN 1 ELSE 0 END AS IsFinal, " +
                "COUNT(R.QuizResultId) AS Attempts, " +
                "ISNULL(SUM(CASE WHEN R.IsPassed = 1 THEN 1 ELSE 0 END), 0) AS Passed " +
                "FROM Quizzes Q " +
                "LEFT JOIN Sections S ON S.SectionId = Q.SectionId " +
                "INNER JOIN Courses C ON C.CourseId = COALESCE(Q.CourseId, S.CourseId) " +
                "INNER JOIN LearnerLevels L ON L.LearnerLevelId = C.LearnerLevelId " +
                "INNER JOIN Categories G ON G.CategoryId = C.CategoryId " +
                "LEFT JOIN QuizResults R ON R.QuizId = Q.QuizId " +
                "AND (@From IS NULL OR R.AttemptedAt >= @From) " +
                "AND (@To IS NULL OR R.AttemptedAt < DATEADD(day, 1, @To)) " +
                "WHERE (@CourseId = 0 OR C.CourseId = @CourseId) " +
                "AND (@LevelId = 0 OR C.LearnerLevelId = @LevelId) " +
                "AND (@CategoryId = 0 OR C.CategoryId = @CategoryId) " +
                "GROUP BY Q.QuizId, Q.Title, Q.SectionId, C.Title " +
                "ORDER BY C.Title, Q.Title",
                DbHelper.MakeParam("@From", (object)from),
                DbHelper.MakeParam("@To", (object)to),
                DbHelper.MakeParam("@CourseId", courseId),
                DbHelper.MakeParam("@LevelId", levelId),
                DbHelper.MakeParam("@CategoryId", categoryId)))
            {
                while (reader.Read())
                {
                    AssessmentReportRow row = new AssessmentReportRow();
                    row.QuizId = DbHelper.GetInt32(reader, "QuizId");
                    row.Title = DbHelper.GetString(reader, "Title");
                    row.CourseTitle = DbHelper.GetString(reader, "CourseTitle");
                    row.IsFinal = DbHelper.GetInt32(reader, "IsFinal") == 1;
                    row.Attempts = DbHelper.GetInt32(reader, "Attempts");
                    row.Passed = DbHelper.GetInt32(reader, "Passed");
                    rows.Add(row);
                }
            }
            return rows;
        }

        // Certificates actually issued, grouped by course. Date range
        // applies to the certificate issue date and is labeled as such.
        // Gets certificate report.
        public static List<CertificateReportRow> GetCertificateReport(DateTime? from, DateTime? to, int courseId, int levelId, int categoryId)
        {
            List<CertificateReportRow> rows = new List<CertificateReportRow>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT C.CourseId, C.Title, COUNT(Cert.CertificateId) AS Issued " +
                "FROM Courses C " +
                "INNER JOIN LearnerLevels L ON L.LearnerLevelId = C.LearnerLevelId " +
                "INNER JOIN Categories G ON G.CategoryId = C.CategoryId " +
                "LEFT JOIN Enrollments E ON E.CourseId = C.CourseId " +
                "LEFT JOIN Certificates Cert ON Cert.EnrollmentId = E.EnrollmentId " +
                "AND (@From IS NULL OR Cert.IssuedAt >= @From) " +
                "AND (@To IS NULL OR Cert.IssuedAt < DATEADD(day, 1, @To)) " +
                "WHERE (@CourseId = 0 OR C.CourseId = @CourseId) " +
                "AND (@LevelId = 0 OR C.LearnerLevelId = @LevelId) " +
                "AND (@CategoryId = 0 OR C.CategoryId = @CategoryId) " +
                "GROUP BY C.CourseId, C.Title " +
                "ORDER BY C.Title",
                DbHelper.MakeParam("@From", (object)from),
                DbHelper.MakeParam("@To", (object)to),
                DbHelper.MakeParam("@CourseId", courseId),
                DbHelper.MakeParam("@LevelId", levelId),
                DbHelper.MakeParam("@CategoryId", categoryId)))
            {
                while (reader.Read())
                {
                    CertificateReportRow row = new CertificateReportRow();
                    row.CourseId = DbHelper.GetInt32(reader, "CourseId");
                    row.Title = DbHelper.GetString(reader, "Title");
                    row.Issued = DbHelper.GetInt32(reader, "Issued");
                    rows.Add(row);
                }
            }
            return rows;
        }

        // Gets top courses.
        public static List<CourseReportRow> GetTopCourses(int top)
        {
            List<CourseReportRow> rows = new List<CourseReportRow>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT TOP (@Top) C.CourseId, C.Title, COUNT(E.EnrollmentId) AS Enrolled " +
                "FROM Courses C LEFT JOIN Enrollments E ON E.CourseId = C.CourseId " +
                "GROUP BY C.CourseId, C.Title " +
                "ORDER BY COUNT(E.EnrollmentId) DESC, C.Title",
                DbHelper.MakeParam("@Top", top)))
            {
                while (reader.Read())
                {
                    CourseReportRow row = new CourseReportRow();
                    row.CourseId = DbHelper.GetInt32(reader, "CourseId");
                    row.Title = DbHelper.GetString(reader, "Title");
                    row.Enrolled = DbHelper.GetInt32(reader, "Enrolled");
                    rows.Add(row);
                }
            }
            return rows;
        }

        // Gets recent enrollments.
        public static List<ActivityItem> GetRecentEnrollments(int top)
        {
            List<ActivityItem> items = new List<ActivityItem>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT TOP (@Top) U.FullName, C.Title, E.EnrolledAt " +
                "FROM Enrollments E INNER JOIN Users U ON U.UserId = E.UserId " +
                "INNER JOIN Courses C ON C.CourseId = E.CourseId " +
                "ORDER BY E.EnrolledAt DESC",
                DbHelper.MakeParam("@Top", top)))
            {
                while (reader.Read())
                {
                    ActivityItem item = new ActivityItem();
                    item.Kind = "Enrollment";
                    item.Text = DbHelper.GetString(reader, "FullName") + " enrolled in " + DbHelper.GetString(reader, "Title");
                    item.Date = DbHelper.GetDateTime(reader, "EnrolledAt");
                    items.Add(item);
                }
            }
            return items;
        }

        // Gets recent completions.
        public static List<ActivityItem> GetRecentCompletions(int top)
        {
            List<ActivityItem> items = new List<ActivityItem>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT TOP (@Top) U.FullName, C.Title, E.CompletedAt " +
                "FROM Enrollments E INNER JOIN Users U ON U.UserId = E.UserId " +
                "INNER JOIN Courses C ON C.CourseId = E.CourseId " +
                "WHERE E.IsCompleted = 1 ORDER BY E.CompletedAt DESC",
                DbHelper.MakeParam("@Top", top)))
            {
                while (reader.Read())
                {
                    ActivityItem item = new ActivityItem();
                    item.Kind = "Completion";
                    item.Text = DbHelper.GetString(reader, "FullName") + " completed " + DbHelper.GetString(reader, "Title");
                    DateTime? done = DbHelper.GetNullableDateTime(reader, "CompletedAt");
                    item.Date = done.HasValue ? done.Value : DateTime.UtcNow;
                    items.Add(item);
                }
            }
            return items;
        }

        // Gets recent certificates.
        public static List<ActivityItem> GetRecentCertificates(int top)
        {
            List<ActivityItem> items = new List<ActivityItem>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT TOP (@Top) U.FullName, C.Title, Cert.IssuedAt " +
                "FROM Certificates Cert INNER JOIN Enrollments E ON E.EnrollmentId = Cert.EnrollmentId " +
                "INNER JOIN Users U ON U.UserId = E.UserId " +
                "INNER JOIN Courses C ON C.CourseId = E.CourseId " +
                "ORDER BY Cert.IssuedAt DESC",
                DbHelper.MakeParam("@Top", top)))
            {
                while (reader.Read())
                {
                    ActivityItem item = new ActivityItem();
                    item.Kind = "Certificate";
                    item.Text = "Certificate issued to " + DbHelper.GetString(reader, "FullName") + " for " + DbHelper.GetString(reader, "Title");
                    item.Date = DbHelper.GetDateTime(reader, "IssuedAt");
                    items.Add(item);
                }
            }
            return items;
        }
    }
}
