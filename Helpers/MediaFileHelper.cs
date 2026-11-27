using System;
using System.IO;
using System.Web;

// BullEdge: Checks uploaded video/PDF files and saves them with safe names.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Helpers
{
    public static class MediaFileHelper
    {
        public const long MaxVideoBytes = 524288000;
        public const long MaxPdfBytes = 52428800;
        public const long MaxImageBytes = 5242880;

        private static readonly string[] VideoExtensions = new string[] { ".mp4", ".webm", ".ogg", ".ogv" };
        private static readonly string[] PdfExtensions = new string[] { ".pdf" };
        private static readonly string[] ImageExtensions = new string[] { ".jpg", ".jpeg", ".png", ".webp" };

        // Creates a new video.
        public static string SaveVideo(HttpPostedFile file)
        {
            return SaveFile(file, "~/Media/Videos/", VideoExtensions, MaxVideoBytes);
        }

        // Creates a new pdf.
        public static string SavePdf(HttpPostedFile file)
        {
            return SaveFile(file, "~/Media/PDFs/", PdfExtensions, MaxPdfBytes);
        }

        // Creates a new thumbnail.
        public static string SaveThumbnail(HttpPostedFile file)
        {
            return SaveFile(file, "~/Media/Courses/", ImageExtensions, MaxImageBytes);
        }

        // Turns a stored media path into a URL the browser can load.
        // Returns null when there is no usable path.
        public static string ResolveClientUrl(string storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath))
            {
                return null;
            }

            string clean = storedPath.Trim();
            if (clean == "#")
            {
                return null;
            }

            if (clean.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || clean.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || clean.StartsWith("//", StringComparison.Ordinal))
            {
                return clean;
            }

            if (clean.StartsWith("~/", StringComparison.Ordinal))
            {
                return VirtualPathUtility.ToAbsolute(clean);
            }

            if (clean.StartsWith("/", StringComparison.Ordinal))
            {
                return clean;
            }

            return null;
        }

        // Renders the visual block of a course card: the uploaded thumbnail when one
        // exists, otherwise the coloured gradient with the course initials.
        public static string BuildCourseVisual(string storedPath, string title, string initials)
        {
            string url = ResolveClientUrl(storedPath);
            if (!string.IsNullOrEmpty(url))
            {
                return "<img src=\"" + HttpUtility.HtmlEncode(url) + "\" alt=\""
                    + HttpUtility.HtmlEncode(title ?? string.Empty) + "\" loading=\"lazy\" />";
            }

            return "<span class=\"course-visual-text\">"
                + HttpUtility.HtmlEncode(initials ?? string.Empty) + "</span>";
        }

        // Deletes media file.
        public static void DeleteMediaFile(string appRelativePath)        {
            if (string.IsNullOrWhiteSpace(appRelativePath))
            {
                return;
            }

            string clean = appRelativePath.Trim();
            if (clean == "#" || clean.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (!clean.StartsWith("~/Media/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                string physical = HttpContext.Current.Server.MapPath(clean);
                string root = HttpContext.Current.Server.MapPath("~/Media/");
                if (!physical.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                if (File.Exists(physical))
                {
                    File.Delete(physical);
                }
            }
            catch
            {
            }
        }

        // Creates a new file.
        private static string SaveFile(HttpPostedFile file, string folder, string[] allowed, long maxBytes)
        {
            if (file == null || file.ContentLength == 0)
            {
                throw new ArgumentException("Please choose a file to upload.");
            }

            if (file.ContentLength > maxBytes)
            {
                throw new ArgumentException("File is too large.");
            }

            string extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension))
            {
                throw new ArgumentException("File must have a valid extension.");
            }

            extension = extension.ToLowerInvariant();
            bool allowedExtension = false;
            foreach (string item in allowed)
            {
                if (item == extension)
                {
                    allowedExtension = true;
                    break;
                }
            }

            if (!allowedExtension)
            {
                throw new ArgumentException("File type is not allowed.");
            }

            string physicalFolder = HttpContext.Current.Server.MapPath(folder);
            if (!Directory.Exists(physicalFolder))
            {
                Directory.CreateDirectory(physicalFolder);
            }

            string safeName = Guid.NewGuid().ToString("N") + extension;
            string physicalPath = Path.Combine(physicalFolder, safeName);
            file.SaveAs(physicalPath);

            return folder + safeName;
        }
    }
}
