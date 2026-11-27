using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for video (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class VideoDAL
    {
        // Builds video.
        private static Video MapVideo(SqlDataReader reader)
        {
            Video video = new Video();
            video.VideoId = DbHelper.GetInt32(reader, "VideoId");
            video.SectionId = DbHelper.GetInt32(reader, "SectionId");
            video.Title = DbHelper.GetString(reader, "Title");
            video.VideoUrl = DbHelper.GetString(reader, "VideoUrl");
            video.DurationMinutes = DbHelper.GetNullableInt32(reader, "DurationMinutes");
            video.DisplayOrder = DbHelper.GetInt32(reader, "DisplayOrder");
            video.Description = DbHelper.GetString(reader, "Description");
            video.IsActive = DbHelper.GetBoolean(reader, "IsActive");
            return video;
        }

        // Gets videos by section.
        public static List<Video> GetVideosBySection(int sectionId)
        {
            List<Video> videos = new List<Video>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT VideoId, SectionId, Title, Description, VideoUrl, DurationMinutes, DisplayOrder, IsActive FROM Videos WHERE SectionId = @SectionId AND IsActive = 1 ORDER BY DisplayOrder",
                DbHelper.MakeParam("@SectionId", sectionId)))
            {
                while (reader.Read())
                {
                    videos.Add(MapVideo(reader));
                }
            }
            return videos;
        }

        // Kept for existing callers.
        // Gets by section.
        public static List<Video> GetBySection(int sectionId)
        {
            return GetVideosBySection(sectionId);
        }

        // Gets all videos by section.
        public static List<Video> GetAllVideosBySection(int sectionId)
        {
            List<Video> videos = new List<Video>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT VideoId, SectionId, Title, Description, VideoUrl, DurationMinutes, DisplayOrder, IsActive FROM Videos WHERE SectionId = @SectionId ORDER BY DisplayOrder",
                DbHelper.MakeParam("@SectionId", sectionId)))
            {
                while (reader.Read())
                {
                    videos.Add(MapVideo(reader));
                }
            }
            return videos;
        }

        // Gets video by id.
        public static Video GetVideoById(int videoId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT VideoId, SectionId, Title, Description, VideoUrl, DurationMinutes, DisplayOrder, IsActive FROM Videos WHERE VideoId = @VideoId",
                DbHelper.MakeParam("@VideoId", videoId)))
            {
                if (reader.Read())
                {
                    return MapVideo(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets one row by its ID.
        public static Video GetById(int videoId)
        {
            return GetVideoById(videoId);
        }

        // Creates a new video.
        public static int CreateVideo(Video video)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO Videos (SectionId, Title, Description, VideoUrl, DurationMinutes, DisplayOrder, IsActive) " +
                "VALUES (@SectionId, @Title, @Description, @VideoUrl, @DurationMinutes, @DisplayOrder, 1); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@SectionId", video.SectionId),
                DbHelper.MakeParam("@Title", video.Title),
                DbHelper.MakeParam("@Description", (object)video.Description),
                DbHelper.MakeParam("@VideoUrl", video.VideoUrl),
                DbHelper.MakeParam("@DurationMinutes", (object)video.DurationMinutes),
                DbHelper.MakeParam("@DisplayOrder", video.DisplayOrder));
            return System.Convert.ToInt32(result);
        }

        // Updates video.
        public static void UpdateVideo(Video video)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Videos SET SectionId = @SectionId, Title = @Title, Description = @Description, VideoUrl = @VideoUrl, DurationMinutes = @DurationMinutes, DisplayOrder = @DisplayOrder WHERE VideoId = @VideoId",
                DbHelper.MakeParam("@SectionId", video.SectionId),
                DbHelper.MakeParam("@Title", video.Title),
                DbHelper.MakeParam("@Description", (object)video.Description),
                DbHelper.MakeParam("@VideoUrl", video.VideoUrl),
                DbHelper.MakeParam("@DurationMinutes", (object)video.DurationMinutes),
                DbHelper.MakeParam("@DisplayOrder", video.DisplayOrder),
                DbHelper.MakeParam("@VideoId", video.VideoId));
        }

        // Deletes video.
        public static void DeleteVideo(int videoId)
        {
            DbHelper.ExecuteNonQuery(
                "DELETE FROM Videos WHERE VideoId = @VideoId",
                DbHelper.MakeParam("@VideoId", videoId));
        }

        // Updates video active status.
        public static void SetVideoActiveStatus(int videoId, bool isActive)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Videos SET IsActive = @IsActive WHERE VideoId = @VideoId",
                DbHelper.MakeParam("@IsActive", isActive),
                DbHelper.MakeParam("@VideoId", videoId));
        }
    }
}
