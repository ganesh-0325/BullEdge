using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Models;

// BullEdge: Business rules for category (checked before anything is saved).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class CategoryBLL
    {
        // Gets all categories.
        public static List<Category> GetAllCategories()
        {
            return CategoryDAL.GetAllCategories();
        }

        // Gets active categories.
        public static List<Category> GetActiveCategories()
        {
            return CategoryDAL.GetActiveCategories();
        }

        // Gets category by id.
        public static Category GetCategoryById(int categoryId)
        {
            if (categoryId <= 0)
            {
                return null;
            }
            return CategoryDAL.GetCategoryById(categoryId);
        }

        // Creates a new category.
        public static int CreateCategory(string categoryName, string description)
        {
            string cleanName = categoryName == null ? string.Empty : categoryName.Trim();
            if (string.IsNullOrWhiteSpace(cleanName))
            {
                throw new ArgumentException("Category name is required.");
            }

            if (CategoryDAL.NameExists(cleanName, 0))
            {
                throw new InvalidOperationException("A category with this name already exists.");
            }

            Category category = new Category();
            category.CategoryName = cleanName;
            category.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            return CategoryDAL.CreateCategory(category);
        }

        // Updates category.
        public static void UpdateCategory(int categoryId, string categoryName, string description)
        {
            if (CategoryDAL.GetCategoryById(categoryId) == null)
            {
                throw new InvalidOperationException("Category not found.");
            }

            string cleanName = categoryName == null ? string.Empty : categoryName.Trim();
            if (string.IsNullOrWhiteSpace(cleanName))
            {
                throw new ArgumentException("Category name is required.");
            }

            if (CategoryDAL.NameExists(cleanName, categoryId))
            {
                throw new InvalidOperationException("Another category already uses this name.");
            }

            Category category = new Category();
            category.CategoryId = categoryId;
            category.CategoryName = cleanName;
            category.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            CategoryDAL.UpdateCategory(category);
        }

        // Updates category active status.
        public static void SetCategoryActiveStatus(int categoryId, bool isActive)
        {
            if (CategoryDAL.GetCategoryById(categoryId) == null)
            {
                throw new InvalidOperationException("Category not found.");
            }
            CategoryDAL.SetCategoryActiveStatus(categoryId, isActive);
        }
    }
}
