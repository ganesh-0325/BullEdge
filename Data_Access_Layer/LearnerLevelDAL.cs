using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for learner level (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class LearnerLevelDAL
    {
        // Builds level.
        private static LearnerLevel MapLevel(SqlDataReader reader)
        {
            LearnerLevel level = new LearnerLevel();
            level.LearnerLevelId = DbHelper.GetInt32(reader, "LearnerLevelId");
            level.LevelName = DbHelper.GetString(reader, "LevelName");
            level.Description = DbHelper.GetString(reader, "Description");
            level.IsActive = DbHelper.GetBoolean(reader, "IsActive");
            return level;
        }

        // Gets all levels.
        public static List<LearnerLevel> GetAllLevels()
        {
            List<LearnerLevel> levels = new List<LearnerLevel>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT LearnerLevelId, LevelName, Description, IsActive FROM LearnerLevels ORDER BY LearnerLevelId"))
            {
                while (reader.Read())
                {
                    levels.Add(MapLevel(reader));
                }
            }
            return levels;
        }

        // Gets active levels.
        public static List<LearnerLevel> GetActiveLevels()
        {
            List<LearnerLevel> levels = new List<LearnerLevel>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT LearnerLevelId, LevelName, Description, IsActive FROM LearnerLevels WHERE IsActive = 1 ORDER BY LearnerLevelId"))
            {
                while (reader.Read())
                {
                    levels.Add(MapLevel(reader));
                }
            }
            return levels;
        }

        // Kept for existing callers.
        // Gets all.
        public static List<LearnerLevel> GetAll()
        {
            return GetActiveLevels();
        }

        // Gets level by id.
        public static LearnerLevel GetLevelById(int learnerLevelId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT LearnerLevelId, LevelName, Description, IsActive FROM LearnerLevels WHERE LearnerLevelId = @LearnerLevelId",
                DbHelper.MakeParam("@LearnerLevelId", learnerLevelId)))
            {
                if (reader.Read())
                {
                    return MapLevel(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets one row by its ID.
        public static LearnerLevel GetById(int learnerLevelId)
        {
            return GetLevelById(learnerLevelId);
        }

        // Handles name exists.
        public static bool NameExists(string levelName, int excludeLevelId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM LearnerLevels WHERE LOWER(LevelName) = LOWER(@LevelName) AND LearnerLevelId <> @LearnerLevelId",
                DbHelper.MakeParam("@LevelName", levelName),
                DbHelper.MakeParam("@LearnerLevelId", excludeLevelId));
            return System.Convert.ToInt32(result) > 0;
        }

        // Creates a new level.
        public static int CreateLevel(LearnerLevel level)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO LearnerLevels (LevelName, Description, IsActive) VALUES (@LevelName, @Description, 1); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@LevelName", level.LevelName),
                DbHelper.MakeParam("@Description", (object)level.Description));
            return System.Convert.ToInt32(result);
        }

        // Updates level.
        public static void UpdateLevel(LearnerLevel level)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE LearnerLevels SET LevelName = @LevelName, Description = @Description WHERE LearnerLevelId = @LearnerLevelId",
                DbHelper.MakeParam("@LevelName", level.LevelName),
                DbHelper.MakeParam("@Description", (object)level.Description),
                DbHelper.MakeParam("@LearnerLevelId", level.LearnerLevelId));
        }

        // Updates level active status.
        public static void SetLevelActiveStatus(int learnerLevelId, bool isActive)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE LearnerLevels SET IsActive = @IsActive WHERE LearnerLevelId = @LearnerLevelId",
                DbHelper.MakeParam("@IsActive", isActive),
                DbHelper.MakeParam("@LearnerLevelId", learnerLevelId));
        }
    }
}
