using SmartECommerceStore1.Data;
using SmartECommerceStore1.Model;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartECommerceStore1.DAL
{
    public class CategoryDAL
    {
        private readonly DatabaseContext _dbContext;

        public CategoryDAL()
        {
            _dbContext = new DatabaseContext();
        }

        // الحصول على جميع الأقسام النشطة
        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();

            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = @"
                    SELECT CatID, CategoryName, CategoryDesc, CreatedDate, CreatedBy, IsActive 
                    FROM tblCategory 
                    WHERE IsActive = 1 
                    ORDER BY CategoryName";

                SqlCommand cmd = new SqlCommand(query, con);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Category category = new Category
                        {
                            CatID = Convert.ToInt32(reader["CatID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            CategoryDesc = reader["CategoryDesc"] != DBNull.Value ?
                                          reader["CategoryDesc"].ToString() : string.Empty,
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            CreatedBy = reader["CreatedBy"] != DBNull.Value ?
                                       reader["CreatedBy"].ToString() : "System",
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        };
                        categories.Add(category);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في جلب الأقسام: {ex.Message}");
                }
            }

            return categories;
        }

        // الحصول على قسم بواسطة ID
        public Category GetCategoryById(int categoryId)
        {
            Category category = null;

            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = @"
                    SELECT CatID, CategoryName, CategoryDesc, CreatedDate, CreatedBy, IsActive 
                    FROM tblCategory 
                    WHERE CatID = @CatID AND IsActive = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CatID", categoryId);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        category = new Category
                        {
                            CatID = Convert.ToInt32(reader["CatID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            CategoryDesc = reader["CategoryDesc"] != DBNull.Value ?
                                          reader["CategoryDesc"].ToString() : string.Empty,
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            CreatedBy = reader["CreatedBy"] != DBNull.Value ?
                                       reader["CreatedBy"].ToString() : "System",
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        };
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في جلب القسم: {ex.Message}");
                }
            }

            return category;
        }

        // إضافة قسم جديد
        public int AddCategory(Category category)
        {
            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = @"
                    INSERT INTO tblCategory (CategoryName, CategoryDesc, CreatedBy)
                    OUTPUT INSERTED.CatID
                    VALUES (@CategoryName, @CategoryDesc, @CreatedBy)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                cmd.Parameters.AddWithValue("@CategoryDesc",
                    string.IsNullOrEmpty(category.CategoryDesc) ? (object)DBNull.Value : category.CategoryDesc);
                cmd.Parameters.AddWithValue("@CreatedBy",
                    string.IsNullOrEmpty(category.CreatedBy) ? "System" : category.CreatedBy);

                try
                {
                    con.Open();
                    int newCategoryId = Convert.ToInt32(cmd.ExecuteScalar());
                    return newCategoryId;
                }
                catch (SqlException sqlEx) when (sqlEx.Number == 2627) // تكرار مفتاح
                {
                    throw new Exception($"اسم القسم '{category.CategoryName}' موجود مسبقاً.");
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في إضافة القسم: {ex.Message}");
                }
            }
        }

        // تحديث قسم
        public bool UpdateCategory(Category category)
        {
            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = @"
                    UPDATE tblCategory 
                    SET CategoryName = @CategoryName, 
                        CategoryDesc = @CategoryDesc
                    WHERE CatID = @CatID AND IsActive = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CatID", category.CatID);
                cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                cmd.Parameters.AddWithValue("@CategoryDesc",
                    string.IsNullOrEmpty(category.CategoryDesc) ? (object)DBNull.Value : category.CategoryDesc);

                try
                {
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (SqlException sqlEx) when (sqlEx.Number == 2627) // تكرار مفتاح
                {
                    throw new Exception($"اسم القسم '{category.CategoryName}' موجود مسبقاً.");
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في تحديث القسم: {ex.Message}");
                }
            }
        }

        // حذف قسم (Soft Delete - تغيير حالة النشاط)
        public bool DeleteCategory(int categoryId)
        {
            // التحقق أولاً إذا كان القسم مستخدمًا في المنتجات
            if (IsCategoryUsedInProducts(categoryId))
            {
                throw new Exception("لا يمكن حذف القسم لأنه مستخدم في منتجات حالية.");
            }

            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = @"
                    UPDATE tblCategory 
                    SET IsActive = 0 
                    WHERE CatID = @CatID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CatID", categoryId);

                try
                {
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في حذف القسم: {ex.Message}");
                }
            }
        }

        // التحقق مما إذا كان القسم مستخدمًا في المنتجات
        public bool IsCategoryUsedInProducts(int categoryId)
        {
            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM tblProduct WHERE ProdCatID = @CatID AND IsActive = 1";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CatID", categoryId);

                try
                {
                    con.Open();
                    int productCount = Convert.ToInt32(cmd.ExecuteScalar());
                    return productCount > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في التحقق من استخدام القسم: {ex.Message}");
                }
            }
        }

        // التحقق من وجود اسم القسم
        public bool IsCategoryNameExists(string categoryName, int excludeCategoryId = 0)
        {
            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = @"
                    SELECT COUNT(*) 
                    FROM tblCategory 
                    WHERE CategoryName = @CategoryName 
                    AND IsActive = 1 
                    AND CatID != @ExcludeCategoryId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CategoryName", categoryName);
                cmd.Parameters.AddWithValue("@ExcludeCategoryId", excludeCategoryId);

                try
                {
                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في التحقق من اسم القسم: {ex.Message}");
                }
            }
        }

        // الحصول على عدد الأقسام
        public int GetCategoriesCount()
        {
            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM tblCategory WHERE IsActive = 1";
                SqlCommand cmd = new SqlCommand(query, con);

                try
                {
                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في حساب عدد الأقسام: {ex.Message}");
                }
            }
        }

        // البحث عن الأقسام بالاسم
        public List<Category> SearchCategories(string searchText)
        {
            List<Category> categories = new List<Category>();

            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = @"
                    SELECT CatID, CategoryName, CategoryDesc, CreatedDate, CreatedBy, IsActive 
                    FROM tblCategory 
                    WHERE IsActive = 1 
                    AND (CategoryName LIKE @SearchText OR CategoryDesc LIKE @SearchText)
                    ORDER BY CategoryName";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SearchText", $"%{searchText}%");

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Category category = new Category
                        {
                            CatID = Convert.ToInt32(reader["CatID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            CategoryDesc = reader["CategoryDesc"] != DBNull.Value ?
                                          reader["CategoryDesc"].ToString() : string.Empty,
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            CreatedBy = reader["CreatedBy"] != DBNull.Value ?
                                       reader["CreatedBy"].ToString() : "System",
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        };
                        categories.Add(category);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في البحث عن الأقسام: {ex.Message}");
                }
            }

            return categories;
        }
    }
}
