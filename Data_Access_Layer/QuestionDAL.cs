using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for question (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class QuestionDAL
    {
        // Builds question.
        private static Question MapQuestion(SqlDataReader reader)
        {
            Question question = new Question();
            question.QuestionId = DbHelper.GetInt32(reader, "QuestionId");
            question.QuizId = DbHelper.GetInt32(reader, "QuizId");
            question.QuestionText = DbHelper.GetString(reader, "QuestionText");
            question.Points = DbHelper.GetInt32(reader, "Points");
            question.DisplayOrder = DbHelper.GetInt32(reader, "DisplayOrder");
            question.IsActive = DbHelper.GetBoolean(reader, "IsActive");
            return question;
        }

        // Gets questions by quiz.
        public static List<Question> GetQuestionsByQuiz(int quizId)
        {
            List<Question> questions = new List<Question>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT QuestionId, QuizId, QuestionText, Points, DisplayOrder, IsActive FROM Questions WHERE QuizId = @QuizId AND IsActive = 1 ORDER BY DisplayOrder",
                DbHelper.MakeParam("@QuizId", quizId)))
            {
                while (reader.Read())
                {
                    questions.Add(MapQuestion(reader));
                }
            }
            return questions;
        }

        // Gets all questions by quiz.
        public static List<Question> GetAllQuestionsByQuiz(int quizId)
        {
            List<Question> questions = new List<Question>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT QuestionId, QuizId, QuestionText, Points, DisplayOrder, IsActive FROM Questions WHERE QuizId = @QuizId ORDER BY DisplayOrder",
                DbHelper.MakeParam("@QuizId", quizId)))
            {
                while (reader.Read())
                {
                    questions.Add(MapQuestion(reader));
                }
            }
            return questions;
        }

        // Gets question by id.
        public static Question GetQuestionById(int questionId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT QuestionId, QuizId, QuestionText, Points, DisplayOrder, IsActive FROM Questions WHERE QuestionId = @QuestionId",
                DbHelper.MakeParam("@QuestionId", questionId)))
            {
                if (reader.Read())
                {
                    return MapQuestion(reader);
                }
                return null;
            }
        }

        // Creates a new question.
        public static int CreateQuestion(Question question)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO Questions (QuizId, QuestionText, Points, DisplayOrder, IsActive) " +
                "VALUES (@QuizId, @QuestionText, @Points, @DisplayOrder, 1); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@QuizId", question.QuizId),
                DbHelper.MakeParam("@QuestionText", question.QuestionText),
                DbHelper.MakeParam("@Points", question.Points),
                DbHelper.MakeParam("@DisplayOrder", question.DisplayOrder));
            return System.Convert.ToInt32(result);
        }

        // Updates question.
        public static void UpdateQuestion(Question question)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Questions SET QuestionText = @QuestionText, Points = @Points, DisplayOrder = @DisplayOrder WHERE QuestionId = @QuestionId",
                DbHelper.MakeParam("@QuestionText", question.QuestionText),
                DbHelper.MakeParam("@Points", question.Points),
                DbHelper.MakeParam("@DisplayOrder", question.DisplayOrder),
                DbHelper.MakeParam("@QuestionId", question.QuestionId));
        }

        // Deletes question.
        public static void DeleteQuestion(int questionId)
        {
            DbHelper.ExecuteInTransaction(delegate(SqlConnection connection, SqlTransaction transaction)
            {
                DbHelper.ExecuteNonQuery(connection, transaction,
                    "DELETE FROM Options WHERE QuestionId = @QuestionId",
                    DbHelper.MakeParam("@QuestionId", questionId));
                DbHelper.ExecuteNonQuery(connection, transaction,
                    "DELETE FROM Questions WHERE QuestionId = @QuestionId",
                    DbHelper.MakeParam("@QuestionId", questionId));
            });
        }

        // Updates question active status.
        public static void SetQuestionActiveStatus(int questionId, bool isActive)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Questions SET IsActive = @IsActive WHERE QuestionId = @QuestionId",
                DbHelper.MakeParam("@IsActive", isActive),
                DbHelper.MakeParam("@QuestionId", questionId));
        }
    }
}
