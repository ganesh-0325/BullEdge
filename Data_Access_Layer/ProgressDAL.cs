using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for progress (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class ProgressDAL
    {
        private const string ProgressColumns = "ProgressId, EnrollmentId, SectionId, VideoCompleted, PDFCompleted, QuizCompleted, IsCompleted, CompletedAt";

        // Builds progress.
        private static Progress MapProgress(SqlDataReader reader)
        {
            Progress progress = new Progress();
            progress.ProgressId = DbHelper.GetInt32(reader, "ProgressId");
            progress.EnrollmentId = DbHelper.GetInt32(reader, "EnrollmentId");
            progress.SectionId = DbHelper.GetInt32(reader, "SectionId");
            progress.VideoCompleted = DbHelper.GetBoolean(reader, "VideoCompleted");
            progress.PDFCompleted = DbHelper.GetBoolean(reader, "PDFCompleted");
            progress.QuizCompleted = DbHelper.GetBoolean(reader, "QuizCompleted");
            progress.IsCompleted = DbHelper.GetBoolean(reader, "IsCompleted");
            progress.CompletedAt = DbHelper.GetNullableDateTime(reader, "CompletedAt");
            return progress;
        }

        // Gets by enrollment.
        public static List<Progress> GetByEnrollment(int enrollmentId)
        {
            List<Progress> items = new List<Progress>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + ProgressColumns + " FROM Progress WHERE EnrollmentId = @EnrollmentId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId)))
            {
                while (reader.Read())
                {
                    items.Add(MapProgress(reader));
                }
            }
            return items;
        }

        // Gets by enrollment and section.
        public static Progress GetByEnrollmentAndSection(int enrollmentId, int sectionId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + ProgressColumns + " FROM Progress WHERE EnrollmentId = @EnrollmentId AND SectionId = @SectionId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                DbHelper.MakeParam("@SectionId", sectionId)))
            {
                if (reader.Read())
                {
                    return MapProgress(reader);
                }
                return null;
            }
        }

        // Gets progress by user section.
        public static Progress GetProgressByUserSection(int userId, int sectionId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT P.ProgressId, P.EnrollmentId, P.SectionId, P.VideoCompleted, P.PDFCompleted, P.QuizCompleted, P.IsCompleted, P.CompletedAt " +
                "FROM Progress P INNER JOIN Enrollments E ON P.EnrollmentId = E.EnrollmentId " +
                "WHERE E.UserId = @UserId AND P.SectionId = @SectionId",
                DbHelper.MakeParam("@UserId", userId),
                DbHelper.MakeParam("@SectionId", sectionId)))
            {
                if (reader.Read())
                {
                    return MapProgress(reader);
                }
                return null;
            }
        }

        // Gets course progress.
        public static List<Progress> GetCourseProgress(int userId, int courseId)
        {
            List<Progress> items = new List<Progress>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT P.ProgressId, P.EnrollmentId, P.SectionId, P.VideoCompleted, P.PDFCompleted, P.QuizCompleted, P.IsCompleted, P.CompletedAt " +
                "FROM Progress P INNER JOIN Enrollments E ON P.EnrollmentId = E.EnrollmentId " +
                "WHERE E.UserId = @UserId AND E.CourseId = @CourseId",
                DbHelper.MakeParam("@UserId", userId),
                DbHelper.MakeParam("@CourseId", courseId)))
            {
                while (reader.Read())
                {
                    items.Add(MapProgress(reader));
                }
            }
            return items;
        }

        // Updates section completed.
        public static void MarkSectionCompleted(int enrollmentId, int sectionId)
        {
            int affected = DbHelper.ExecuteNonQuery(
                "UPDATE Progress SET IsCompleted = 1, CompletedAt = GETUTCDATE() WHERE EnrollmentId = @EnrollmentId AND SectionId = @SectionId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                DbHelper.MakeParam("@SectionId", sectionId));

            if (affected == 0)
            {
                DbHelper.ExecuteNonQuery(
                    "INSERT INTO Progress (EnrollmentId, SectionId, VideoCompleted, PDFCompleted, QuizCompleted, IsCompleted, CompletedAt) VALUES (@EnrollmentId, @SectionId, 0, 0, 0, 1, GETUTCDATE())",
                    DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                    DbHelper.MakeParam("@SectionId", sectionId));
            }
        }

        // Updates section completed.
        public static void MarkSectionCompleted(SqlConnection connection, SqlTransaction transaction, int enrollmentId, int sectionId)
        {
            int affected = DbHelper.ExecuteNonQuery(connection, transaction,
                "UPDATE Progress SET IsCompleted = 1, CompletedAt = GETUTCDATE() WHERE EnrollmentId = @EnrollmentId AND SectionId = @SectionId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                DbHelper.MakeParam("@SectionId", sectionId));

            if (affected == 0)
            {
                DbHelper.ExecuteNonQuery(connection, transaction,
                    "INSERT INTO Progress (EnrollmentId, SectionId, VideoCompleted, PDFCompleted, QuizCompleted, IsCompleted, CompletedAt) VALUES (@EnrollmentId, @SectionId, 0, 0, 0, 1, GETUTCDATE())",
                    DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                    DbHelper.MakeParam("@SectionId", sectionId));
            }
        }

        // Updates quiz complete.
        public static void MarkQuizComplete(SqlConnection connection, SqlTransaction transaction, int enrollmentId, int sectionId)
        {
            int affected = DbHelper.ExecuteNonQuery(connection, transaction,
                "UPDATE Progress SET QuizCompleted = 1 WHERE EnrollmentId = @EnrollmentId AND SectionId = @SectionId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                DbHelper.MakeParam("@SectionId", sectionId));

            if (affected == 0)
            {
                DbHelper.ExecuteNonQuery(connection, transaction,
                    "INSERT INTO Progress (EnrollmentId, SectionId, VideoCompleted, PDFCompleted, QuizCompleted, IsCompleted) VALUES (@EnrollmentId, @SectionId, 0, 0, 1, 0)",
                    DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                    DbHelper.MakeParam("@SectionId", sectionId));
            }
        }

        // Updates video complete.
        public static void MarkVideoComplete(int enrollmentId, int sectionId)
        {
            SetActivityFlag(enrollmentId, sectionId, "VideoCompleted");
        }

        // Updates p d f complete.
        public static void MarkPDFComplete(int enrollmentId, int sectionId)
        {
            SetActivityFlag(enrollmentId, sectionId, "PDFCompleted");
        }

        // Updates quiz complete.
        public static void MarkQuizComplete(int enrollmentId, int sectionId)
        {
            SetActivityFlag(enrollmentId, sectionId, "QuizCompleted");
        }

        // Updates activity flag.
        private static void SetActivityFlag(int enrollmentId, int sectionId, string column)
        {
            // Column names come from a fixed internal whitelist, never from input.
            string targetColumn = "VideoCompleted";
            if (column == "PDFCompleted")
            {
                targetColumn = "PDFCompleted";
            }
            else if (column == "QuizCompleted")
            {
                targetColumn = "QuizCompleted";
            }

            int affected = DbHelper.ExecuteNonQuery(
                "UPDATE Progress SET " + targetColumn + " = 1 WHERE EnrollmentId = @EnrollmentId AND SectionId = @SectionId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                DbHelper.MakeParam("@SectionId", sectionId));

            if (affected == 0)
            {
                DbHelper.ExecuteNonQuery(
                    "INSERT INTO Progress (EnrollmentId, SectionId, VideoCompleted, PDFCompleted, QuizCompleted, IsCompleted) " +
                    "VALUES (@EnrollmentId, @SectionId, 0, 0, 0, 0)",
                    DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                    DbHelper.MakeParam("@SectionId", sectionId));
                DbHelper.ExecuteNonQuery(
                    "UPDATE Progress SET " + targetColumn + " = 1 WHERE EnrollmentId = @EnrollmentId AND SectionId = @SectionId",
                    DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                    DbHelper.MakeParam("@SectionId", sectionId));
            }
        }

        // Handles touch section.
        public static void TouchSection(int enrollmentId, int sectionId)
        {
            int affected = DbHelper.ExecuteNonQuery(
                "UPDATE Progress SET ProgressId = ProgressId WHERE EnrollmentId = @EnrollmentId AND SectionId = @SectionId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                DbHelper.MakeParam("@SectionId", sectionId));

            if (affected == 0)
            {
                DbHelper.ExecuteNonQuery(
                    "INSERT INTO Progress (EnrollmentId, SectionId, VideoCompleted, PDFCompleted, QuizCompleted, IsCompleted) VALUES (@EnrollmentId, @SectionId, 0, 0, 0, 0)",
                    DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                    DbHelper.MakeParam("@SectionId", sectionId));
            }
        }

        // Handles count completed by enrollment.
        public static int CountCompletedByEnrollment(int enrollmentId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Progress WHERE EnrollmentId = @EnrollmentId AND IsCompleted = 1",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId));
            return System.Convert.ToInt32(result);
        }

        // Checks exists for section (yes/no answer).
        public static bool ExistsForSection(int sectionId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Progress WHERE SectionId = @SectionId",
                DbHelper.MakeParam("@SectionId", sectionId));
            return System.Convert.ToInt32(result) > 0;
        }
    }
}
