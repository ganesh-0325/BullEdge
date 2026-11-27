using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for course (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class CourseDAL
    {
        // Builds course.
        private static Course MapCourse(SqlDataReader reader)
        {
            Course course = new Course();
            course.CourseId = DbHelper.GetInt32(reader, "CourseId");
            course.LearnerLevelId = DbHelper.GetInt32(reader, "LearnerLevelId");
            course.CategoryId = DbHelper.GetInt32(reader, "CategoryId");
            course.Title = DbHelper.GetString(reader, "Title");
            course.Slug = DbHelper.GetString(reader, "Slug");
            course.ShortDescription = DbHelper.GetString(reader, "ShortDescription");
            course.Description = DbHelper.GetString(reader, "Description");
            course.Thumbnail = DbHelper.GetString(reader, "Thumbnail");
            course.DurationHours = DbHelper.GetInt32(reader, "DurationHours");
            course.IsFree = DbHelper.GetBoolean(reader, "IsFree");
            course.IsPublished = DbHelper.GetBoolean(reader, "IsPublished");
            course.IsActive = DbHelper.GetBoolean(reader, "IsActive");
            course.CreatedAt = DbHelper.GetDateTime(reader, "CreatedAt");
            course.UpdatedAt = DbHelper.GetNullableDateTime(reader, "UpdatedAt");
            return course;
        }

        private const string BaseColumns = "CourseId, LearnerLevelId, CategoryId, Title, Slug, ShortDescription, Description, Thumbnail, DurationHours, IsFree, IsPublished, IsActive, CreatedAt, UpdatedAt";

        // Gets published courses.
        public static List<Course> GetPublishedCourses()
        {
            List<Course> courses = new List<Course>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + BaseColumns + " FROM Courses WHERE IsPublished = 1 AND IsActive = 1 ORDER BY CreatedAt DESC"))
            {
                while (reader.Read())
                {
                    courses.Add(MapCourse(reader));
                }
            }
            return courses;
        }

        // Gets all courses.
        public static List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + BaseColumns + " FROM Courses ORDER BY CreatedAt DESC"))
            {
                while (reader.Read())
                {
                    courses.Add(MapCourse(reader));
                }
            }
            return courses;
        }

        // Gets course by id.
        public static Course GetCourseById(int courseId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + BaseColumns + " FROM Courses WHERE CourseId = @CourseId",
                DbHelper.MakeParam("@CourseId", courseId)))
            {
                if (reader.Read())
                {
                    return MapCourse(reader);
                }
                return null;
            }
        }

        // Gets course by slug.
        public static Course GetCourseBySlug(string slug)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + BaseColumns + " FROM Courses WHERE Slug = @Slug",
                DbHelper.MakeParam("@Slug", slug)))
            {
                if (reader.Read())
                {
                    return MapCourse(reader);
                }
                return null;
            }
        }

        // Gets courses by category.
        public static List<Course> GetCoursesByCategory(int categoryId)
        {
            List<Course> courses = new List<Course>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + BaseColumns + " FROM Courses WHERE IsPublished = 1 AND IsActive = 1 AND CategoryId = @CategoryId ORDER BY CreatedAt DESC",
                DbHelper.MakeParam("@CategoryId", categoryId)))
            {
                while (reader.Read())
                {
                    courses.Add(MapCourse(reader));
                }
            }
            return courses;
        }

        // Gets courses by level.
        public static List<Course> GetCoursesByLevel(int learnerLevelId)
        {
            List<Course> courses = new List<Course>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + BaseColumns + " FROM Courses WHERE IsPublished = 1 AND IsActive = 1 AND LearnerLevelId = @LearnerLevelId ORDER BY CreatedAt DESC",
                DbHelper.MakeParam("@LearnerLevelId", learnerLevelId)))
            {
                while (reader.Read())
                {
                    courses.Add(MapCourse(reader));
                }
            }
            return courses;
        }

        // Handles search courses.
        public static List<Course> SearchCourses(string keyword)
        {
            List<Course> courses = new List<Course>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + BaseColumns + " FROM Courses WHERE IsPublished = 1 AND IsActive = 1 AND (Title LIKE '%' + @Keyword + '%' OR ShortDescription LIKE '%' + @Keyword + '%' OR Description LIKE '%' + @Keyword + '%') ORDER BY CreatedAt DESC",
                DbHelper.MakeParam("@Keyword", keyword)))
            {
                while (reader.Read())
                {
                    courses.Add(MapCourse(reader));
                }
            }
            return courses;
        }

        // Creates a new course.
        public static int CreateCourse(Course course)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO Courses (LearnerLevelId, CategoryId, Title, Slug, ShortDescription, Description, Thumbnail, DurationHours, IsFree, IsPublished, IsActive, CreatedAt) " +
                "VALUES (@LearnerLevelId, @CategoryId, @Title, @Slug, @ShortDescription, @Description, @Thumbnail, @DurationHours, @IsFree, @IsPublished, @IsActive, GETUTCDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@LearnerLevelId", course.LearnerLevelId),
                DbHelper.MakeParam("@CategoryId", course.CategoryId),
                DbHelper.MakeParam("@Title", course.Title),
                DbHelper.MakeParam("@Slug", course.Slug),
                DbHelper.MakeParam("@ShortDescription", (object)course.ShortDescription),
                DbHelper.MakeParam("@Description", (object)course.Description),
                DbHelper.MakeParam("@Thumbnail", (object)course.Thumbnail),
                DbHelper.MakeParam("@DurationHours", course.DurationHours),
                DbHelper.MakeParam("@IsFree", course.IsFree),
                DbHelper.MakeParam("@IsPublished", course.IsPublished),
                DbHelper.MakeParam("@IsActive", course.IsActive));
            return System.Convert.ToInt32(result);
        }

        // Updates course.
        public static void UpdateCourse(Course course)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Courses SET LearnerLevelId = @LearnerLevelId, CategoryId = @CategoryId, Title = @Title, Slug = @Slug, " +
                "ShortDescription = @ShortDescription, Description = @Description, Thumbnail = @Thumbnail, DurationHours = @DurationHours, " +
                "IsFree = @IsFree, IsActive = @IsActive, UpdatedAt = GETUTCDATE() WHERE CourseId = @CourseId",
                DbHelper.MakeParam("@LearnerLevelId", course.LearnerLevelId),
                DbHelper.MakeParam("@CategoryId", course.CategoryId),
                DbHelper.MakeParam("@Title", course.Title),
                DbHelper.MakeParam("@Slug", course.Slug),
                DbHelper.MakeParam("@ShortDescription", (object)course.ShortDescription),
                DbHelper.MakeParam("@Description", (object)course.Description),
                DbHelper.MakeParam("@Thumbnail", (object)course.Thumbnail),
                DbHelper.MakeParam("@DurationHours", course.DurationHours),
                DbHelper.MakeParam("@IsFree", course.IsFree),
                DbHelper.MakeParam("@IsActive", course.IsActive),
                DbHelper.MakeParam("@CourseId", course.CourseId));
        }

        // Handles publish course.
        public static void PublishCourse(int courseId)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Courses SET IsPublished = 1, UpdatedAt = GETUTCDATE() WHERE CourseId = @CourseId",
                DbHelper.MakeParam("@CourseId", courseId));
        }

        // Handles unpublish course.
        public static void UnpublishCourse(int courseId)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Courses SET IsPublished = 0, UpdatedAt = GETUTCDATE() WHERE CourseId = @CourseId",
                DbHelper.MakeParam("@CourseId", courseId));
        }

        // Updates course active status.
        public static void SetCourseActiveStatus(int courseId, bool isActive)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Courses SET IsActive = @IsActive, UpdatedAt = GETUTCDATE() WHERE CourseId = @CourseId",
                DbHelper.MakeParam("@IsActive", isActive),
                DbHelper.MakeParam("@CourseId", courseId));
        }

        // Handles slug exists.
        public static bool SlugExists(string slug, int excludeCourseId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Courses WHERE Slug = @Slug AND CourseId <> @CourseId",
                DbHelper.MakeParam("@Slug", slug),
                DbHelper.MakeParam("@CourseId", excludeCourseId));
            return System.Convert.ToInt32(result) > 0;
        }
    }
}
