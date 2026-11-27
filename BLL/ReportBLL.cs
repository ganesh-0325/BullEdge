using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Dashboard numbers and filtered reports.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class ReportBLL
    {
        // Gets dashboard stats.
        public static DashboardStats GetDashboardStats()
        {
            return ReportDAL.GetDashboardStats();
        }

        // Gets top courses.
        public static List<CourseReportRow> GetTopCourses(int top)
        {
            if (top <= 0 || top > 20)
            {
                top = 5;
            }
            return ReportDAL.GetTopCourses(top);
        }

        // Gets recent activity.
        public static List<ActivityItem> GetRecentActivity(int top)
        {
            if (top <= 0 || top > 20)
            {
                top = 5;
            }

            List<ActivityItem> items = new List<ActivityItem>();
            items.AddRange(ReportDAL.GetRecentEnrollments(top));
            items.AddRange(ReportDAL.GetRecentCompletions(top));
            items.AddRange(ReportDAL.GetRecentCertificates(top));
            items.Sort(delegate(ActivityItem a, ActivityItem b)
            {
                return b.Date.CompareTo(a.Date);
            });

            if (items.Count > top)
            {
                items = items.GetRange(0, top);
            }
            return items;
        }

        // Gets course report.
        public static List<CourseReportRow> GetCourseReport(DateTime? from, DateTime? to, int courseId, int levelId, int categoryId)
        {
            ValidateRange(from, to);
            ValidateIds(courseId, levelId, categoryId);

            List<CourseReportRow> rows = ReportDAL.GetCourseReport(from, to, courseId, levelId, categoryId);
            foreach (CourseReportRow row in rows)
            {
                // Zero enrollments must yield 0%, never divide by zero.
                row.CompletionRate = row.Enrolled == 0 ? 0 : (row.Completed * 100) / row.Enrolled;
            }
            return rows;
        }

        // Gets assessment report.
        public static List<AssessmentReportRow> GetAssessmentReport(DateTime? from, DateTime? to, int courseId, int levelId, int categoryId)
        {
            ValidateRange(from, to);
            ValidateIds(courseId, levelId, categoryId);

            List<AssessmentReportRow> rows = ReportDAL.GetAssessmentReport(from, to, courseId, levelId, categoryId);
            foreach (AssessmentReportRow row in rows)
            {
                row.Failed = row.Attempts - row.Passed;
                if (row.Failed < 0)
                {
                    row.Failed = 0;
                }
                // Zero attempts must yield 0%, never divide by zero.
                row.PassRate = row.Attempts == 0 ? 0 : (row.Passed * 100) / row.Attempts;
            }
            return rows;
        }

        // Gets certificate report.
        public static List<CertificateReportRow> GetCertificateReport(DateTime? from, DateTime? to, int courseId, int levelId, int categoryId)
        {
            ValidateRange(from, to);
            ValidateIds(courseId, levelId, categoryId);
            return ReportDAL.GetCertificateReport(from, to, courseId, levelId, categoryId);
        }

        // Gets learner progress report.
        public static List<EnrollmentAdminRow> GetLearnerProgressReport(DateTime? from, DateTime? to, int courseId, int levelId, int categoryId)
        {
            ValidateRange(from, to);
            ValidateIds(courseId, levelId, categoryId);

            // Progress percentages come from EnrollmentBLL so the report
            // always agrees with what learners see. Filters apply here.
            List<EnrollmentAdminRow> rows = EnrollmentBLL.GetEnrollmentRows(null, courseId, null);

            Dictionary<int, Course> courses = new Dictionary<int, Course>();
            foreach (Course course in CourseDAL.GetAllCourses())
            {
                courses[course.CourseId] = course;
            }

            List<EnrollmentAdminRow> filtered = new List<EnrollmentAdminRow>();
            foreach (EnrollmentAdminRow row in rows)
            {
                if (from.HasValue && row.EnrolledAt < from.Value)
                {
                    continue;
                }
                if (to.HasValue && row.EnrolledAt >= to.Value.AddDays(1))
                {
                    continue;
                }

                Course course;
                if (!courses.TryGetValue(row.CourseId, out course))
                {
                    continue;
                }
                if (levelId > 0 && course.LearnerLevelId != levelId)
                {
                    continue;
                }
                if (categoryId > 0 && course.CategoryId != categoryId)
                {
                    continue;
                }
                filtered.Add(row);
            }
            return filtered;
        }

        // Makes sure range is valid.
        private static void ValidateRange(DateTime? from, DateTime? to)
        {
            if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            {
                throw new ArgumentException("Please select a valid date range.");
            }
        }

        // Invalid filter IDs safely yield no data instead of SQL errors.
        // Makes sure ids is valid.
        private static void ValidateIds(int courseId, int levelId, int categoryId)
        {
            if (courseId < 0 || levelId < 0 || categoryId < 0)
            {
                throw new ArgumentException("Invalid filter.");
            }

            if (courseId > 0 && CourseDAL.GetCourseById(courseId) == null)
            {
                throw new ArgumentException("Invalid course filter.");
            }

            if (levelId > 0 && LearnerLevelDAL.GetLevelById(levelId) == null)
            {
                throw new ArgumentException("Invalid level filter.");
            }

            if (categoryId > 0 && CategoryDAL.GetCategoryById(categoryId) == null)
            {
                throw new ArgumentException("Invalid category filter.");
            }
        }
    }
}
