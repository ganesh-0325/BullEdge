using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Business rules for video (checked before anything is saved).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class VideoBLL
    {
        // Gets videos by section.
        public static List<Video> GetVideosBySection(int sectionId)
        {
            if (sectionId <= 0)
            {
                return new List<Video>();
            }
            return VideoDAL.GetVideosBySection(sectionId);
        }

        // Gets video by id.
        public static Video GetVideoById(int videoId)
        {
            if (videoId <= 0)
            {
                return null;
            }
            return VideoDAL.GetVideoById(videoId);
        }

        // Gets all videos by section.
        public static List<Video> GetAllVideosBySection(int sectionId)
        {
            if (sectionId <= 0)
            {
                return new List<Video>();
            }
            return VideoDAL.GetAllVideosBySection(sectionId);
        }

        // Creates a new video.
        public static int CreateVideo(int sectionId, string title, string videoUrl, int? durationMinutes, int displayOrder)
        {
            return CreateVideo(sectionId, title, null, videoUrl, durationMinutes, displayOrder);
        }

        // Creates a new video.
        public static int CreateVideo(int sectionId, string title, string description, string videoUrl, int? durationMinutes, int displayOrder)
        {
            if (SectionDAL.GetSectionById(sectionId) == null)
            {
                throw new InvalidOperationException("Section not found.");
            }

            Video video = BuildVideo(0, sectionId, title, description, videoUrl, durationMinutes, displayOrder);
            return VideoDAL.CreateVideo(video);
        }

        // Updates video.
        public static void UpdateVideo(int videoId, int sectionId, string title, string videoUrl, int? durationMinutes, int displayOrder)
        {
            UpdateVideo(videoId, sectionId, title, null, videoUrl, durationMinutes, displayOrder);
        }

        // Updates video.
        public static void UpdateVideo(int videoId, int sectionId, string title, string description, string videoUrl, int? durationMinutes, int displayOrder)
        {
            if (VideoDAL.GetVideoById(videoId) == null)
            {
                throw new InvalidOperationException("Video not found.");
            }

            if (SectionDAL.GetSectionById(sectionId) == null)
            {
                throw new InvalidOperationException("Section not found.");
            }

            Video video = BuildVideo(videoId, sectionId, title, description, videoUrl, durationMinutes, displayOrder);
            VideoDAL.UpdateVideo(video);
        }

        // Deletes video.
        public static void DeleteVideo(int videoId)
        {
            if (VideoDAL.GetVideoById(videoId) == null)
            {
                throw new InvalidOperationException("Video not found.");
            }
            VideoDAL.DeleteVideo(videoId);
        }

        // Updates video active status.
        public static void SetVideoActiveStatus(int videoId, bool isActive)
        {
            if (VideoDAL.GetVideoById(videoId) == null)
            {
                throw new InvalidOperationException("Video not found.");
            }
            VideoDAL.SetVideoActiveStatus(videoId, isActive);
        }

        // Builds video.
        private static Video BuildVideo(int videoId, int sectionId, string title, string description, string videoUrl, int? durationMinutes, int displayOrder)
        {
            string cleanTitle = title == null ? string.Empty : title.Trim();
            if (string.IsNullOrWhiteSpace(cleanTitle))
            {
                throw new ArgumentException("Video title is required.");
            }

            string cleanUrl = videoUrl == null ? string.Empty : videoUrl.Trim();
            if (!IsValidVideoPath(cleanUrl))
            {
                throw new ArgumentException("Video path must be an .mp4/.webm/.ogg file or a valid http(s) address.");
            }

            if (durationMinutes.HasValue && durationMinutes.Value < 0)
            {
                throw new ArgumentException("Video duration cannot be negative.");
            }

            if (displayOrder < 0)
            {
                throw new ArgumentException("Display order cannot be negative.");
            }

            Video video = new Video();
            video.VideoId = videoId;
            video.SectionId = sectionId;
            video.Title = cleanTitle;
            video.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            video.VideoUrl = cleanUrl;
            video.DurationMinutes = durationMinutes;
            video.DisplayOrder = displayOrder;
            return video;
        }

        // Approved video sources: local .mp4/.webm/.ogg files by
        // application-relative path, or hosted http(s) addresses.
        // Anything else (including executables) is rejected.
        // Checks is valid video path (yes/no answer).
        internal static bool IsValidVideoPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            string cleanPath = path.Trim();
            if (cleanPath.StartsWith("~/") || cleanPath.StartsWith("/"))
            {
                string lowerPath = cleanPath.ToLowerInvariant();
                return lowerPath.EndsWith(".mp4") || lowerPath.EndsWith(".webm")
                    || lowerPath.EndsWith(".ogg") || lowerPath.EndsWith(".ogv");
            }

            Uri uri;
            if (Uri.TryCreate(cleanPath, UriKind.Absolute, out uri))
            {
                if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                {
                    return false;
                }

                // Remote content cannot be inspected, but obvious
                // executables and scripts are never valid video sources.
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
