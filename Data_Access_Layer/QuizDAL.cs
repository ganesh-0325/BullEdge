using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for quiz (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class QuizDAL
    {
        // Builds quiz.
        private static Quiz MapQuiz(SqlDataReader reader)
        {
            Quiz quiz = new Quiz();
            quiz.QuizId = DbHelper.GetInt32(reader, "QuizId");
            quiz.SectionId = DbHelper.GetNullableInt32(reader, "SectionId");
            quiz.CourseId = DbHelper.GetNullableInt32(reader, "CourseId");
            quiz.Title = DbHelper.GetString(reader, "Title");
            quiz.Description = DbHelper.GetString(reader, "Description");
            quiz.PassingScore = DbHelper.GetInt32(reader, "PassingScore");
            quiz.IsActive = DbHelper.GetBoolean(reader, "IsActive");
            return quiz;
        }

        // Gets quiz by section.
        public static Quiz GetQuizBySection(int sectionId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT QuizId, SectionId, CourseId, Title, Description, PassingScore, IsActive FROM Quizzes WHERE SectionId = @SectionId AND IsActive = 1",
                DbHelper.MakeParam("@SectionId", sectionId)))
            {
                if (reader.Read())
                {
                    return MapQuiz(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets by section.
        public static Quiz GetBySection(int sectionId)
        {
            return GetQuizBySection(sectionId);
        }

        // Gets section quiz any status.
        public static Quiz GetSectionQuizAnyStatus(int sectionId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT QuizId, SectionId, CourseId, Title, Description, PassingScore, IsActive FROM Quizzes WHERE SectionId = @SectionId",
                DbHelper.MakeParam("@SectionId", sectionId)))
            {
                if (reader.Read())
                {
                    return MapQuiz(reader);
                }
                return null;
            }
        }

        // Gets quiz by id.
        public static Quiz GetQuizById(int quizId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT QuizId, SectionId, CourseId, Title, Description, PassingScore, IsActive FROM Quizzes WHERE QuizId = @QuizId",
                DbHelper.MakeParam("@QuizId", quizId)))
            {
                if (reader.Read())
                {
                    return MapQuiz(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets one row by its ID.
        public static Quiz GetById(int quizId)
        {
            return GetQuizById(quizId);
        }

        // Creates a new quiz.
        public static int CreateQuiz(Quiz quiz)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO Quizzes (SectionId, CourseId, Title, Description, PassingScore, IsActive) " +
                "VALUES (@SectionId, @CourseId, @Title, @Description, @PassingScore, 1); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@SectionId", (object)quiz.SectionId),
                DbHelper.MakeParam("@CourseId", (object)quiz.CourseId),
                DbHelper.MakeParam("@Title", quiz.Title),
                DbHelper.MakeParam("@Description", (object)quiz.Description),
                DbHelper.MakeParam("@PassingScore", quiz.PassingScore));
            return System.Convert.ToInt32(result);
        }

        // Updates quiz.
        public static void UpdateQuiz(Quiz quiz)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Quizzes SET Title = @Title, Description = @Description, PassingScore = @PassingScore WHERE QuizId = @QuizId",
                DbHelper.MakeParam("@Title", quiz.Title),
                DbHelper.MakeParam("@Description", (object)quiz.Description),
                DbHelper.MakeParam("@PassingScore", quiz.PassingScore),
                DbHelper.MakeParam("@QuizId", quiz.QuizId));
        }

        /// <summary>
        /// The course-level final assessment, if one exists and is active.
        /// Section quizzes always carry a SectionId, so they never match.
        /// </summary>
        // Gets final assessment by course.
        public static Quiz GetFinalAssessmentByCourse(int courseId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT QuizId, SectionId, CourseId, Title, Description, PassingScore, IsActive FROM Quizzes WHERE CourseId = @CourseId AND SectionId IS NULL AND IsActive = 1",
                DbHelper.MakeParam("@CourseId", courseId)))
            {
                if (reader.Read())
                {
                    return MapQuiz(reader);
                }
                return null;
            }
        }

        // Updates quiz active status.
        public static void SetQuizActiveStatus(int quizId, bool isActive)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Quizzes SET IsActive = @IsActive WHERE QuizId = @QuizId",
                DbHelper.MakeParam("@IsActive", isActive),
                DbHelper.MakeParam("@QuizId", quizId));
        }
    }
}
