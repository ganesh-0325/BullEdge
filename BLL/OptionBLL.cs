using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Business rules for option (checked before anything is saved).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class OptionBLL
    {
        // Gets options by question.
        public static List<Option> GetOptionsByQuestion(int questionId)
        {
            if (questionId <= 0)
            {
                return new List<Option>();
            }
            return OptionDAL.GetOptionsByQuestion(questionId);
        }

        // Gets options for learner.
        public static List<LearnerOption> GetOptionsForLearner(int questionId)
        {
            if (questionId <= 0)
            {
                return new List<LearnerOption>();
            }
            return OptionDAL.GetOptionsForLearner(questionId);
        }

        // Gets option by id.
        public static Option GetOptionById(int optionId)
        {
            if (optionId <= 0)
            {
                return null;
            }
            return OptionDAL.GetOptionById(optionId);
        }

        // Creates a new option.
        public static int CreateOption(int questionId, string optionText, bool isCorrect, int displayOrder)
        {
            if (QuestionDAL.GetQuestionById(questionId) == null)
            {
                throw new InvalidOperationException("Question not found.");
            }

            Option option = BuildOption(0, questionId, optionText, displayOrder);

            Option created = new Option();
            created.QuestionId = questionId;
            created.OptionText = option.OptionText;
            created.IsCorrect = false;
            created.DisplayOrder = displayOrder;

            int optionId = OptionDAL.CreateOption(created);
            if (isCorrect)
            {
                SetCorrectOption(questionId, optionId);
            }
            return optionId;
        }

        // Updates option.
        public static void UpdateOption(int optionId, string optionText, int displayOrder)
        {
            Option existing = OptionDAL.GetOptionById(optionId);
            if (existing == null)
            {
                throw new InvalidOperationException("Option not found.");
            }

            Option option = BuildOption(optionId, existing.QuestionId, optionText, displayOrder);
            option.IsCorrect = existing.IsCorrect;
            OptionDAL.UpdateOption(option);
        }

        // Updates correct option.
        public static void SetCorrectOption(int questionId, int optionId)
        {
            Option option = OptionDAL.GetOptionById(optionId);
            if (option == null || option.QuestionId != questionId)
            {
                throw new InvalidOperationException("Option does not belong to this question.");
            }

            DbHelper.ExecuteInTransaction(delegate(System.Data.SqlClient.SqlConnection connection, System.Data.SqlClient.SqlTransaction transaction)
            {
                OptionDAL.SetCorrectOption(connection, transaction, optionId, questionId);
            });
        }

        // Deletes option.
        public static void DeleteOption(int optionId)
        {
            if (OptionDAL.GetOptionById(optionId) == null)
            {
                throw new InvalidOperationException("Option not found.");
            }
            OptionDAL.DeleteOption(optionId);
        }

        // Builds option.
        private static Option BuildOption(int optionId, int questionId, string optionText, int displayOrder)
        {
            string cleanText = optionText == null ? string.Empty : optionText.Trim();
            if (string.IsNullOrWhiteSpace(cleanText))
            {
                throw new ArgumentException("Option text is required.");
            }

            if (displayOrder < 0)
            {
                throw new ArgumentException("Display order cannot be negative.");
            }

            Option option = new Option();
            option.OptionId = optionId;
            option.QuestionId = questionId;
            option.OptionText = cleanText;
            option.IsCorrect = false;
            option.DisplayOrder = displayOrder;
            return option;
        }
    }
}
