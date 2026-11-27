using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Quiz access gates and final-assessment rules.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class QuizBLL
    {
        // Gets quiz by section.
        public static Quiz GetQuizBySection(int sectionId)
        {
            if (sectionId <= 0)
            {
                return null;
            }
            return QuizDAL.GetQuizBySection(sectionId);
        }

        // Gets quiz by id.
        public static Quiz GetQuizById(int quizId)
        {
            if (quizId <= 0)
            {
                return null;
            }
            return QuizDAL.GetQuizById(quizId);
        }

        // Gets section quiz any status.
        public static Quiz GetSectionQuizAnyStatus(int sectionId)
        {
            if (sectionId <= 0)
            {
                return null;
            }
            return QuizDAL.GetSectionQuizAnyStatus(sectionId);
        }

        // Handles quiz exists.
        public static bool QuizExists(int quizId)
        {
            return GetQuizById(quizId) != null;
        }

        // Creates a new quiz.
        public static int CreateQuiz(int sectionId, string title, string description, int passingScore)
        {
            if (SectionDAL.GetSectionById(sectionId) == null)
            {
                throw new InvalidOperationException("Section not found.");
            }

            Quiz quiz = BuildQuiz(0, sectionId, title, description, passingScore);
            return QuizDAL.CreateQuiz(quiz);
        }

        // Updates quiz.
        public static void UpdateQuiz(int quizId, string title, string description, int passingScore)
        {
            Quiz existing = QuizDAL.GetQuizById(quizId);
            if (existing == null || !existing.SectionId.HasValue)
            {
                throw new InvalidOperationException("Quiz not found.");
            }

            Quiz quiz = BuildQuiz(quizId, existing.SectionId.Value, title, description, passingScore);
            QuizDAL.UpdateQuiz(quiz);
        }

        // Updates quiz active status.
        public static void SetQuizActiveStatus(int quizId, bool isActive)
        {
            if (QuizDAL.GetQuizById(quizId) == null)
            {
                throw new InvalidOperationException("Quiz not found.");
            }
            QuizDAL.SetQuizActiveStatus(quizId, isActive);
        }

        // Creates a new final assessment.
        public static int CreateFinalAssessment(int courseId, string title, string description, int passingScore)
        {
            if (CourseDAL.GetCourseById(courseId) == null)
            {
                throw new InvalidOperationException("Course not found.");
            }

            if (QuizDAL.GetFinalAssessmentByCourse(courseId) != null)
            {
                throw new InvalidOperationException("This course already has a final assessment.");
            }

            Quiz quiz = BuildFinalQuiz(0, courseId, title, description, passingScore);
            return QuizDAL.CreateQuiz(quiz);
        }

        // Updates final assessment.
        public static void UpdateFinalAssessment(int quizId, string title, string description, int passingScore)
        {
            Quiz existing = QuizDAL.GetQuizById(quizId);
            if (existing == null || existing.SectionId.HasValue || !existing.CourseId.HasValue)
            {
                throw new InvalidOperationException("Final assessment not found.");
            }

            Quiz quiz = BuildFinalQuiz(quizId, existing.CourseId.Value, title, description, passingScore);
            quiz.SectionId = null;
            QuizDAL.UpdateQuiz(quiz);
        }

        /// <summary>
        /// Learner-safe question list. Options for display must come from
        /// OptionBLL.GetOptionsForLearner so IsCorrect never reaches the page.
        /// </summary>
        // Gets questions for learner.
        public static List<Question> GetQuestionsForLearner(int quizId)
        {
            if (quizId <= 0)
            {
                return new List<Question>();
            }
            return QuestionDAL.GetQuestionsByQuiz(quizId);
        }

        // Gets options for learner.
        public static List<LearnerOption> GetOptionsForLearner(int questionId)
        {
            return OptionBLL.GetOptionsForLearner(questionId);
        }

        /// <summary>
        /// Full server-side gate for opening a quiz: existence, active flag,
        /// section/course validity, enrollment, unlock state and completed
        /// video/reading resources. Throws friendly errors otherwise.
        /// </summary>
        // Makes sure quiz access is valid.
        public static Quiz ValidateQuizAccess(int userId, int quizId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid user.");
            }

            Quiz quiz = QuizDAL.GetQuizById(quizId);
            if (quiz == null || !quiz.IsActive)
            {
                throw new InvalidOperationException("Quiz not found.");
            }

            // Course-level final assessments use a different entry point.
            if (!quiz.SectionId.HasValue)
            {
                throw new InvalidOperationException("Quiz not found.");
            }

            Section section = SectionDAL.GetSectionById(quiz.SectionId.Value);
            if (section == null)
            {
                throw new InvalidOperationException("Quiz section not found.");
            }

            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, section.CourseId);
            if (enrollment == null)
            {
                throw new InvalidOperationException("You are not enrolled in this course.");
            }

            if (!ProgressBLL.IsSectionUnlocked(userId, section.SectionId))
            {
                throw new InvalidOperationException("This section is locked. Complete the previous section to continue.");
            }

            SectionProgress status = ProgressBLL.GetSectionProgress(userId, section.SectionId);
            if (status.VideoRequired && !status.VideoDone)
            {
                throw new InvalidOperationException("Complete the video first.");
            }
            if (status.PdfRequired && !status.PdfDone)
            {
                throw new InvalidOperationException("Complete the reading first.");
            }

            return quiz;
        }

        /// <summary>
        /// Full server-side gate for opening a course final assessment:
        /// enrollment, every section complete, and an active assessment.
        /// Throws friendly errors otherwise.
        /// </summary>
        // Makes sure final assessment access is valid.
        public static Quiz ValidateFinalAssessmentAccess(int userId, int courseId)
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

            int total = SectionDAL.CountByCourse(courseId);
            int finished = ProgressDAL.CountCompletedByEnrollment(enrollment.EnrollmentId);
            if (total == 0 || finished < total)
            {
                throw new InvalidOperationException("Complete all required course sections before taking the final assessment.");
            }

            Quiz final = QuizDAL.GetFinalAssessmentByCourse(courseId);
            if (final == null || !final.IsActive)
            {
                throw new InvalidOperationException("Final assessment not found.");
            }

            return final;
        }

        // Gets final assessment by course.
        public static Quiz GetFinalAssessmentByCourse(int courseId)
        {
            if (courseId <= 0)
            {
                return null;
            }
            return QuizDAL.GetFinalAssessmentByCourse(courseId);
        }

        // Builds final quiz.
        private static Quiz BuildFinalQuiz(int quizId, int courseId, string title, string description, int passingScore)
        {
            string cleanTitle = title == null ? string.Empty : title.Trim();
            if (string.IsNullOrWhiteSpace(cleanTitle))
            {
                throw new ArgumentException("Quiz title is required.");
            }

            if (passingScore < 0)
            {
                throw new ArgumentException("Passing score cannot be negative.");
            }

            Quiz quiz = new Quiz();
            quiz.QuizId = quizId;
            quiz.SectionId = null;
            quiz.CourseId = courseId;
            quiz.Title = cleanTitle;
            quiz.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            quiz.PassingScore = passingScore;
            return quiz;
        }

        // Builds quiz.
        private static Quiz BuildQuiz(int quizId, int sectionId, string title, string description, int passingScore)
        {
            string cleanTitle = title == null ? string.Empty : title.Trim();
            if (string.IsNullOrWhiteSpace(cleanTitle))
            {
                throw new ArgumentException("Quiz title is required.");
            }

            if (passingScore < 0)
            {
                throw new ArgumentException("Passing score cannot be negative.");
            }

            Quiz quiz = new Quiz();
            quiz.QuizId = quizId;
            quiz.SectionId = sectionId;
            quiz.Title = cleanTitle;
            quiz.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            quiz.PassingScore = passingScore;
            return quiz;
        }
    }
}
