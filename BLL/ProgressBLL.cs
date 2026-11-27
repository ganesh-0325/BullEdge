using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Learning rules: unlocks, completion percent, final readiness.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class ProgressBLL
    {
        // Gets progress.
        public static Progress GetProgress(int userId, int sectionId)
        {
            if (userId <= 0 || sectionId <= 0)
            {
                return null;
            }
            return ProgressDAL.GetProgressByUserSection(userId, sectionId);
        }

        // Gets course progress.
        public static List<Progress> GetCourseProgress(int userId, int courseId)
        {
            if (userId <= 0 || courseId <= 0)
            {
                return new List<Progress>();
            }
            return ProgressDAL.GetCourseProgress(userId, courseId);
        }

        // Gets enrollment progress.
        public static List<Progress> GetEnrollmentProgress(int enrollmentId)
        {
            if (enrollmentId <= 0)
            {
                return new List<Progress>();
            }
            return ProgressDAL.GetByEnrollment(enrollmentId);
        }

        // Handles complete section.
        public static void CompleteSection(int userId, int sectionId)
        {
            // Completion is only possible through verified learning activities.
            // The section, its requirements and the enrollment are all
            // resolved server-side; nothing comes from the browser.
            SectionProgress status = GetSectionProgress(userId, sectionId);

            if (status.IsCompleted)
            {
                return;
            }

            if (!status.IsUnlocked)
            {
                throw new InvalidOperationException("This section is locked. Complete the previous section to continue.");
            }

            if (!status.CanComplete)
            {
                throw new InvalidOperationException(MissingRequirementsMessage(status));
            }

            ProgressDAL.MarkSectionCompleted(status.EnrollmentId, sectionId);

            if (GetCourseProgressPercent(status.EnrollmentId) >= 100)
            {
                EnrollmentDAL.MarkEnrollmentCompleted(status.EnrollmentId);
            }
        }

        // Updates video progress.
        public static void UpdateVideoProgress(int userId, int videoId)
        {
            Video video = VideoDAL.GetVideoById(videoId);
            if (video == null)
            {
                throw new InvalidOperationException("Video not found.");
            }

            Enrollment enrollment = ResolveEnrollment(userId, video.SectionId);
            ProgressDAL.TouchSection(enrollment.EnrollmentId, video.SectionId);
        }

        // Updates p d f progress.
        public static void UpdatePDFProgress(int userId, int pdfResourceId)
        {
            PDFResource resource = PDFResourceDAL.GetPDFResourceById(pdfResourceId);
            if (resource == null)
            {
                throw new InvalidOperationException("Resource not found.");
            }

            Enrollment enrollment = ResolveEnrollment(userId, resource.SectionId);
            ProgressDAL.TouchSection(enrollment.EnrollmentId, resource.SectionId);
        }

        // Updates quiz progress.
        public static void UpdateQuizProgress(int userId, int quizId)
        {
            Quiz quiz = QuizDAL.GetQuizById(quizId);
            if (quiz == null || !quiz.SectionId.HasValue)
            {
                throw new InvalidOperationException("Quiz not found.");
            }

            Enrollment enrollment = ResolveEnrollment(userId, quiz.SectionId.Value);
            ProgressDAL.TouchSection(enrollment.EnrollmentId, quiz.SectionId.Value);
        }

        // Checks can access section (yes/no answer).
        public static bool CanAccessSection(int enrollmentId, int sectionId)
        {
            Enrollment enrollment = EnrollmentDAL.GetEnrollmentById(enrollmentId);
            if (enrollment == null)
            {
                return false;
            }

            Section target = SectionDAL.GetSectionById(sectionId);
            if (target == null || target.CourseId != enrollment.CourseId)
            {
                return false;
            }

            List<Section> sections = SectionDAL.GetSectionsByCourse(enrollment.CourseId);
            List<Progress> progressItems = ProgressDAL.GetByEnrollment(enrollmentId);

            foreach (Section section in sections)
            {
                if (section.DisplayOrder >= target.DisplayOrder)
                {
                    break;
                }

                bool completed = false;
                foreach (Progress progress in progressItems)
                {
                    if (progress.SectionId == section.SectionId && progress.IsCompleted)
                    {
                        completed = true;
                        break;
                    }
                }

                if (!completed)
                {
                    return false;
                }
            }

            return true;
        }

        // Checks is section completed (yes/no answer).
        public static bool IsSectionCompleted(int userId, int sectionId)
        {
            return GetProgress(userId, sectionId) != null && GetProgress(userId, sectionId).IsCompleted;
        }

        // Gets completion percentage.
        public static int GetCompletionPercentage(int userId, int courseId)
        {
            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, courseId);
            if (enrollment == null)
            {
                return 0;
            }
            return GetCourseProgressPercent(enrollment.EnrollmentId);
        }

        // Gets course progress percent.
        public static int GetCourseProgressPercent(int enrollmentId)
        {
            Enrollment enrollment = EnrollmentDAL.GetEnrollmentById(enrollmentId);
            if (enrollment == null)
            {
                return 0;
            }

            int total = SectionDAL.CountByCourse(enrollment.CourseId);
            if (total == 0)
            {
                return 0;
            }

            int completed = ProgressDAL.CountCompletedByEnrollment(enrollmentId);
            if (completed > total)
            {
                completed = total;
            }

            return (completed * 100) / total;
        }

        /// <summary>
        /// Returns the first incomplete section of a course in display order,
        /// or null when every section is complete. Drives Continue Learning.
        /// </summary>
        // Gets next section.
        public static Section GetNextSection(int userId, int courseId)
        {
            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, courseId);
            if (enrollment == null)
            {
                return null;
            }

            List<Section> sections = SectionDAL.GetSectionsByCourse(courseId);
            List<Progress> items = ProgressDAL.GetByEnrollment(enrollment.EnrollmentId);

            foreach (Section section in sections)
            {
                bool completed = false;
                foreach (Progress progress in items)
                {
                    if (progress.SectionId == section.SectionId && progress.IsCompleted)
                    {
                        completed = true;
                        break;
                    }
                }
                if (!completed)
                {
                    return section;
                }
            }

            return null;
        }

        /// <summary>
        /// Builds the full learning state of one section for one learner:
        /// unlock state, required activities and whether completion is allowed.
        /// </summary>
        // Gets section progress.
        public static SectionProgress GetSectionProgress(int userId, int sectionId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid user.");
            }

            Section section = SectionDAL.GetSectionById(sectionId);
            if (section == null)
            {
                throw new InvalidOperationException("Section not found.");
            }

            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, section.CourseId);
            if (enrollment == null)
            {
                throw new InvalidOperationException("You are not enrolled in this course.");
            }

            Progress row = ProgressDAL.GetByEnrollmentAndSection(enrollment.EnrollmentId, sectionId);
            Quiz quiz = QuizDAL.GetQuizBySection(sectionId);

            SectionProgress status = new SectionProgress();
            status.EnrollmentId = enrollment.EnrollmentId;
            status.SectionId = sectionId;
            status.IsCompleted = row != null && row.IsCompleted;
            status.IsUnlocked = IsSectionUnlocked(userId, sectionId);
            status.VideoRequired = VideoDAL.GetVideosBySection(sectionId).Count > 0;
            status.VideoDone = row != null && row.VideoCompleted;
            status.PdfRequired = PDFResourceDAL.GetPDFResourcesBySection(sectionId).Count > 0;
            status.PdfDone = row != null && row.PDFCompleted;
            status.QuizRequired = quiz != null;
            status.QuizPassed = false;

            if (quiz != null)
            {
                QuizResult best = QuizResultDAL.GetBestResultForEnrollment(enrollment.EnrollmentId, quiz.QuizId);
                status.QuizPassed = best != null && best.IsPassed;
            }

            status.CanComplete = status.IsUnlocked && !status.IsCompleted
                && (!status.VideoRequired || status.VideoDone)
                && (!status.PdfRequired || status.PdfDone)
                && (!status.QuizRequired || status.QuizPassed);

            return status;
        }

        /// <summary>
        /// A section is unlocked when it is the first section of the course,
        /// or when the previous section by display order is completed.
        /// Never derived from client-side values.
        /// </summary>
        // Checks is section unlocked (yes/no answer).
        public static bool IsSectionUnlocked(int userId, int sectionId)
        {
            if (userId <= 0)
            {
                return false;
            }

            Section target = SectionDAL.GetSectionById(sectionId);
            if (target == null)
            {
                return false;
            }

            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, target.CourseId);
            if (enrollment == null)
            {
                return false;
            }

            List<Section> sections = SectionDAL.GetSectionsByCourse(target.CourseId);
            if (sections.Count == 0)
            {
                return false;
            }

            int firstOrder = sections[0].DisplayOrder;
            foreach (Section section in sections)
            {
                if (section.DisplayOrder < firstOrder)
                {
                    firstOrder = section.DisplayOrder;
                }
            }

            if (target.DisplayOrder <= firstOrder)
            {
                return true;
            }

            Section previous = null;
            foreach (Section section in sections)
            {
                if (section.DisplayOrder < target.DisplayOrder
                    && (previous == null || section.DisplayOrder > previous.DisplayOrder))
                {
                    previous = section;
                }
            }

            if (previous == null)
            {
                return true;
            }

            Progress row = ProgressDAL.GetByEnrollmentAndSection(enrollment.EnrollmentId, previous.SectionId);
            return row != null && row.IsCompleted;
        }

        // Updates video complete.
        public static void MarkVideoComplete(int userId, int sectionId)
        {
            Enrollment enrollment = ResolveEnrollment(userId, sectionId);
            if (VideoDAL.GetVideosBySection(sectionId).Count == 0)
            {
                throw new InvalidOperationException("This section has no video.");
            }
            ProgressDAL.MarkVideoComplete(enrollment.EnrollmentId, sectionId);
        }

        // Updates p d f complete.
        public static void MarkPDFComplete(int userId, int sectionId)
        {
            Enrollment enrollment = ResolveEnrollment(userId, sectionId);
            if (PDFResourceDAL.GetPDFResourcesBySection(sectionId).Count == 0)
            {
                throw new InvalidOperationException("This section has no reading resource.");
            }

            // Learning order is enforced server-side: reading unlocks only
            // after the section video is complete (when a video exists).
            if (VideoDAL.GetVideosBySection(sectionId).Count > 0)
            {
                Progress row = ProgressDAL.GetByEnrollmentAndSection(enrollment.EnrollmentId, sectionId);
                if (row == null || !row.VideoCompleted)
                {
                    throw new InvalidOperationException("Complete the video first.");
                }
            }

            ProgressDAL.MarkPDFComplete(enrollment.EnrollmentId, sectionId);
        }

        // Updates quiz complete.
        public static void MarkQuizComplete(int userId, int sectionId)
        {
            Enrollment enrollment = ResolveEnrollment(userId, sectionId);
            Quiz quiz = QuizDAL.GetQuizBySection(sectionId);
            if (quiz == null)
            {
                throw new InvalidOperationException("This section has no quiz.");
            }

            QuizResult best = QuizResultDAL.GetBestResultForEnrollment(enrollment.EnrollmentId, quiz.QuizId);
            if (best == null || !best.IsPassed)
            {
                throw new InvalidOperationException("Pass the quiz first.");
            }
            ProgressDAL.MarkQuizComplete(enrollment.EnrollmentId, sectionId);
        }

        /// <summary>
        /// The learner's current position: first incomplete section,
        /// or null when the course is fully complete.
        /// </summary>
        // Gets current section.
        public static Section GetCurrentSection(int userId, int courseId)
        {
            return GetNextSection(userId, courseId);
        }

        // Handles missing requirements message.
        private static string MissingRequirementsMessage(SectionProgress status)
        {
            if (status.VideoRequired && !status.VideoDone)
            {
                return "Complete the video first.";
            }
            if (status.PdfRequired && !status.PdfDone)
            {
                return "Complete the reading first.";
            }
            if (status.QuizRequired && !status.QuizPassed)
            {
                return "Pass the quiz to complete this section.";
            }
            return "Complete all required activities first.";
        }

        /// <summary>
        /// Completed sections in a course, counted from database records.
        /// </summary>
        // Gets completed section count.
        public static int GetCompletedSectionCount(int userId, int courseId)
        {
            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, courseId);
            if (enrollment == null)
            {
                return 0;
            }
            return ProgressDAL.CountCompletedByEnrollment(enrollment.EnrollmentId);
        }

        /// <summary>
        /// Total sections in a course. Zero sections means "Not started",
        /// never 100 percent.
        /// </summary>
        // Gets total section count.
        public static int GetTotalSectionCount(int courseId)
        {
            if (courseId <= 0)
            {
                return 0;
            }
            return SectionDAL.CountByCourse(courseId);
        }

        /// <summary>
        /// Courses the learner finished (flagged complete or 100 percent).
        /// </summary>
        // Gets completed courses.
        public static List<Course> GetCompletedCourses(int userId)
        {
            List<Course> completed = new List<Course>();
            foreach (Enrollment enrollment in EnrollmentBLL.GetUserEnrollments(userId))
            {
                Course course = CourseDAL.GetCourseById(enrollment.CourseId);
                if (course == null)
                {
                    continue;
                }
                if (enrollment.IsCompleted || GetCourseProgressPercent(enrollment.EnrollmentId) >= 100)
                {
                    completed.Add(course);
                }
            }
            return completed;
        }

        /// <summary>
        /// Courses started but not finished.
        /// </summary>
        // Gets in progress courses.
        public static List<Course> GetInProgressCourses(int userId)
        {
            List<Course> inProgress = new List<Course>();
            foreach (Enrollment enrollment in EnrollmentBLL.GetUserEnrollments(userId))
            {
                Course course = CourseDAL.GetCourseById(enrollment.CourseId);
                if (course == null)
                {
                    continue;
                }
                int percent = GetCourseProgressPercent(enrollment.EnrollmentId);
                bool done = enrollment.IsCompleted || percent >= 100;
                if (!done && percent > 0)
                {
                    inProgress.Add(course);
                }
            }
            return inProgress;
        }

        /// <summary>
        /// Enrolled courses with zero percent progress.
        /// </summary>
        // Gets not started courses.
        public static List<Course> GetNotStartedCourses(int userId)
        {
            List<Course> notStarted = new List<Course>();
            foreach (Enrollment enrollment in EnrollmentBLL.GetUserEnrollments(userId))
            {
                Course course = CourseDAL.GetCourseById(enrollment.CourseId);
                if (course == null)
                {
                    continue;
                }
                if (!enrollment.IsCompleted && GetCourseProgressPercent(enrollment.EnrollmentId) == 0)
                {
                    notStarted.Add(course);
                }
            }
            return notStarted;
        }

        /// <summary>
        /// Average completion across all enrollments, server-calculated.
        /// Zero enrollments means zero percent, never a client value.
        /// </summary>
        // Gets overall learning progress.
        public static int GetOverallLearningProgress(int userId)
        {
            List<Enrollment> enrollments = EnrollmentBLL.GetUserEnrollments(userId);
            if (enrollments.Count == 0)
            {
                return 0;
            }

            int total = 0;
            foreach (Enrollment enrollment in enrollments)
            {
                total = total + GetCourseProgressPercent(enrollment.EnrollmentId);
            }
            return total / enrollments.Count;
        }

        /// <summary>
        /// One-shot totals for progress summary displays.
        /// </summary>
        // Gets learner progress summary.
        public static LearnerProgressSummary GetLearnerProgressSummary(int userId)
        {
            List<Enrollment> enrollments = EnrollmentBLL.GetUserEnrollments(userId);

            LearnerProgressSummary summary = new LearnerProgressSummary();
            summary.EnrolledCount = enrollments.Count;
            summary.CompletedCount = GetCompletedCourses(userId).Count;
            summary.InProgressCount = GetInProgressCourses(userId).Count;
            summary.NotStartedCount = GetNotStartedCourses(userId).Count;
            summary.OverallPercent = GetOverallLearningProgress(userId);
            return summary;
        }

        /// <summary>
        /// First section the learner may open now (same as current position).
        /// </summary>
        // Gets next available section.
        public static Section GetNextAvailableSection(int userId, int courseId)
        {
            return GetCurrentSection(userId, courseId);
        }

        /// <summary>
        /// Course completion rule: every section complete AND, when the
        /// course has a final assessment, that assessment passed.
        /// </summary>
        // Checks is course completed (yes/no answer).
        public static bool IsCourseCompleted(int userId, int courseId)
        {
            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, courseId);
            if (enrollment == null)
            {
                return false;
            }
            if (GetCourseProgressPercent(enrollment.EnrollmentId) < 100)
            {
                return false;
            }
            Quiz final = QuizDAL.GetFinalAssessmentByCourse(courseId);
            if (final == null || !final.IsActive)
            {
                return true;
            }
            QuizResult best = QuizResultDAL.GetBestResultForEnrollment(enrollment.EnrollmentId, final.QuizId);
            return best != null && best.IsPassed;
        }

        /// <summary>
        /// True when coursework is finished but the final assessment
        /// still awaits a passing attempt.
        /// </summary>
        // Checks is ready for final assessment (yes/no answer).
        public static bool IsReadyForFinalAssessment(int userId, int courseId)
        {
            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, courseId);
            if (enrollment == null)
            {
                return false;
            }
            if (GetCourseProgressPercent(enrollment.EnrollmentId) < 100)
            {
                return false;
            }
            Quiz final = QuizDAL.GetFinalAssessmentByCourse(courseId);
            if (final == null || !final.IsActive)
            {
                return false;
            }
            QuizResult best = QuizResultDAL.GetBestResultForEnrollment(enrollment.EnrollmentId, final.QuizId);
            return best == null || !best.IsPassed;
        }

        // Handles resolve enrollment.
        private static Enrollment ResolveEnrollment(int userId, int sectionId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid user.");
            }

            Section section = SectionDAL.GetSectionById(sectionId);
            if (section == null)
            {
                throw new InvalidOperationException("Section not found.");
            }

            // Ownership: the enrollment is resolved from the caller's user id,
            // never from a client-supplied enrollment id.
            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, section.CourseId);
            if (enrollment == null)
            {
                throw new InvalidOperationException("You are not enrolled in this course.");
            }
            return enrollment;
        }
    }
}
