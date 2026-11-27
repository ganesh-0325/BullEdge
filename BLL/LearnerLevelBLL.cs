using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Business rules for learner level (checked before anything is saved).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class LearnerLevelBLL
    {
        // Gets all levels.
        public static List<LearnerLevel> GetAllLevels()
        {
            return LearnerLevelDAL.GetAllLevels();
        }

        // Gets active levels.
        public static List<LearnerLevel> GetActiveLevels()
        {
            return LearnerLevelDAL.GetActiveLevels();
        }

        // Gets level by id.
        public static LearnerLevel GetLevelById(int learnerLevelId)
        {
            if (learnerLevelId <= 0)
            {
                return null;
            }
            return LearnerLevelDAL.GetLevelById(learnerLevelId);
        }

        // Creates a new level.
        public static int CreateLevel(string levelName, string description)
        {
            string cleanName = levelName == null ? string.Empty : levelName.Trim();
            if (string.IsNullOrWhiteSpace(cleanName))
            {
                throw new ArgumentException("Level name is required.");
            }

            if (LearnerLevelDAL.NameExists(cleanName, 0))
            {
                throw new InvalidOperationException("A level with this name already exists.");
            }

            LearnerLevel level = new LearnerLevel();
            level.LevelName = cleanName;
            level.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            return LearnerLevelDAL.CreateLevel(level);
        }

        // Updates level.
        public static void UpdateLevel(int learnerLevelId, string levelName, string description)
        {
            if (LearnerLevelDAL.GetLevelById(learnerLevelId) == null)
            {
                throw new InvalidOperationException("Level not found.");
            }

            string cleanName = levelName == null ? string.Empty : levelName.Trim();
            if (string.IsNullOrWhiteSpace(cleanName))
            {
                throw new ArgumentException("Level name is required.");
            }

            if (LearnerLevelDAL.NameExists(cleanName, learnerLevelId))
            {
                throw new InvalidOperationException("Another level already uses this name.");
            }

            LearnerLevel level = new LearnerLevel();
            level.LearnerLevelId = learnerLevelId;
            level.LevelName = cleanName;
            level.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            LearnerLevelDAL.UpdateLevel(level);
        }

        // Updates level active status.
        public static void SetLevelActiveStatus(int learnerLevelId, bool isActive)
        {
            if (LearnerLevelDAL.GetLevelById(learnerLevelId) == null)
            {
                throw new InvalidOperationException("Level not found.");
            }
            LearnerLevelDAL.SetLevelActiveStatus(learnerLevelId, isActive);
        }
    }
}
