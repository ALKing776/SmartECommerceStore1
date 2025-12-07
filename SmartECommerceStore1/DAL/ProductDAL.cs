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
    public class ProductDAL
    {
            private readonly DatabaseContext _dbContext;

            public ProductDAL()
            {
                _dbContext = new DatabaseContext();
            }

            // الحصول على جميع المنتجات النشطة
            public List<Product> GetAllProducts()
            {
                List<Product> products = new List<Product>();

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT p.ProdID, p.ProdName, p.ProdCatID, p.ProdPrice, p.ProdQty, 
                           p.Description, p.Barcode, p.CreatedDate, p.CreatedBy, p.IsActive,
                           c.CategoryName
                    FROM tblProduct p
                    LEFT JOIN tblCategory c ON p.ProdCatID = c.CatID
                    WHERE p.IsActive = 1 
                    ORDER BY p.ProdName";

                    SqlCommand cmd = new SqlCommand(query, con);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                ProdID = Convert.ToInt32(reader["ProdID"]),
                                ProdName = reader["ProdName"].ToString(),
                                ProdCatID = Convert.ToInt32(reader["ProdCatID"]),
                                CategoryName = reader["CategoryName"] != DBNull.Value ?
                                              reader["CategoryName"].ToString() : "غير محدد",
                                ProdPrice = Convert.ToDecimal(reader["ProdPrice"]),
                                ProdQty = Convert.ToInt32(reader["ProdQty"]),
                                Description = reader["Description"] != DBNull.Value ?
                                             reader["Description"].ToString() : string.Empty,
                                Barcode = reader["Barcode"] != DBNull.Value ?
                                         reader["Barcode"].ToString() : string.Empty,
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                                CreatedBy = reader["CreatedBy"] != DBNull.Value ?
                                           reader["CreatedBy"].ToString() : "System",
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                            products.Add(product);
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب المنتجات: {ex.Message}");
                    }
                }

                return products;
            }

            // الحصول على منتج بواسطة ID
            public Product GetProductById(int productId)
            {
                Product product = null;

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT p.ProdID, p.ProdName, p.ProdCatID, p.ProdPrice, p.ProdQty, 
                           p.Description, p.Barcode, p.CreatedDate, p.CreatedBy, p.IsActive,
                           c.CategoryName
                    FROM tblProduct p
                    LEFT JOIN tblCategory c ON p.ProdCatID = c.CatID
                    WHERE p.ProdID = @ProdID AND p.IsActive = 1";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProdID", productId);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            product = new Product
                            {
                                ProdID = Convert.ToInt32(reader["ProdID"]),
                                ProdName = reader["ProdName"].ToString(),
                                ProdCatID = Convert.ToInt32(reader["ProdCatID"]),
                                CategoryName = reader["CategoryName"] != DBNull.Value ?
                                              reader["CategoryName"].ToString() : "غير محدد",
                                ProdPrice = Convert.ToDecimal(reader["ProdPrice"]),
                                ProdQty = Convert.ToInt32(reader["ProdQty"]),
                                Description = reader["Description"] != DBNull.Value ?
                                             reader["Description"].ToString() : string.Empty,
                                Barcode = reader["Barcode"] != DBNull.Value ?
                                         reader["Barcode"].ToString() : string.Empty,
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
                        throw new Exception($"خطأ في جلب المنتج: {ex.Message}");
                    }
                }

                return product;
            }

            // إضافة منتج جديد
            public int AddProduct(Product product)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    INSERT INTO tblProduct 
                    (ProdName, ProdCatID, ProdPrice, ProdQty, Description, Barcode, CreatedBy)
                    OUTPUT INSERTED.ProdID
                    VALUES (@ProdName, @ProdCatID, @ProdPrice, @ProdQty, @Description, @Barcode, @CreatedBy)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ProdName", product.ProdName);
                    cmd.Parameters.AddWithValue("@ProdCatID", product.ProdCatID);
                    cmd.Parameters.AddWithValue("@ProdPrice", product.ProdPrice);
                    cmd.Parameters.AddWithValue("@ProdQty", product.ProdQty);
                    cmd.Parameters.AddWithValue("@Description",
                        string.IsNullOrEmpty(product.Description) ? (object)DBNull.Value : product.Description);
                    cmd.Parameters.AddWithValue("@Barcode",
                        string.IsNullOrEmpty(product.Barcode) ? (object)DBNull.Value : product.Barcode);
                    cmd.Parameters.AddWithValue("@CreatedBy",
                        string.IsNullOrEmpty(product.CreatedBy) ? "System" : product.CreatedBy);

                    try
                    {
                        con.Open();
                        int newProductId = Convert.ToInt32(cmd.ExecuteScalar());
                        return newProductId;
                    }
                    catch (SqlException sqlEx) when (sqlEx.Number == 2627) // تكرار مفتاح
                    {
                        if (sqlEx.Message.Contains("ProdName"))
                            throw new Exception($"اسم المنتج '{product.ProdName}' موجود مسبقاً.");
                        else if (sqlEx.Message.Contains("Barcode"))
                            throw new Exception($"الباركود '{product.Barcode}' موجود مسبقاً.");
                        else
                            throw new Exception($"تكرار في البيانات: {sqlEx.Message}");
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في إضافة المنتج: {ex.Message}");
                    }
                }
            }

            // تحديث منتج
            public bool UpdateProduct(Product product)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    UPDATE tblProduct 
                    SET ProdName = @ProdName, 
                        ProdCatID = @ProdCatID,
                        ProdPrice = @ProdPrice,
                        ProdQty = @ProdQty,
                        Description = @Description,
                        Barcode = @Barcode
                    WHERE ProdID = @ProdID AND IsActive = 1";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ProdID", product.ProdID);
                    cmd.Parameters.AddWithValue("@ProdName", product.ProdName);
                    cmd.Parameters.AddWithValue("@ProdCatID", product.ProdCatID);
                    cmd.Parameters.AddWithValue("@ProdPrice", product.ProdPrice);
                    cmd.Parameters.AddWithValue("@ProdQty", product.ProdQty);
                    cmd.Parameters.AddWithValue("@Description",
                        string.IsNullOrEmpty(product.Description) ? (object)DBNull.Value : product.Description);
                    cmd.Parameters.AddWithValue("@Barcode",
                        string.IsNullOrEmpty(product.Barcode) ? (object)DBNull.Value : product.Barcode);

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (SqlException sqlEx) when (sqlEx.Number == 2627) // تكرار مفتاح
                    {
                        if (sqlEx.Message.Contains("ProdName"))
                            throw new Exception($"اسم المنتج '{product.ProdName}' موجود مسبقاً.");
                        else if (sqlEx.Message.Contains("Barcode"))
                            throw new Exception($"الباركود '{product.Barcode}' موجود مسبقاً.");
                        else
                            throw new Exception($"تكرار في البيانات: {sqlEx.Message}");
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في تحديث المنتج: {ex.Message}");
                    }
                }
            }

            // حذف منتج (Soft Delete - تغيير حالة النشاط)
            public bool DeleteProduct(int productId)
            {
                // التحقق أولاً إذا كان المنتج مستخدم في فواتير
                if (IsProductUsedInBills(productId))
                {
                    throw new Exception("لا يمكن حذف المنتج لأنه مستخدم في فواتير مبيعات.");
                }

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    UPDATE tblProduct 
                    SET IsActive = 0 
                    WHERE ProdID = @ProdID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProdID", productId);

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في حذف المنتج: {ex.Message}");
                    }
                }
            }

            // التحقق مما إذا كان المنتج مستخدم في فواتير
            public bool IsProductUsedInBills(int productId)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = "SELECT COUNT(*) FROM tblBillDetails WHERE ProdID = @ProdID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProdID", productId);

                    try
                    {
                        con.Open();
                        int billCount = Convert.ToInt32(cmd.ExecuteScalar());
                        return billCount > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في التحقق من استخدام المنتج: {ex.Message}");
                    }
                }
            }

            // التحقق من وجود اسم المنتج في نفس القسم
            public bool IsProductNameExists(string productName, int categoryId, int excludeProductId = 0)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT COUNT(*) 
                    FROM tblProduct 
                    WHERE ProdName = @ProdName 
                    AND ProdCatID = @ProdCatID
                    AND IsActive = 1 
                    AND ProdID != @ExcludeProductId";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProdName", productName);
                    cmd.Parameters.AddWithValue("@ProdCatID", categoryId);
                    cmd.Parameters.AddWithValue("@ExcludeProductId", excludeProductId);

                    try
                    {
                        con.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في التحقق من اسم المنتج: {ex.Message}");
                    }
                }
            }

            // التحقق من وجود الباركود
            public bool IsBarcodeExists(string barcode, int excludeProductId = 0)
            {
                if (string.IsNullOrEmpty(barcode))
                    return false;

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT COUNT(*) 
                    FROM tblProduct 
                    WHERE Barcode = @Barcode
                    AND IsActive = 1 
                    AND ProdID != @ExcludeProductId";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Barcode", barcode);
                    cmd.Parameters.AddWithValue("@ExcludeProductId", excludeProductId);

                    try
                    {
                        con.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في التحقق من الباركود: {ex.Message}");
                    }
                }
            }

            // الحصول على عدد المنتجات
            public int GetProductsCount()
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = "SELECT COUNT(*) FROM tblProduct WHERE IsActive = 1";
                    SqlCommand cmd = new SqlCommand(query, con);

                    try
                    {
                        con.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في حساب عدد المنتجات: {ex.Message}");
                    }
                }
            }

            // البحث عن المنتجات
            public List<Product> SearchProducts(string searchText, int? categoryId = null)
            {
                List<Product> products = new List<Product>();

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT p.ProdID, p.ProdName, p.ProdCatID, p.ProdPrice, p.ProdQty, 
                           p.Description, p.Barcode, p.CreatedDate, p.CreatedBy, p.IsActive,
                           c.CategoryName
                    FROM tblProduct p
                    LEFT JOIN tblCategory c ON p.ProdCatID = c.CatID
                    WHERE p.IsActive = 1 
                    AND (p.ProdName LIKE @SearchText 
                         OR p.Description LIKE @SearchText 
                         OR p.Barcode LIKE @SearchText)";

                    if (categoryId.HasValue && categoryId.Value > 0)
                    {
                        query += " AND p.ProdCatID = @ProdCatID";
                    }

                    query += " ORDER BY p.ProdName";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SearchText", $"%{searchText}%");

                    if (categoryId.HasValue && categoryId.Value > 0)
                    {
                        cmd.Parameters.AddWithValue("@ProdCatID", categoryId.Value);
                    }

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                ProdID = Convert.ToInt32(reader["ProdID"]),
                                ProdName = reader["ProdName"].ToString(),
                                ProdCatID = Convert.ToInt32(reader["ProdCatID"]),
                                CategoryName = reader["CategoryName"] != DBNull.Value ?
                                              reader["CategoryName"].ToString() : "غير محدد",
                                ProdPrice = Convert.ToDecimal(reader["ProdPrice"]),
                                ProdQty = Convert.ToInt32(reader["ProdQty"]),
                                Description = reader["Description"] != DBNull.Value ?
                                             reader["Description"].ToString() : string.Empty,
                                Barcode = reader["Barcode"] != DBNull.Value ?
                                         reader["Barcode"].ToString() : string.Empty,
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                                CreatedBy = reader["CreatedBy"] != DBNull.Value ?
                                           reader["CreatedBy"].ToString() : "System",
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                            products.Add(product);
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في البحث عن المنتجات: {ex.Message}");
                    }
                }

                return products;
            }

            // الحصول على المنتجات حسب القسم
            public List<Product> GetProductsByCategory(int categoryId)
            {
                return SearchProducts("", categoryId);
            }

            // تحديث كمية المنتج بعد البيع
            public bool UpdateProductQuantity(int productId, int quantitySold)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    UPDATE tblProduct 
                    SET ProdQty = ProdQty - @QuantitySold 
                    WHERE ProdID = @ProdID 
                    AND ProdQty >= @QuantitySold 
                    AND IsActive = 1";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProdID", productId);
                    cmd.Parameters.AddWithValue("@QuantitySold", quantitySold);

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في تحديث كمية المنتج: {ex.Message}");
                    }
                }
            }

            // الحصول على المنتجات التي تحت مستوى إعادة الطلب
            public List<Product> GetLowStockProducts(int reorderLevel = 10)
            {
                List<Product> products = new List<Product>();

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT p.ProdID, p.ProdName, p.ProdCatID, p.ProdPrice, p.ProdQty, 
                           p.Description, p.Barcode, p.CreatedDate, p.CreatedBy, p.IsActive,
                           c.CategoryName
                    FROM tblProduct p
                    LEFT JOIN tblCategory c ON p.ProdCatID = c.CatID
                    WHERE p.IsActive = 1 
                    AND p.ProdQty <= @ReorderLevel
                    ORDER BY p.ProdQty ASC";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ReorderLevel", reorderLevel);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                ProdID = Convert.ToInt32(reader["ProdID"]),
                                ProdName = reader["ProdName"].ToString(),
                                ProdCatID = Convert.ToInt32(reader["ProdCatID"]),
                                CategoryName = reader["CategoryName"] != DBNull.Value ?
                                              reader["CategoryName"].ToString() : "غير محدد",
                                ProdPrice = Convert.ToDecimal(reader["ProdPrice"]),
                                ProdQty = Convert.ToInt32(reader["ProdQty"]),
                                Description = reader["Description"] != DBNull.Value ?
                                             reader["Description"].ToString() : string.Empty,
                                Barcode = reader["Barcode"] != DBNull.Value ?
                                         reader["Barcode"].ToString() : string.Empty,
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                                CreatedBy = reader["CreatedBy"] != DBNull.Value ?
                                           reader["CreatedBy"].ToString() : "System",
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                            products.Add(product);
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب المنتجات منخفضة المخزون: {ex.Message}");
                    }
                }

                return products;
            }

            // الحصول على إجمالي قيمة المخزون
            public decimal GetTotalInventoryValue()
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = "SELECT SUM(ProdPrice * ProdQty) FROM tblProduct WHERE IsActive = 1";
                    SqlCommand cmd = new SqlCommand(query, con);

                    try
                    {
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في حساب قيمة المخزون: {ex.Message}");
                    }
                }
            }
        }
    }

