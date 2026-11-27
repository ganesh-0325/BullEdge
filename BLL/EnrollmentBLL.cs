using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Enrollment rules: who may enroll, no duplicates.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class EnrollmentBLL
    {
        // Checks is enrolled (yes/no answer).
        public static bool IsEnrolled(int userId, int courseId)
        {
            if (userId <= 0 || courseId <= 0)
            {
                return false;
            }
            return EnrollmentDAL.IsEnrolled(userId, courseId);
        }

        // Creates a new enrollment (one row per learner + course).
        public static int Enroll(int userId, int courseId)
        {
            ValidateEnrollmentRequest(userId, courseId);
            return EnrollmentDAL.Enroll(userId, courseId);
        }

        // Kept for existing callers.
        // Creates a new learner.
        public static int EnrollLearner(int userId, int courseId)
        {
            return Enroll(userId, courseId);
        }

        // Gets enrollment.
        public static Enrollment GetEnrollment(int userId, int courseId)
        {
            if (userId <= 0 || courseId <= 0)
            {
                return null;
            }
            return EnrollmentDAL.GetUserEnrollment(userId, courseId);
        }

        // Gets all enrollments of one learner.
        public static List<Enrollment> GetUserEnrollments(int userId)
        {
            if (userId <= 0)
            {
                return new List<Enrollment>();
            }
            return EnrollmentDAL.GetUserEnrollments(userId);
        }

        // Kept for existing callers.
        // Gets learner enrollments.
        public static List<Enrollment> GetLearnerEnrollments(int userId)
        {
            return GetUserEnrollments(userId);
        }

        // Updates enrollment completed.
        public static void MarkEnrollmentCompleted(int enrollmentId)
        {
            if (EnrollmentDAL.GetEnrollmentById(enrollmentId) == null)
            {
                throw new InvalidOperationException("Enrollment not found.");
            }
            EnrollmentDAL.MarkEnrollmentCompleted(enrollmentId);
        }

        // Gets all enrollments.
        public static List<Enrollment> GetAllEnrollments()
        {
            return EnrollmentDAL.GetAllEnrollments();
        }

        // Gets enrollment by id.
        public static Enrollment GetEnrollmentById(int enrollmentId)
        {
            if (enrollmentId <= 0)
            {
                return null;
            }
            return EnrollmentDAL.GetEnrollmentById(enrollmentId);
        }

        // Creates a new learner by admin.
        public static int EnrollLearnerByAdmin(string learnerEmail, int courseId)
        {
            string cleanEmail = learnerEmail == null ? string.Empty : learnerEmail.Trim();
            if (string.IsNullOrWhiteSpace(cleanEmail))
            {
                throw new ArgumentException("Learner email is required.");
            }

            User user = UserDAL.GetUserByEmail(cleanEmail);
            if (user == null)
            {
                throw new InvalidOperationException("No registered user has this email.");
            }

            if (EnrollmentDAL.IsEnrolled(user.UserId, courseId))
            {
                throw new InvalidOperationException("This learner is already enrolled in this course.");
            }

            return Enroll(user.UserId, courseId);
        }

        // Gets enrollment rows.
        public static List<EnrollmentAdminRow> GetEnrollmentRows(string keyword, int courseId, string statusFilter)
        {
            string cleanKeyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim();
            if (cleanKeyword != null && cleanKeyword.Length > 100)
            {
                cleanKeyword = cleanKeyword.Substring(0, 100);
            }

            List<Enrollment> enrollments = EnrollmentDAL.SearchEnrollments(cleanKeyword, courseId);

            Dictionary<int, User> users = new Dictionary<int, User>();
            foreach (User user in UserDAL.GetUsers())
            {
                users[user.UserId] = user;
            }

            Dictionary<int, Course> courses = new Dictionary<int, Course>();
            foreach (Course course in CourseDAL.GetAllCourses())
            {
                courses[course.CourseId] = course;
            }

            List<EnrollmentAdminRow> rows = new List<EnrollmentAdminRow>();
            foreach (Enrollment enrollment in enrollments)
            {
                User user;
                Course course;
                if (!users.TryGetValue(enrollment.UserId, out user) || !courses.TryGetValue(enrollment.CourseId, out course))
                {
                    continue;
                }

                EnrollmentAdminRow row = BuildRow(enrollment, user, course);
                if (statusFilter == "completed" && row.Status != "Completed")
                {
                    continue;
                }
                if (statusFilter == "inprogress" && row.Status != "In Progress")
                {
                    continue;
                }
                if (statusFilter == "notstarted" && row.Status != "Not Started")
                {
                    continue;
                }
                rows.Add(row);
            }
            return rows;
        }

        // Gets enrollment row.
        public static EnrollmentAdminRow GetEnrollmentRow(int enrollmentId)
        {
            Enrollment enrollment = EnrollmentDAL.GetEnrollmentById(enrollmentId);
            if (enrollment == null)
            {
                return null;
            }

            User user = UserDAL.GetUserById(enrollment.UserId);
            Course course = CourseDAL.GetCourseById(enrollment.CourseId);
            if (user == null || course == null)
            {
                return null;
            }

            return BuildRow(enrollment, user, course);
        }

        // Gets user enrollment rows.
        public static List<EnrollmentAdminRow> GetUserEnrollmentRows(int userId)
        {
            List<EnrollmentAdminRow> rows = new List<EnrollmentAdminRow>();
            if (userId <= 0)
            {
                return rows;
            }

            User user = UserDAL.GetUserById(userId);
            if (user == null)
            {
                return rows;
            }

            Dictionary<int, Course> courses = new Dictionary<int, Course>();
            foreach (Course course in CourseDAL.GetAllCourses())
            {
                courses[course.CourseId] = course;
            }

            foreach (Enrollment enrollment in EnrollmentDAL.GetUserEnrollments(userId))
            {
                Course course;
                if (!courses.TryGetValue(enrollment.CourseId, out course))
                {
                    continue;
                }
                rows.Add(BuildRow(enrollment, user, course));
            }
            return rows;
        }

        // Builds row.
        private static EnrollmentAdminRow BuildRow(Enrollment enrollment, User user, Course course)
        {
            int total = SectionDAL.CountByCourse(enrollment.CourseId);
            int completed = ProgressDAL.CountCompletedByEnrollment(enrollment.EnrollmentId);
            if (completed > total)
            {
                completed = total;
            }

            int percent = total == 0 ? 0 : (completed * 100) / total;

            EnrollmentAdminRow row = new EnrollmentAdminRow();
            row.EnrollmentId = enrollment.EnrollmentId;
            row.UserId = enrollment.UserId;
            row.LearnerName = user.FullName;
            row.LearnerEmail = user.Email;
            row.CourseId = enrollment.CourseId;
            row.CourseTitle = course.Title;
            row.EnrolledAt = enrollment.EnrolledAt;
            row.IsCompleted = enrollment.IsCompleted;
            row.CompletedAt = enrollment.CompletedAt;
            row.ProgressPercent = percent;
            row.CompletedSections = completed;
            row.TotalSections = total;
            row.Status = enrollment.IsCompleted ? "Completed" : (percent > 0 ? "In Progress" : "Not Started");
            return row;
        }

        // Makes sure enrollment request is valid.
        private static void ValidateEnrollmentRequest(int userId, int courseId)
        {
            User user = UserDAL.GetUserById(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            if (!user.IsActive)
            {
                throw new InvalidOperationException("This account is deactivated.");
            }

            string roleName = UserDAL.GetRoleName(user.RoleId);
            if (roleName != AuthHelper.LearnerRole)
            {
                throw new InvalidOperationException("Only learners can enroll in courses.");
            }

            if (!CourseBLL.IsCourseAvailable(courseId))
            {
                throw new InvalidOperationException("This course is not available for enrollment.");
            }

            if (EnrollmentDAL.IsEnrolled(userId, courseId))
            {
                throw new InvalidOperationException("You are already enrolled in this course.");
            }
        }
    }
}
