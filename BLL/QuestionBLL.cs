using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Business rules for question (checked before anything is saved).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class QuestionBLL
    {
        // Gets questions by quiz.
        public static List<Question> GetQuestionsByQuiz(int quizId)
        {
            if (quizId <= 0)
            {
                return new List<Question>();
            }
            return QuestionDAL.GetQuestionsByQuiz(quizId);
        }

        // Gets question by id.
        public static Question GetQuestionById(int questionId)
        {
            if (questionId <= 0)
            {
                return null;
            }
            return QuestionDAL.GetQuestionById(questionId);
        }

        // Gets all questions by quiz.
        public static List<Question> GetAllQuestionsByQuiz(int quizId)
        {
            if (quizId <= 0)
            {
                return new List<Question>();
            }
            return QuestionDAL.GetAllQuestionsByQuiz(quizId);
        }

        // Creates a new question.
        public static int CreateQuestion(int quizId, string questionText, int points, int displayOrder)
        {
            if (QuizDAL.GetQuizById(quizId) == null)
            {
                throw new InvalidOperationException("Quiz not found.");
            }

            Question question = BuildQuestion(0, quizId, questionText, points, displayOrder);
            return QuestionDAL.CreateQuestion(question);
        }

        // Updates question.
        public static void UpdateQuestion(int questionId, string questionText, int points, int displayOrder)
        {
            if (QuestionDAL.GetQuestionById(questionId) == null)
            {
                throw new InvalidOperationException("Question not found.");
            }

            Question existing = QuestionDAL.GetQuestionById(questionId);
            Question question = BuildQuestion(questionId, existing.QuizId, questionText, points, displayOrder);
            QuestionDAL.UpdateQuestion(question);
        }

        // Deletes question.
        public static void DeleteQuestion(int questionId)
        {
            if (QuestionDAL.GetQuestionById(questionId) == null)
            {
                throw new InvalidOperationException("Question not found.");
            }
            QuestionDAL.DeleteQuestion(questionId);
        }

        // Updates question active status.
        public static void SetQuestionActiveStatus(int questionId, bool isActive)
        {
            if (QuestionDAL.GetQuestionById(questionId) == null)
            {
                throw new InvalidOperationException("Question not found.");
            }
            QuestionDAL.SetQuestionActiveStatus(questionId, isActive);
        }

        // Builds question.
        private static Question BuildQuestion(int questionId, int quizId, string questionText, int points, int displayOrder)
        {
            string cleanText = questionText == null ? string.Empty : questionText.Trim();
            if (string.IsNullOrWhiteSpace(cleanText))
            {
                throw new ArgumentException("Question text is required.");
            }

            if (points <= 0)
            {
                throw new ArgumentException("Question marks must be greater than zero.");
            }

            if (displayOrder < 0)
            {
                throw new ArgumentException("Display order cannot be negative.");
            }

            Question question = new Question();
            question.QuestionId = questionId;
            question.QuizId = quizId;
            question.QuestionText = cleanText;
            question.Points = points;
            question.DisplayOrder = displayOrder;
            return question;
        }
    }
}
