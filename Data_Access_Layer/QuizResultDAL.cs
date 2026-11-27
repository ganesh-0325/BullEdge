using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for quiz result (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class QuizResultDAL
    {
        // Builds result.
        private static QuizResult MapResult(SqlDataReader reader)
        {
            QuizResult result = new QuizResult();
            result.QuizResultId = DbHelper.GetInt32(reader, "QuizResultId");
            result.EnrollmentId = DbHelper.GetInt32(reader, "EnrollmentId");
            result.QuizId = DbHelper.GetInt32(reader, "QuizId");
            result.Score = DbHelper.GetInt32(reader, "Score");
            result.MaxScore = DbHelper.GetInt32(reader, "MaxScore");
            result.IsPassed = DbHelper.GetBoolean(reader, "IsPassed");
            result.AttemptedAt = DbHelper.GetDateTime(reader, "AttemptedAt");
            return result;
        }

        // Creates a new quiz result.
        public static int SaveQuizResult(QuizResult result)
        {
            object id = DbHelper.ExecuteScalar(
                "INSERT INTO QuizResults (EnrollmentId, QuizId, Score, MaxScore, IsPassed, AttemptedAt) " +
                "VALUES (@EnrollmentId, @QuizId, @Score, @MaxScore, @IsPassed, GETUTCDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@EnrollmentId", result.EnrollmentId),
                DbHelper.MakeParam("@QuizId", result.QuizId),
                DbHelper.MakeParam("@Score", result.Score),
                DbHelper.MakeParam("@MaxScore", result.MaxScore),
                DbHelper.MakeParam("@IsPassed", result.IsPassed));
            return System.Convert.ToInt32(id);
        }

        // Creates a new quiz result.
        public static int SaveQuizResult(SqlConnection connection, SqlTransaction transaction, QuizResult result)
        {
            object id = DbHelper.ExecuteScalar(connection, transaction,
                "INSERT INTO QuizResults (EnrollmentId, QuizId, Score, MaxScore, IsPassed, AttemptedAt) " +
                "VALUES (@EnrollmentId, @QuizId, @Score, @MaxScore, @IsPassed, GETUTCDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@EnrollmentId", result.EnrollmentId),
                DbHelper.MakeParam("@QuizId", result.QuizId),
                DbHelper.MakeParam("@Score", result.Score),
                DbHelper.MakeParam("@MaxScore", result.MaxScore),
                DbHelper.MakeParam("@IsPassed", result.IsPassed));
            return System.Convert.ToInt32(id);
        }

        // Gets quiz result.
        public static QuizResult GetQuizResult(int quizResultId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT QuizResultId, EnrollmentId, QuizId, Score, MaxScore, IsPassed, AttemptedAt FROM QuizResults WHERE QuizResultId = @QuizResultId",
                DbHelper.MakeParam("@QuizResultId", quizResultId)))
            {
                if (reader.Read())
                {
                    return MapResult(reader);
                }
                return null;
            }
        }

        // Gets quiz results by user.
        public static List<QuizResult> GetQuizResultsByUser(int userId)
        {
            List<QuizResult> results = new List<QuizResult>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT R.QuizResultId, R.EnrollmentId, R.QuizId, R.Score, R.MaxScore, R.IsPassed, R.AttemptedAt " +
                "FROM QuizResults R INNER JOIN Enrollments E ON R.EnrollmentId = E.EnrollmentId " +
                "WHERE E.UserId = @UserId ORDER BY R.AttemptedAt DESC",
                DbHelper.MakeParam("@UserId", userId)))
            {
                while (reader.Read())
                {
                    results.Add(MapResult(reader));
                }
            }
            return results;
        }

        // Gets best quiz result.
        public static QuizResult GetBestQuizResult(int userId, int quizId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT TOP 1 R.QuizResultId, R.EnrollmentId, R.QuizId, R.Score, R.MaxScore, R.IsPassed, R.AttemptedAt " +
                "FROM QuizResults R INNER JOIN Enrollments E ON R.EnrollmentId = E.EnrollmentId " +
                "WHERE E.UserId = @UserId AND R.QuizId = @QuizId ORDER BY R.Score DESC, R.AttemptedAt DESC",
                DbHelper.MakeParam("@UserId", userId),
                DbHelper.MakeParam("@QuizId", quizId)))
            {
                if (reader.Read())
                {
                    return MapResult(reader);
                }
                return null;
            }
        }

        // Gets best result for enrollment.
        public static QuizResult GetBestResultForEnrollment(int enrollmentId, int quizId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT TOP 1 QuizResultId, EnrollmentId, QuizId, Score, MaxScore, IsPassed, AttemptedAt " +
                "FROM QuizResults WHERE EnrollmentId = @EnrollmentId AND QuizId = @QuizId ORDER BY Score DESC, AttemptedAt DESC",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId),
                DbHelper.MakeParam("@QuizId", quizId)))
            {
                if (reader.Read())
                {
                    return MapResult(reader);
                }
                return null;
            }
        }

        // Gets attempt count.
        public static int GetAttemptCount(int userId, int quizId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM QuizResults R INNER JOIN Enrollments E ON R.EnrollmentId = E.EnrollmentId " +
                "WHERE E.UserId = @UserId AND R.QuizId = @QuizId",
                DbHelper.MakeParam("@UserId", userId),
                DbHelper.MakeParam("@QuizId", quizId));
            return System.Convert.ToInt32(result);
        }
    }
}
