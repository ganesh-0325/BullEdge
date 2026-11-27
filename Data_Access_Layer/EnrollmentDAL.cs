using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for enrollment (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class EnrollmentDAL
    {
        private const string EnrollmentColumns = "EnrollmentId, UserId, CourseId, EnrolledAt, IsCompleted, CompletedAt";

        // Builds enrollment.
        private static Enrollment MapEnrollment(SqlDataReader reader)
        {
            Enrollment enrollment = new Enrollment();
            enrollment.EnrollmentId = DbHelper.GetInt32(reader, "EnrollmentId");
            enrollment.UserId = DbHelper.GetInt32(reader, "UserId");
            enrollment.CourseId = DbHelper.GetInt32(reader, "CourseId");
            enrollment.EnrolledAt = DbHelper.GetDateTime(reader, "EnrolledAt");
            enrollment.IsCompleted = DbHelper.GetBoolean(reader, "IsCompleted");
            enrollment.CompletedAt = DbHelper.GetNullableDateTime(reader, "CompletedAt");
            return enrollment;
        }

        // Checks is enrolled (yes/no answer).
        public static bool IsEnrolled(int userId, int courseId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Enrollments WHERE UserId = @UserId AND CourseId = @CourseId",
                DbHelper.MakeParam("@UserId", userId),
                DbHelper.MakeParam("@CourseId", courseId));
            return System.Convert.ToInt32(result) > 0;
        }

        // Creates a new enrollment (one row per learner + course).
        public static int Enroll(int userId, int courseId)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO Enrollments (UserId, CourseId, EnrolledAt, IsCompleted) " +
                "VALUES (@UserId, @CourseId, GETUTCDATE(), 0); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@UserId", userId),
                DbHelper.MakeParam("@CourseId", courseId));
            return System.Convert.ToInt32(result);
        }

        // Gets enrollment by id.
        public static Enrollment GetEnrollmentById(int enrollmentId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + EnrollmentColumns + " FROM Enrollments WHERE EnrollmentId = @EnrollmentId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId)))
            {
                if (reader.Read())
                {
                    return MapEnrollment(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets one row by its ID.
        public static Enrollment GetById(int enrollmentId)
        {
            return GetEnrollmentById(enrollmentId);
        }

        // Gets one learner’s enrollment in a course.
        public static Enrollment GetUserEnrollment(int userId, int courseId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + EnrollmentColumns + " FROM Enrollments WHERE UserId = @UserId AND CourseId = @CourseId",
                DbHelper.MakeParam("@UserId", userId),
                DbHelper.MakeParam("@CourseId", courseId)))
            {
                if (reader.Read())
                {
                    return MapEnrollment(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets one enrollment for a learner in a course.
        public static Enrollment GetByUserAndCourse(int userId, int courseId)
        {
            return GetUserEnrollment(userId, courseId);
        }

        // Gets all enrollments of one learner.
        public static List<Enrollment> GetUserEnrollments(int userId)
        {
            List<Enrollment> enrollments = new List<Enrollment>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + EnrollmentColumns + " FROM Enrollments WHERE UserId = @UserId ORDER BY EnrolledAt DESC",
                DbHelper.MakeParam("@UserId", userId)))
            {
                while (reader.Read())
                {
                    enrollments.Add(MapEnrollment(reader));
                }
            }
            return enrollments;
        }

        // Kept for existing callers.
        // Gets by user.
        public static List<Enrollment> GetByUser(int userId)
        {
            return GetUserEnrollments(userId);
        }

        // Gets course enrollments.
        public static List<Enrollment> GetCourseEnrollments(int courseId)
        {
            List<Enrollment> enrollments = new List<Enrollment>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + EnrollmentColumns + " FROM Enrollments WHERE CourseId = @CourseId ORDER BY EnrolledAt DESC",
                DbHelper.MakeParam("@CourseId", courseId)))
            {
                while (reader.Read())
                {
                    enrollments.Add(MapEnrollment(reader));
                }
            }
            return enrollments;
        }

        // Gets all enrollments.
        public static List<Enrollment> GetAllEnrollments()
        {
            List<Enrollment> enrollments = new List<Enrollment>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + EnrollmentColumns + " FROM Enrollments ORDER BY EnrolledAt DESC"))
            {
                while (reader.Read())
                {
                    enrollments.Add(MapEnrollment(reader));
                }
            }
            return enrollments;
        }

        // Handles search enrollments.
        public static List<Enrollment> SearchEnrollments(string keyword, int courseId)
        {
            List<Enrollment> enrollments = new List<Enrollment>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT E.EnrollmentId, E.UserId, E.CourseId, E.EnrolledAt, E.IsCompleted, E.CompletedAt " +
                "FROM Enrollments E INNER JOIN Users U ON U.UserId = E.UserId " +
                "INNER JOIN Courses C ON C.CourseId = E.CourseId " +
                "WHERE (@Keyword IS NULL OR U.FullName LIKE '%' + @Keyword + '%' OR U.Email LIKE '%' + @Keyword + '%' OR C.Title LIKE '%' + @Keyword + '%') " +
                "AND (@CourseId = 0 OR E.CourseId = @CourseId) " +
                "ORDER BY E.EnrolledAt DESC",
                DbHelper.MakeParam("@Keyword", (object)keyword),
                DbHelper.MakeParam("@CourseId", courseId)))
            {
                while (reader.Read())
                {
                    enrollments.Add(MapEnrollment(reader));
                }
            }
            return enrollments;
        }

        // Updates enrollment completed.
        public static void MarkEnrollmentCompleted(int enrollmentId)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Enrollments SET IsCompleted = 1, CompletedAt = GETUTCDATE() WHERE EnrollmentId = @EnrollmentId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId));
        }

        // Updates enrollment completed.
        public static void MarkEnrollmentCompleted(SqlConnection connection, SqlTransaction transaction, int enrollmentId)
        {
            DbHelper.ExecuteNonQuery(connection, transaction,
                "UPDATE Enrollments SET IsCompleted = 1, CompletedAt = GETUTCDATE() WHERE EnrollmentId = @EnrollmentId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId));
        }
    }
}
