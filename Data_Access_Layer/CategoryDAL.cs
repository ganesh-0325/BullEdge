using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for category (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class CategoryDAL
    {
        // Builds category.
        private static Category MapCategory(SqlDataReader reader)
        {
            Category category = new Category();
            category.CategoryId = DbHelper.GetInt32(reader, "CategoryId");
            category.CategoryName = DbHelper.GetString(reader, "CategoryName");
            category.Description = DbHelper.GetString(reader, "Description");
            category.IsActive = DbHelper.GetBoolean(reader, "IsActive");
            return category;
        }

        // Gets all categories.
        public static List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT CategoryId, CategoryName, Description, IsActive FROM Categories ORDER BY CategoryName"))
            {
                while (reader.Read())
                {
                    categories.Add(MapCategory(reader));
                }
            }
            return categories;
        }

        // Gets active categories.
        public static List<Category> GetActiveCategories()
        {
            List<Category> categories = new List<Category>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT CategoryId, CategoryName, Description, IsActive FROM Categories WHERE IsActive = 1 ORDER BY CategoryName"))
            {
                while (reader.Read())
                {
                    categories.Add(MapCategory(reader));
                }
            }
            return categories;
        }

        // Kept for existing callers: the public site lists active categories.
        // Gets all.
        public static List<Category> GetAll()
        {
            return GetActiveCategories();
        }

        // Gets category by id.
        public static Category GetCategoryById(int categoryId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT CategoryId, CategoryName, Description, IsActive FROM Categories WHERE CategoryId = @CategoryId",
                DbHelper.MakeParam("@CategoryId", categoryId)))
            {
                if (reader.Read())
                {
                    return MapCategory(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets one row by its ID.
        public static Category GetById(int categoryId)
        {
            return GetCategoryById(categoryId);
        }

        // Handles name exists.
        public static bool NameExists(string categoryName, int excludeCategoryId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Categories WHERE LOWER(CategoryName) = LOWER(@CategoryName) AND CategoryId <> @CategoryId",
                DbHelper.MakeParam("@CategoryName", categoryName),
                DbHelper.MakeParam("@CategoryId", excludeCategoryId));
            return System.Convert.ToInt32(result) > 0;
        }

        // Creates a new category.
        public static int CreateCategory(Category category)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO Categories (CategoryName, Description, IsActive) VALUES (@CategoryName, @Description, 1); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@CategoryName", category.CategoryName),
                DbHelper.MakeParam("@Description", (object)category.Description));
            return System.Convert.ToInt32(result);
        }

        // Updates category.
        public static void UpdateCategory(Category category)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Categories SET CategoryName = @CategoryName, Description = @Description WHERE CategoryId = @CategoryId",
                DbHelper.MakeParam("@CategoryName", category.CategoryName),
                DbHelper.MakeParam("@Description", (object)category.Description),
                DbHelper.MakeParam("@CategoryId", category.CategoryId));
        }

        // Updates category active status.
        public static void SetCategoryActiveStatus(int categoryId, bool isActive)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Categories SET IsActive = @IsActive WHERE CategoryId = @CategoryId",
                DbHelper.MakeParam("@IsActive", isActive),
                DbHelper.MakeParam("@CategoryId", categoryId));
        }
    }
}
