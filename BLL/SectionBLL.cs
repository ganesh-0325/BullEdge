using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Business rules for section (checked before anything is saved).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class SectionBLL
    {
        // Gets sections by course.
        public static List<Section> GetSectionsByCourse(int courseId)
        {
            if (courseId <= 0)
            {
                return new List<Section>();
            }
            return SectionDAL.GetSectionsByCourse(courseId);
        }

        // Gets section by id.
        public static Section GetSectionById(int sectionId)
        {
            if (sectionId <= 0)
            {
                return null;
            }
            return SectionDAL.GetSectionById(sectionId);
        }

        // Gets all sections by course.
        public static List<Section> GetAllSectionsByCourse(int courseId)
        {
            if (courseId <= 0)
            {
                return new List<Section>();
            }
            return SectionDAL.GetAllSectionsByCourse(courseId);
        }

        // Handles count sections.
        public static int CountSections(int courseId)
        {
            if (courseId <= 0)
            {
                return 0;
            }
            return SectionDAL.CountByCourse(courseId);
        }

        // Creates a new section.
        public static int CreateSection(int courseId, string title, string description)
        {
            if (CourseDAL.GetCourseById(courseId) == null)
            {
                throw new InvalidOperationException("Course not found.");
            }

            string cleanTitle = title == null ? string.Empty : title.Trim();
            if (string.IsNullOrWhiteSpace(cleanTitle))
            {
                throw new ArgumentException("Section title is required.");
            }

            Section section = new Section();
            section.CourseId = courseId;
            section.Title = cleanTitle;
            section.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            section.DisplayOrder = SectionDAL.GetNextDisplayOrder(courseId);
            return SectionDAL.CreateSection(section);
        }

        // Updates section.
        public static void UpdateSection(int sectionId, string title, string description, int displayOrder)
        {
            Section section = SectionDAL.GetSectionById(sectionId);
            if (section == null)
            {
                throw new InvalidOperationException("Section not found.");
            }

            string cleanTitle = title == null ? string.Empty : title.Trim();
            if (string.IsNullOrWhiteSpace(cleanTitle))
            {
                throw new ArgumentException("Section title is required.");
            }

            if (displayOrder < 0)
            {
                throw new ArgumentException("Display order cannot be negative.");
            }

            section.Title = cleanTitle;
            section.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            section.DisplayOrder = displayOrder;
            SectionDAL.UpdateSection(section);
        }

        // Deletes section.
        public static void DeleteSection(int sectionId)
        {
            if (SectionDAL.GetSectionById(sectionId) == null)
            {
                throw new InvalidOperationException("Section not found.");
            }

            if (SectionDAL.HasChildren(sectionId))
            {
                throw new InvalidOperationException("Remove the videos, resources and quiz in this section first.");
            }

            if (ProgressDAL.ExistsForSection(sectionId))
            {
                throw new InvalidOperationException("Learners already have progress in this section.");
            }

            SectionDAL.DeleteSection(sectionId);
        }

        // Updates section active status.
        public static void SetSectionActiveStatus(int sectionId, bool isActive)
        {
            if (SectionDAL.GetSectionById(sectionId) == null)
            {
                throw new InvalidOperationException("Section not found.");
            }
            SectionDAL.SetSectionActiveStatus(sectionId, isActive);
        }

        // Handles reorder sections.
        public static void ReorderSections(int courseId, List<int> orderedSectionIds)
        {
            if (CourseDAL.GetCourseById(courseId) == null)
            {
                throw new InvalidOperationException("Course not found.");
            }

            if (orderedSectionIds == null || orderedSectionIds.Count == 0)
            {
                throw new ArgumentException("No sections supplied for reordering.");
            }

            List<Section> current = SectionDAL.GetAllSectionsByCourse(courseId);
            if (current.Count != orderedSectionIds.Count)
            {
                throw new ArgumentException("Reorder list must contain every section of the course exactly once.");
            }

            foreach (int sectionId in orderedSectionIds)
            {
                bool belongs = false;
                foreach (Section section in current)
                {
                    if (section.SectionId == sectionId)
                    {
                        belongs = true;
                        break;
                    }
                }
                if (!belongs)
                {
                    throw new ArgumentException("Reorder list contains a section from another course.");
                }
            }

            SectionDAL.ReorderSections(courseId, orderedSectionIds);
        }
    }
}
