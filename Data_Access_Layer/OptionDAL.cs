using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for option (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class OptionDAL
    {
        // Builds option.
        private static Option MapOption(SqlDataReader reader)
        {
            Option option = new Option();
            option.OptionId = DbHelper.GetInt32(reader, "OptionId");
            option.QuestionId = DbHelper.GetInt32(reader, "QuestionId");
            option.OptionText = DbHelper.GetString(reader, "OptionText");
            option.IsCorrect = DbHelper.GetBoolean(reader, "IsCorrect");
            option.DisplayOrder = DbHelper.GetInt32(reader, "DisplayOrder");
            return option;
        }

        // Gets options by question.
        public static List<Option> GetOptionsByQuestion(int questionId)
        {
            List<Option> options = new List<Option>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT OptionId, QuestionId, OptionText, IsCorrect, DisplayOrder FROM Options WHERE QuestionId = @QuestionId ORDER BY DisplayOrder",
                DbHelper.MakeParam("@QuestionId", questionId)))
            {
                while (reader.Read())
                {
                    options.Add(MapOption(reader));
                }
            }
            return options;
        }

        /// <summary>
        /// Learner-safe options: IsCorrect is never selected, so it can never leak to the browser.
        /// </summary>
        // Gets options for learner.
        public static List<LearnerOption> GetOptionsForLearner(int questionId)
        {
            List<LearnerOption> options = new List<LearnerOption>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT OptionId, OptionText, DisplayOrder FROM Options WHERE QuestionId = @QuestionId ORDER BY DisplayOrder",
                DbHelper.MakeParam("@QuestionId", questionId)))
            {
                while (reader.Read())
                {
                    LearnerOption option = new LearnerOption();
                    option.OptionId = DbHelper.GetInt32(reader, "OptionId");
                    option.OptionText = DbHelper.GetString(reader, "OptionText");
                    option.DisplayOrder = DbHelper.GetInt32(reader, "DisplayOrder");
                    options.Add(option);
                }
            }
            return options;
        }

        // Gets option by id.
        public static Option GetOptionById(int optionId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT OptionId, QuestionId, OptionText, IsCorrect, DisplayOrder FROM Options WHERE OptionId = @OptionId",
                DbHelper.MakeParam("@OptionId", optionId)))
            {
                if (reader.Read())
                {
                    return MapOption(reader);
                }
                return null;
            }
        }

        // Creates a new option.
        public static int CreateOption(Option option)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO Options (QuestionId, OptionText, IsCorrect, DisplayOrder) " +
                "VALUES (@QuestionId, @OptionText, @IsCorrect, @DisplayOrder); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@QuestionId", option.QuestionId),
                DbHelper.MakeParam("@OptionText", option.OptionText),
                DbHelper.MakeParam("@IsCorrect", option.IsCorrect),
                DbHelper.MakeParam("@DisplayOrder", option.DisplayOrder));
            return System.Convert.ToInt32(result);
        }

        // Updates option.
        public static void UpdateOption(Option option)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Options SET OptionText = @OptionText, IsCorrect = @IsCorrect, DisplayOrder = @DisplayOrder WHERE OptionId = @OptionId",
                DbHelper.MakeParam("@OptionText", option.OptionText),
                DbHelper.MakeParam("@IsCorrect", option.IsCorrect),
                DbHelper.MakeParam("@DisplayOrder", option.DisplayOrder),
                DbHelper.MakeParam("@OptionId", option.OptionId));
        }

        // Deletes option.
        public static void DeleteOption(int optionId)
        {
            DbHelper.ExecuteNonQuery(
                "DELETE FROM Options WHERE OptionId = @OptionId",
                DbHelper.MakeParam("@OptionId", optionId));
        }

        // Deletes correct options.
        public static void ClearCorrectOptions(int questionId)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Options SET IsCorrect = 0 WHERE QuestionId = @QuestionId",
                DbHelper.MakeParam("@QuestionId", questionId));
        }

        // Deletes correct options.
        public static void ClearCorrectOptions(SqlConnection connection, SqlTransaction transaction, int questionId)
        {
            DbHelper.ExecuteNonQuery(connection, transaction,
                "UPDATE Options SET IsCorrect = 0 WHERE QuestionId = @QuestionId",
                DbHelper.MakeParam("@QuestionId", questionId));
        }

        // Updates correct option.
        public static void SetCorrectOption(SqlConnection connection, SqlTransaction transaction, int optionId, int questionId)
        {
            DbHelper.ExecuteNonQuery(connection, transaction,
                "UPDATE Options SET IsCorrect = 0 WHERE QuestionId = @QuestionId",
                DbHelper.MakeParam("@QuestionId", questionId));
            DbHelper.ExecuteNonQuery(connection, transaction,
                "UPDATE Options SET IsCorrect = 1 WHERE OptionId = @OptionId AND QuestionId = @QuestionId",
                DbHelper.MakeParam("@OptionId", optionId),
                DbHelper.MakeParam("@QuestionId", questionId));
        }
    }
}
