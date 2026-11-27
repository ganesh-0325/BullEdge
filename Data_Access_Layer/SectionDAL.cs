using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for section (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class SectionDAL
    {
        // Builds section.
        private static Section MapSection(SqlDataReader reader)
        {
            Section section = new Section();
            section.SectionId = DbHelper.GetInt32(reader, "SectionId");
            section.CourseId = DbHelper.GetInt32(reader, "CourseId");
            section.Title = DbHelper.GetString(reader, "Title");
            section.Description = DbHelper.GetString(reader, "Description");
            section.DisplayOrder = DbHelper.GetInt32(reader, "DisplayOrder");
            section.IsActive = DbHelper.GetBoolean(reader, "IsActive");
            return section;
        }

        // Gets sections by course.
        public static List<Section> GetSectionsByCourse(int courseId)
        {
            List<Section> sections = new List<Section>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT SectionId, CourseId, Title, Description, DisplayOrder, IsActive FROM Sections WHERE CourseId = @CourseId AND IsActive = 1 ORDER BY DisplayOrder",
                DbHelper.MakeParam("@CourseId", courseId)))
            {
                while (reader.Read())
                {
                    sections.Add(MapSection(reader));
                }
            }
            return sections;
        }

        // Kept for existing callers.
        // Gets by course.
        public static List<Section> GetByCourse(int courseId)
        {
            return GetSectionsByCourse(courseId);
        }

        // Gets all sections by course.
        public static List<Section> GetAllSectionsByCourse(int courseId)
        {
            List<Section> sections = new List<Section>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT SectionId, CourseId, Title, Description, DisplayOrder, IsActive FROM Sections WHERE CourseId = @CourseId ORDER BY DisplayOrder",
                DbHelper.MakeParam("@CourseId", courseId)))
            {
                while (reader.Read())
                {
                    sections.Add(MapSection(reader));
                }
            }
            return sections;
        }

        // Gets section by id.
        public static Section GetSectionById(int sectionId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT SectionId, CourseId, Title, Description, DisplayOrder, IsActive FROM Sections WHERE SectionId = @SectionId",
                DbHelper.MakeParam("@SectionId", sectionId)))
            {
                if (reader.Read())
                {
                    return MapSection(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets one row by its ID.
        public static Section GetById(int sectionId)
        {
            return GetSectionById(sectionId);
        }

        // Handles count by course.
        public static int CountByCourse(int courseId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Sections WHERE CourseId = @CourseId AND IsActive = 1",
                DbHelper.MakeParam("@CourseId", courseId));
            return System.Convert.ToInt32(result);
        }

        // Creates a new section.
        public static int CreateSection(Section section)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO Sections (CourseId, Title, Description, DisplayOrder, IsActive) " +
                "VALUES (@CourseId, @Title, @Description, @DisplayOrder, 1); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@CourseId", section.CourseId),
                DbHelper.MakeParam("@Title", section.Title),
                DbHelper.MakeParam("@Description", (object)section.Description),
                DbHelper.MakeParam("@DisplayOrder", section.DisplayOrder));
            return System.Convert.ToInt32(result);
        }

        // Updates section.
        public static void UpdateSection(Section section)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Sections SET Title = @Title, Description = @Description, DisplayOrder = @DisplayOrder WHERE SectionId = @SectionId",
                DbHelper.MakeParam("@Title", section.Title),
                DbHelper.MakeParam("@Description", (object)section.Description),
                DbHelper.MakeParam("@DisplayOrder", section.DisplayOrder),
                DbHelper.MakeParam("@SectionId", section.SectionId));
        }

        // Deletes section.
        public static void DeleteSection(int sectionId)
        {
            DbHelper.ExecuteNonQuery(
                "DELETE FROM Sections WHERE SectionId = @SectionId",
                DbHelper.MakeParam("@SectionId", sectionId));
        }

        // Updates section active status.
        public static void SetSectionActiveStatus(int sectionId, bool isActive)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Sections SET IsActive = @IsActive WHERE SectionId = @SectionId",
                DbHelper.MakeParam("@IsActive", isActive),
                DbHelper.MakeParam("@SectionId", sectionId));
        }

        // Checks has children (yes/no answer).
        public static bool HasChildren(int sectionId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT (SELECT COUNT(*) FROM Videos WHERE SectionId = @SectionId) + " +
                "(SELECT COUNT(*) FROM PDFResources WHERE SectionId = @SectionId) + " +
                "(SELECT COUNT(*) FROM Quizzes WHERE SectionId = @SectionId)",
                DbHelper.MakeParam("@SectionId", sectionId));
            return System.Convert.ToInt32(result) > 0;
        }

        // Gets next display order.
        public static int GetNextDisplayOrder(int courseId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT ISNULL(MAX(DisplayOrder), 0) + 1 FROM Sections WHERE CourseId = @CourseId",
                DbHelper.MakeParam("@CourseId", courseId));
            return System.Convert.ToInt32(result);
        }

        // Handles reorder sections.
        public static void ReorderSections(int courseId, List<int> orderedSectionIds)
        {
            DbHelper.ExecuteInTransaction(delegate(SqlConnection connection, SqlTransaction transaction)
            {
                for (int i = 0; i < orderedSectionIds.Count; i++)
                {
                    DbHelper.ExecuteNonQuery(connection, transaction,
                        "UPDATE Sections SET DisplayOrder = @DisplayOrder WHERE SectionId = @SectionId AND CourseId = @CourseId",
                        DbHelper.MakeParam("@DisplayOrder", i + 1),
                        DbHelper.MakeParam("@SectionId", orderedSectionIds[i]),
                        DbHelper.MakeParam("@CourseId", courseId));
                }
            });
        }
    }
}
