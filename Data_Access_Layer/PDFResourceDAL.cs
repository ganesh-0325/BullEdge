using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for p d f resource (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class PDFResourceDAL
    {
        // Builds resource.
        private static PDFResource MapResource(SqlDataReader reader)
        {
            PDFResource resource = new PDFResource();
            resource.PDFResourceId = DbHelper.GetInt32(reader, "PDFResourceId");
            resource.SectionId = DbHelper.GetInt32(reader, "SectionId");
            resource.Title = DbHelper.GetString(reader, "Title");
            resource.FilePath = DbHelper.GetString(reader, "FilePath");
            resource.DisplayOrder = DbHelper.GetInt32(reader, "DisplayOrder");
            resource.Description = DbHelper.GetString(reader, "Description");
            resource.IsActive = DbHelper.GetBoolean(reader, "IsActive");
            return resource;
        }

        // Gets p d f resources by section.
        public static List<PDFResource> GetPDFResourcesBySection(int sectionId)
        {
            List<PDFResource> resources = new List<PDFResource>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT PDFResourceId, SectionId, Title, Description, FilePath, DisplayOrder, IsActive FROM PDFResources WHERE SectionId = @SectionId AND IsActive = 1 ORDER BY DisplayOrder",
                DbHelper.MakeParam("@SectionId", sectionId)))
            {
                while (reader.Read())
                {
                    resources.Add(MapResource(reader));
                }
            }
            return resources;
        }

        // Kept for existing callers.
        // Gets by section.
        public static List<PDFResource> GetBySection(int sectionId)
        {
            return GetPDFResourcesBySection(sectionId);
        }

        // Gets all p d f resources by section.
        public static List<PDFResource> GetAllPDFResourcesBySection(int sectionId)
        {
            List<PDFResource> resources = new List<PDFResource>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT PDFResourceId, SectionId, Title, Description, FilePath, DisplayOrder, IsActive FROM PDFResources WHERE SectionId = @SectionId ORDER BY DisplayOrder",
                DbHelper.MakeParam("@SectionId", sectionId)))
            {
                while (reader.Read())
                {
                    resources.Add(MapResource(reader));
                }
            }
            return resources;
        }

        // Gets p d f resource by id.
        public static PDFResource GetPDFResourceById(int pdfResourceId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT PDFResourceId, SectionId, Title, Description, FilePath, DisplayOrder, IsActive FROM PDFResources WHERE PDFResourceId = @PDFResourceId",
                DbHelper.MakeParam("@PDFResourceId", pdfResourceId)))
            {
                if (reader.Read())
                {
                    return MapResource(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets one row by its ID.
        public static PDFResource GetById(int pdfResourceId)
        {
            return GetPDFResourceById(pdfResourceId);
        }

        // Creates a new p d f resource.
        public static int CreatePDFResource(PDFResource resource)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO PDFResources (SectionId, Title, Description, FilePath, DisplayOrder, IsActive) " +
                "VALUES (@SectionId, @Title, @Description, @FilePath, @DisplayOrder, 1); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@SectionId", resource.SectionId),
                DbHelper.MakeParam("@Title", resource.Title),
                DbHelper.MakeParam("@Description", (object)resource.Description),
                DbHelper.MakeParam("@FilePath", resource.FilePath),
                DbHelper.MakeParam("@DisplayOrder", resource.DisplayOrder));
            return System.Convert.ToInt32(result);
        }

        // Updates p d f resource.
        public static void UpdatePDFResource(PDFResource resource)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE PDFResources SET SectionId = @SectionId, Title = @Title, Description = @Description, FilePath = @FilePath, DisplayOrder = @DisplayOrder WHERE PDFResourceId = @PDFResourceId",
                DbHelper.MakeParam("@SectionId", resource.SectionId),
                DbHelper.MakeParam("@Title", resource.Title),
                DbHelper.MakeParam("@Description", (object)resource.Description),
                DbHelper.MakeParam("@FilePath", resource.FilePath),
                DbHelper.MakeParam("@DisplayOrder", resource.DisplayOrder),
                DbHelper.MakeParam("@PDFResourceId", resource.PDFResourceId));
        }

        // Deletes p d f resource.
        public static void DeletePDFResource(int pdfResourceId)
        {
            DbHelper.ExecuteNonQuery(
                "DELETE FROM PDFResources WHERE PDFResourceId = @PDFResourceId",
                DbHelper.MakeParam("@PDFResourceId", pdfResourceId));
        }

        // Updates p d f resource active status.
        public static void SetPDFResourceActiveStatus(int pdfResourceId, bool isActive)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE PDFResources SET IsActive = @IsActive WHERE PDFResourceId = @PDFResourceId",
                DbHelper.MakeParam("@IsActive", isActive),
                DbHelper.MakeParam("@PDFResourceId", pdfResourceId));
        }
    }
}
