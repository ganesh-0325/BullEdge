using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Course rules: publishing, slugs, active/visible checks.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class CourseBLL
    {
        // Gets published courses.
        public static List<Course> GetPublishedCourses()
        {
            return CourseDAL.GetPublishedCourses();
        }

        // Gets all courses.
        public static List<Course> GetAllCourses()
        {
            return CourseDAL.GetAllCourses();
        }

        // Gets course by id.
        public static Course GetCourseById(int courseId)
        {
            if (courseId <= 0)
            {
                return null;
            }

            Course course = CourseDAL.GetCourseById(courseId);
            if (course == null || !course.IsPublished || !course.IsActive)
            {
                return null;
            }
            return course;
        }

        // Gets course for admin.
        public static Course GetCourseForAdmin(int courseId)
        {
            if (courseId <= 0)
            {
                return null;
            }
            return CourseDAL.GetCourseById(courseId);
        }

        // Gets course by slug.
        public static Course GetCourseBySlug(string slug)
        {
            string cleanSlug = slug == null ? string.Empty : slug.Trim();
            if (string.IsNullOrWhiteSpace(cleanSlug))
            {
                return null;
            }

            Course course = CourseDAL.GetCourseBySlug(cleanSlug);
            if (course == null || !course.IsPublished || !course.IsActive)
            {
                return null;
            }
            return course;
        }

        // Checks is course available (yes/no answer).
        public static bool IsCourseAvailable(int courseId)
        {
            return GetCourseById(courseId) != null;
        }

        // Gets courses by category.
        public static List<Course> GetCoursesByCategory(int categoryId)
        {
            if (categoryId <= 0)
            {
                return new List<Course>();
            }
            return CourseDAL.GetCoursesByCategory(categoryId);
        }

        // Gets courses by level.
        public static List<Course> GetCoursesByLevel(int learnerLevelId)
        {
            if (learnerLevelId <= 0)
            {
                return new List<Course>();
            }
            return CourseDAL.GetCoursesByLevel(learnerLevelId);
        }

        // Handles search courses.
        public static List<Course> SearchCourses(string keyword)
        {
            string cleanKeyword = keyword == null ? string.Empty : keyword.Trim();
            if (string.IsNullOrWhiteSpace(cleanKeyword))
            {
                return new List<Course>();
            }
            return CourseDAL.SearchCourses(cleanKeyword);
        }

        // Creates a new course.
        public static int CreateCourse(Course course)
        {
            ValidateCourse(course, true);
            return CourseDAL.CreateCourse(course);
        }

        // Updates course.
        public static void UpdateCourse(Course course)
        {
            if (course == null || CourseDAL.GetCourseById(course.CourseId) == null)
            {
                throw new InvalidOperationException("Course not found.");
            }
            ValidateCourse(course, false);
            CourseDAL.UpdateCourse(course);
        }

        // Handles publish course.
        public static void PublishCourse(int courseId)
        {
            Course course = CourseDAL.GetCourseById(courseId);
            if (course == null)
            {
                throw new InvalidOperationException("Course not found.");
            }
            if (string.IsNullOrWhiteSpace(course.Title) || string.IsNullOrWhiteSpace(course.Slug))
            {
                throw new InvalidOperationException("A published course must have a title and URL slug.");
            }
            if (string.IsNullOrWhiteSpace(course.ShortDescription) && string.IsNullOrWhiteSpace(course.Description))
            {
                throw new InvalidOperationException("A published course must have a description.");
            }
            Category category = CategoryDAL.GetCategoryById(course.CategoryId);
            if (category == null || !category.IsActive)
            {
                throw new InvalidOperationException("A published course must belong to a valid active category.");
            }
            LearnerLevel level = LearnerLevelDAL.GetLevelById(course.LearnerLevelId);
            if (level == null || !level.IsActive)
            {
                throw new InvalidOperationException("A published course must belong to a valid active learner level.");
            }
            if (!course.IsActive)
            {
                throw new InvalidOperationException("Activate the course before publishing it.");
            }
            if (SectionDAL.CountByCourse(courseId) == 0)
            {
                throw new InvalidOperationException("A published course must contain at least one active section.");
            }
            CourseDAL.PublishCourse(courseId);
        }

        // Handles unpublish course.
        public static void UnpublishCourse(int courseId)
        {
            if (CourseDAL.GetCourseById(courseId) == null)
            {
                throw new InvalidOperationException("Course not found.");
            }
            CourseDAL.UnpublishCourse(courseId);
        }

        // Updates course active status.
        public static void SetCourseActiveStatus(int courseId, bool isActive)
        {
            if (CourseDAL.GetCourseById(courseId) == null)
            {
                throw new InvalidOperationException("Course not found.");
            }
            CourseDAL.SetCourseActiveStatus(courseId, isActive);
        }

        // Builds slug.
        public static string BuildSlug(string title)
        {
            string raw = title == null ? string.Empty : title.Trim().ToLowerInvariant();
            System.Text.StringBuilder builder = new System.Text.StringBuilder();
            foreach (char ch in raw)
            {
                if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9'))
                {
                    builder.Append(ch);
                }
                else if (ch == ' ' || ch == '-' || ch == '_')
                {
                    builder.Append('-');
                }
            }
            string slug = builder.ToString();
            while (slug.Contains("--"))
            {
                slug = slug.Replace("--", "-");
            }
            return slug.Trim('-');
        }

        // Makes sure course is valid.
        private static void ValidateCourse(Course course, bool isNew)
        {
            if (course == null)
            {
                throw new ArgumentException("Course information is missing.");
            }

            string title = course.Title == null ? string.Empty : course.Title.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Course title is required.");
            }
            course.Title = title;

            if (CategoryDAL.GetCategoryById(course.CategoryId) == null)
            {
                throw new ArgumentException("Please select a valid category.");
            }

            if (LearnerLevelDAL.GetLevelById(course.LearnerLevelId) == null)
            {
                throw new ArgumentException("Please select a valid learner level.");
            }

            string slug = course.Slug == null ? string.Empty : course.Slug.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(slug))
            {
                throw new ArgumentException("Course URL slug is required.");
            }
            course.Slug = slug;

            int excludeId = isNew ? 0 : course.CourseId;
            if (CourseDAL.SlugExists(slug, excludeId))
            {
                throw new InvalidOperationException("Another course already uses this URL slug.");
            }

            if (course.DurationHours < 0)
            {
                throw new ArgumentException("Course duration cannot be negative.");
            }
        }
    }
}
