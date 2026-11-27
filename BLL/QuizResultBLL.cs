using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Server-side quiz grading and result history.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class QuizResultBLL
    {
        /// <summary>
        /// Grades a quiz attempt entirely server-side. The client only submits
        /// chosen option IDs; score, pass state and completion are calculated here.
        /// </summary>
        // Handles submit quiz attempt.
        public static QuizResult SubmitQuizAttempt(int userId, int quizId, Dictionary<int, int> answers)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid user.");
            }

            Quiz quiz = QuizDAL.GetQuizById(quizId);
            if (quiz == null)
            {
                throw new InvalidOperationException("Quiz not found.");
            }

            if (answers == null)
            {
                throw new ArgumentException("No answers were submitted.");
            }

            if (!quiz.SectionId.HasValue)
            {
                throw new InvalidOperationException("Quiz not found.");
            }

            Section section = SectionDAL.GetSectionById(quiz.SectionId.Value);
            if (section == null)
            {
                throw new InvalidOperationException("Quiz section not found.");
            }

            Enrollment enrollment = EnrollmentDAL.GetByUserAndCourse(userId, section.CourseId);
            if (enrollment == null)
            {
                throw new InvalidOperationException("You are not enrolled in this course.");
            }

            if (!ProgressBLL.CanAccessSection(enrollment.EnrollmentId, section.SectionId))
            {
                throw new InvalidOperationException("Complete the previous sections first.");
            }

            List<Question> questions = QuestionDAL.GetQuestionsByQuiz(quizId);
            if (questions.Count == 0)
            {
                throw new InvalidOperationException("This quiz has no questions.");
            }

            return GradeAndSave(enrollment.EnrollmentId, quiz, questions, answers, section.SectionId);
        }

        /// <summary>
        /// Grades a final course assessment entirely server-side and, on a
        /// pass, completes the enrollment in the same transaction. A failed
        /// retry never reverts an already completed course.
        /// </summary>
        // Handles submit final assessment.
        public static QuizResult SubmitFinalAssessment(int userId, int courseId, int quizId, Dictionary<int, int> answers)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid user.");
            }

            Course course = CourseDAL.GetCourseById(courseId);
            if (course == null)
            {
                throw new InvalidOperationException("Course not found.");
            }

            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, courseId);
            if (enrollment == null)
            {
                throw new InvalidOperationException("You are not enrolled in this course.");
            }

            Quiz final = QuizDAL.GetFinalAssessmentByCourse(courseId);
            if (final == null || !final.IsActive || final.QuizId != quizId)
            {
                throw new InvalidOperationException("Final assessment not found.");
            }

            int total = SectionDAL.CountByCourse(courseId);
            int finished = ProgressDAL.CountCompletedByEnrollment(enrollment.EnrollmentId);
            if (total == 0 || finished < total)
            {
                throw new InvalidOperationException("Complete all required course sections before taking the final assessment.");
            }

            if (answers == null)
            {
                throw new ArgumentException("No answers were submitted.");
            }

            List<Question> questions = QuestionDAL.GetQuestionsByQuiz(quizId);
            if (questions.Count == 0)
            {
                throw new InvalidOperationException("This assessment has no questions.");
            }

            QuizResult result = GradeAttempt(enrollment.EnrollmentId, final, questions, answers);

            DbHelper.ExecuteInTransaction(delegate(System.Data.SqlClient.SqlConnection connection, System.Data.SqlClient.SqlTransaction transaction)
            {
                int resultId = QuizResultDAL.SaveQuizResult(connection, transaction, result);
                result.QuizResultId = resultId;

                if (result.IsPassed)
                {
                    EnrollmentDAL.MarkEnrollmentCompleted(connection, transaction, enrollment.EnrollmentId);
                }
            });

            return result;
        }

        // Grades one attempt from database answers only. Unanswered questions
        // count as incorrect; foreign option IDs throw instead of scoring.
        // Handles grade attempt.
        private static QuizResult GradeAttempt(int enrollmentId, Quiz quiz, List<Question> questions, Dictionary<int, int> answers)
        {
            int score = 0;
            int maxScore = 0;
            foreach (Question question in questions)
            {
                maxScore = maxScore + question.Points;

                if (!answers.ContainsKey(question.QuestionId))
                {
                    continue;
                }

                int chosenOptionId = answers[question.QuestionId];
                Option chosen = OptionDAL.GetOptionById(chosenOptionId);
                if (chosen == null || chosen.QuestionId != question.QuestionId)
                {
                    throw new ArgumentException("One or more submitted answers are invalid.");
                }

                if (chosen.IsCorrect)
                {
                    score = score + question.Points;
                }
            }

            bool isPassed = maxScore > 0 && ((score * 100) / maxScore) >= quiz.PassingScore;

            QuizResult result = new QuizResult();
            result.EnrollmentId = enrollmentId;
            result.QuizId = quiz.QuizId;
            result.Score = score;
            result.MaxScore = maxScore;
            result.IsPassed = isPassed;
            return result;
        }

        // Handles grade and save.
        private static QuizResult GradeAndSave(int enrollmentId, Quiz quiz, List<Question> questions, Dictionary<int, int> answers, int sectionId)
        {
            QuizResult result = GradeAttempt(enrollmentId, quiz, questions, answers);

            DbHelper.ExecuteInTransaction(delegate(System.Data.SqlClient.SqlConnection connection, System.Data.SqlClient.SqlTransaction transaction)
            {
                int resultId = QuizResultDAL.SaveQuizResult(connection, transaction, result);
                result.QuizResultId = resultId;

                if (result.IsPassed)
                {
                    ProgressDAL.MarkQuizComplete(connection, transaction, enrollmentId, sectionId);
                    ProgressDAL.MarkSectionCompleted(connection, transaction, enrollmentId, sectionId);
                }
            });

            return result;
        }

        // Gets quiz result.
        public static QuizResult GetQuizResult(int userId, int quizResultId)
        {
            if (userId <= 0 || quizResultId <= 0)
            {
                return null;
            }

            // Ownership: only return results earned by the caller's own enrollments.
            List<QuizResult> ownResults = QuizResultDAL.GetQuizResultsByUser(userId);
            foreach (QuizResult result in ownResults)
            {
                if (result.QuizResultId == quizResultId)
                {
                    return result;
                }
            }
            return null;
        }

        // Gets quiz results by user.
        public static List<QuizResult> GetQuizResultsByUser(int userId)
        {
            if (userId <= 0)
            {
                return new List<QuizResult>();
            }
            return QuizResultDAL.GetQuizResultsByUser(userId);
        }

        // Gets best quiz result.
        public static QuizResult GetBestQuizResult(int userId, int quizId)
        {
            if (userId <= 0 || quizId <= 0)
            {
                return null;
            }
            return QuizResultDAL.GetBestQuizResult(userId, quizId);
        }

        // Gets attempt count.
        public static int GetAttemptCount(int userId, int quizId)
        {
            if (userId <= 0 || quizId <= 0)
            {
                return 0;
            }
            return QuizResultDAL.GetAttemptCount(userId, quizId);
        }

        // Handles quiz result exists.
        public static bool QuizResultExists(int quizResultId)
        {
            if (quizResultId <= 0)
            {
                return false;
            }
            return QuizResultDAL.GetQuizResult(quizResultId) != null;
        }

        // Gets user quiz attempts.
        public static List<QuizResult> GetUserQuizAttempts(int userId, int quizId)
        {
            List<QuizResult> attempts = new List<QuizResult>();
            if (userId <= 0 || quizId <= 0)
            {
                return attempts;
            }
            // Only rows earned through the caller's own enrollments qualify.
            foreach (QuizResult result in QuizResultDAL.GetQuizResultsByUser(userId))
            {
                if (result.QuizId == quizId)
                {
                    attempts.Add(result);
                }
            }
            return attempts;
        }
    }
}
