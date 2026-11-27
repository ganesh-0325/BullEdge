using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Business rules for p d f resource (checked before anything is saved).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class PDFResourceBLL
    {
        // Gets p d f resources by section.
        public static List<PDFResource> GetPDFResourcesBySection(int sectionId)
        {
            if (sectionId <= 0)
            {
                return new List<PDFResource>();
            }
            return PDFResourceDAL.GetPDFResourcesBySection(sectionId);
        }

        // Gets p d f resource by id.
        public static PDFResource GetPDFResourceById(int pdfResourceId)
        {
            if (pdfResourceId <= 0)
            {
                return null;
            }
            return PDFResourceDAL.GetPDFResourceById(pdfResourceId);
        }

        // Gets all p d f resources by section.
        public static List<PDFResource> GetAllPDFResourcesBySection(int sectionId)
        {
            if (sectionId <= 0)
            {
                return new List<PDFResource>();
            }
            return PDFResourceDAL.GetAllPDFResourcesBySection(sectionId);
        }

        // Creates a new p d f resource.
        public static int CreatePDFResource(int sectionId, string title, string filePath, int displayOrder)
        {
            return CreatePDFResource(sectionId, title, null, filePath, displayOrder);
        }

        // Creates a new p d f resource.
        public static int CreatePDFResource(int sectionId, string title, string description, string filePath, int displayOrder)
        {
            if (SectionDAL.GetSectionById(sectionId) == null)
            {
                throw new InvalidOperationException("Section not found.");
            }

            PDFResource resource = BuildResource(0, sectionId, title, description, filePath, displayOrder);
            return PDFResourceDAL.CreatePDFResource(resource);
        }

        // Updates p d f resource.
        public static void UpdatePDFResource(int pdfResourceId, int sectionId, string title, string filePath, int displayOrder)
        {
            UpdatePDFResource(pdfResourceId, sectionId, title, null, filePath, displayOrder);
        }

        // Updates p d f resource.
        public static void UpdatePDFResource(int pdfResourceId, int sectionId, string title, string description, string filePath, int displayOrder)
        {
            if (PDFResourceDAL.GetPDFResourceById(pdfResourceId) == null)
            {
                throw new InvalidOperationException("PDF resource not found.");
            }

            if (SectionDAL.GetSectionById(sectionId) == null)
            {
                throw new InvalidOperationException("Section not found.");
            }

            PDFResource resource = BuildResource(pdfResourceId, sectionId, title, description, filePath, displayOrder);
            PDFResourceDAL.UpdatePDFResource(resource);
        }

        // Deletes p d f resource.
        public static void DeletePDFResource(int pdfResourceId)
        {
            if (PDFResourceDAL.GetPDFResourceById(pdfResourceId) == null)
            {
                throw new InvalidOperationException("PDF resource not found.");
            }
            PDFResourceDAL.DeletePDFResource(pdfResourceId);
        }

        // Updates p d f resource active status.
        public static void SetPDFResourceActiveStatus(int pdfResourceId, bool isActive)
        {
            if (PDFResourceDAL.GetPDFResourceById(pdfResourceId) == null)
            {
                throw new InvalidOperationException("PDF resource not found.");
            }
            PDFResourceDAL.SetPDFResourceActiveStatus(pdfResourceId, isActive);
        }

        // Builds resource.
        private static PDFResource BuildResource(int pdfResourceId, int sectionId, string title, string description, string filePath, int displayOrder)
        {
            string cleanTitle = title == null ? string.Empty : title.Trim();
            if (string.IsNullOrWhiteSpace(cleanTitle))
            {
                throw new ArgumentException("Resource title is required.");
            }

            string cleanPath = filePath == null ? string.Empty : filePath.Trim();
            if (!IsValidPdfPath(cleanPath))
            {
                throw new ArgumentException("File path must be a .pdf file or a valid http(s) address.");
            }

            if (displayOrder < 0)
            {
                throw new ArgumentException("Display order cannot be negative.");
            }

            PDFResource resource = new PDFResource();
            resource.PDFResourceId = pdfResourceId;
            resource.SectionId = sectionId;
            resource.Title = cleanTitle;
            resource.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            resource.FilePath = cleanPath;
            resource.DisplayOrder = displayOrder;
            return resource;
        }

        // Valid PDF sources: local .pdf files by application-relative path
        // (under a folder such as Media/PDFs/), or hosted http(s) addresses.
        // Server file-system paths are never accepted or displayed.
        // Checks is valid pdf path (yes/no answer).
        private static bool IsValidPdfPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            string cleanPath = path.Trim();
            if (cleanPath.StartsWith("~/") || cleanPath.StartsWith("/"))
            {
                return cleanPath.ToLowerInvariant().EndsWith(".pdf");
            }

            Uri uri;
            if (Uri.TryCreate(cleanPath, UriKind.Absolute, out uri))
            {
                if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                {
                    return false;
                }

                string lowerUrl = cleanPath.ToLowerInvariant();
                string[] blocked = new string[] { ".exe", ".bat", ".cmd", ".msi", ".ps1", ".vbs", ".js", ".jar" };
                foreach (string extension in blocked)
                {
                    if (lowerUrl.EndsWith(extension))
                    {
                        return false;
                    }
                }
                return true;
            }
            return false;
        }
    }
}
