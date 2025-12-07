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
        public class SellerDAL
        {
            private readonly DatabaseContext _dbContext;

            public SellerDAL()
            {
                _dbContext = new DatabaseContext();
            }

            // الحصول على جميع البائعين النشطين
            public List<Seller> GetAllSellers()
            {
                List<Seller> sellers = new List<Seller>();

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT SellerID, SellerName, SellerPass, FullName, SellerAge, 
                           SellerPhone, Email, Address, JoinDate, IsActive 
                    FROM tblSeller 
                    WHERE IsActive = 1 
                    ORDER BY FullName";

                    SqlCommand cmd = new SqlCommand(query, con);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            Seller seller = new Seller
                            {
                                SellerID = Convert.ToInt32(reader["SellerID"]),
                                SellerName = reader["SellerName"].ToString(),
                                SellerPass = reader["SellerPass"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                SellerAge = reader["SellerAge"] != DBNull.Value ?
                                           Convert.ToInt32(reader["SellerAge"]) : (int?)null,
                                SellerPhone = reader["SellerPhone"] != DBNull.Value ?
                                             reader["SellerPhone"].ToString() : string.Empty,
                                Email = reader["Email"] != DBNull.Value ?
                                       reader["Email"].ToString() : string.Empty,
                                Address = reader["Address"] != DBNull.Value ?
                                         reader["Address"].ToString() : string.Empty,
                                JoinDate = Convert.ToDateTime(reader["JoinDate"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                            sellers.Add(seller);
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب البائعين: {ex.Message}");
                    }
                }

                return sellers;
            }

            // الحصول على بائع بواسطة ID
            public Seller GetSellerById(int sellerId)
            {
                Seller seller = null;

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT SellerID, SellerName, SellerPass, FullName, SellerAge, 
                           SellerPhone, Email, Address, JoinDate, IsActive 
                    FROM tblSeller 
                    WHERE SellerID = @SellerID AND IsActive = 1";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SellerID", sellerId);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            seller = new Seller
                            {
                                SellerID = Convert.ToInt32(reader["SellerID"]),
                                SellerName = reader["SellerName"].ToString(),
                                SellerPass = reader["SellerPass"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                SellerAge = reader["SellerAge"] != DBNull.Value ?
                                           Convert.ToInt32(reader["SellerAge"]) : (int?)null,
                                SellerPhone = reader["SellerPhone"] != DBNull.Value ?
                                             reader["SellerPhone"].ToString() : string.Empty,
                                Email = reader["Email"] != DBNull.Value ?
                                       reader["Email"].ToString() : string.Empty,
                                Address = reader["Address"] != DBNull.Value ?
                                         reader["Address"].ToString() : string.Empty,
                                JoinDate = Convert.ToDateTime(reader["JoinDate"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب البائع: {ex.Message}");
                    }
                }

                return seller;
            }

            // الحصول على بائع بواسطة اسم المستخدم
            public Seller GetSellerByUsername(string sellerName)
            {
                Seller seller = null;

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT SellerID, SellerName, SellerPass, FullName, SellerAge, 
                           SellerPhone, Email, Address, JoinDate, IsActive 
                    FROM tblSeller 
                    WHERE SellerName = @SellerName AND IsActive = 1";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SellerName", sellerName);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            seller = new Seller
                            {
                                SellerID = Convert.ToInt32(reader["SellerID"]),
                                SellerName = reader["SellerName"].ToString(),
                                SellerPass = reader["SellerPass"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                SellerAge = reader["SellerAge"] != DBNull.Value ?
                                           Convert.ToInt32(reader["SellerAge"]) : (int?)null,
                                SellerPhone = reader["SellerPhone"] != DBNull.Value ?
                                             reader["SellerPhone"].ToString() : string.Empty,
                                Email = reader["Email"] != DBNull.Value ?
                                       reader["Email"].ToString() : string.Empty,
                                Address = reader["Address"] != DBNull.Value ?
                                         reader["Address"].ToString() : string.Empty,
                                JoinDate = Convert.ToDateTime(reader["JoinDate"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب البائع: {ex.Message}");
                    }
                }

                return seller;
            }

            // إضافة بائع جديد
            public int AddSeller(Seller seller)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    INSERT INTO tblSeller 
                    (SellerName, SellerPass, FullName, SellerAge, SellerPhone, Email, Address)
                    OUTPUT INSERTED.SellerID
                    VALUES (@SellerName, @SellerPass, @FullName, @SellerAge, @SellerPhone, @Email, @Address)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@SellerName", seller.SellerName);
                    cmd.Parameters.AddWithValue("@SellerPass", seller.SellerPass);
                    cmd.Parameters.AddWithValue("@FullName", seller.FullName);
                    cmd.Parameters.AddWithValue("@SellerAge",
                        seller.SellerAge.HasValue ? (object)seller.SellerAge.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@SellerPhone",
                        string.IsNullOrEmpty(seller.SellerPhone) ? (object)DBNull.Value : seller.SellerPhone);
                    cmd.Parameters.AddWithValue("@Email",
                        string.IsNullOrEmpty(seller.Email) ? (object)DBNull.Value : seller.Email);
                    cmd.Parameters.AddWithValue("@Address",
                        string.IsNullOrEmpty(seller.Address) ? (object)DBNull.Value : seller.Address);

                    try
                    {
                        con.Open();
                        int newSellerId = Convert.ToInt32(cmd.ExecuteScalar());
                        return newSellerId;
                    }
                    catch (SqlException sqlEx) when (sqlEx.Number == 2627) // تكرار مفتاح
                    {
                        throw new Exception($"اسم المستخدم '{seller.SellerName}' موجود مسبقاً.");
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في إضافة البائع: {ex.Message}");
                    }
                }
            }

            // تحديث بائع
            public bool UpdateSeller(Seller seller)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    UPDATE tblSeller 
                    SET SellerName = @SellerName, 
                        SellerPass = @SellerPass,
                        FullName = @FullName,
                        SellerAge = @SellerAge,
                        SellerPhone = @SellerPhone,
                        Email = @Email,
                        Address = @Address
                    WHERE SellerID = @SellerID AND IsActive = 1";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@SellerID", seller.SellerID);
                    cmd.Parameters.AddWithValue("@SellerName", seller.SellerName);
                    cmd.Parameters.AddWithValue("@SellerPass", seller.SellerPass);
                    cmd.Parameters.AddWithValue("@FullName", seller.FullName);
                    cmd.Parameters.AddWithValue("@SellerAge",
                        seller.SellerAge.HasValue ? (object)seller.SellerAge.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@SellerPhone",
                        string.IsNullOrEmpty(seller.SellerPhone) ? (object)DBNull.Value : seller.SellerPhone);
                    cmd.Parameters.AddWithValue("@Email",
                        string.IsNullOrEmpty(seller.Email) ? (object)DBNull.Value : seller.Email);
                    cmd.Parameters.AddWithValue("@Address",
                        string.IsNullOrEmpty(seller.Address) ? (object)DBNull.Value : seller.Address);

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (SqlException sqlEx) when (sqlEx.Number == 2627) // تكرار مفتاح
                    {
                        throw new Exception($"اسم المستخدم '{seller.SellerName}' موجود مسبقاً.");
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في تحديث البائع: {ex.Message}");
                    }
                }
            }

            // حذف بائع (Soft Delete - تغيير حالة النشاط)
            public bool DeleteSeller(int sellerId)
            {
                // التحقق أولاً إذا كان البائع له مبيعات
                if (IsSellerHasSales(sellerId))
                {
                    throw new Exception("لا يمكن حذف البائع لأنه لديه مبيعات مسجلة.");
                }

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    UPDATE tblSeller 
                    SET IsActive = 0 
                    WHERE SellerID = @SellerID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SellerID", sellerId);

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في حذف البائع: {ex.Message}");
                    }
                }
            }

            // التحقق مما إذا كان البائع له مبيعات
            public bool IsSellerHasSales(int sellerId)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = "SELECT COUNT(*) FROM tblBill WHERE SellerID = @SellerID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SellerID", sellerId);

                    try
                    {
                        con.Open();
                        int salesCount = Convert.ToInt32(cmd.ExecuteScalar());
                        return salesCount > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في التحقق من مبيعات البائع: {ex.Message}");
                    }
                }
            }

            // التحقق من وجود اسم المستخدم
            public bool IsSellerNameExists(string sellerName, int excludeSellerId = 0)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT COUNT(*) 
                    FROM tblSeller 
                    WHERE SellerName = @SellerName 
                    AND IsActive = 1 
                    AND SellerID != @ExcludeSellerId";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SellerName", sellerName);
                    cmd.Parameters.AddWithValue("@ExcludeSellerId", excludeSellerId);

                    try
                    {
                        con.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في التحقق من اسم البائع: {ex.Message}");
                    }
                }
            }

            // الحصول على عدد البائعين
            public int GetSellersCount()
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = "SELECT COUNT(*) FROM tblSeller WHERE IsActive = 1";
                    SqlCommand cmd = new SqlCommand(query, con);

                    try
                    {
                        con.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في حساب عدد البائعين: {ex.Message}");
                    }
                }
            }

            // البحث عن البائعين
            public List<Seller> SearchSellers(string searchText)
            {
                List<Seller> sellers = new List<Seller>();

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT SellerID, SellerName, SellerPass, FullName, SellerAge, 
                           SellerPhone, Email, Address, JoinDate, IsActive 
                    FROM tblSeller 
                    WHERE IsActive = 1 
                    AND (SellerName LIKE @SearchText 
                         OR FullName LIKE @SearchText 
                         OR Email LIKE @SearchText 
                         OR SellerPhone LIKE @SearchText)
                    ORDER BY FullName";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SearchText", $"%{searchText}%");

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            Seller seller = new Seller
                            {
                                SellerID = Convert.ToInt32(reader["SellerID"]),
                                SellerName = reader["SellerName"].ToString(),
                                SellerPass = reader["SellerPass"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                SellerAge = reader["SellerAge"] != DBNull.Value ?
                                           Convert.ToInt32(reader["SellerAge"]) : (int?)null,
                                SellerPhone = reader["SellerPhone"] != DBNull.Value ?
                                             reader["SellerPhone"].ToString() : string.Empty,
                                Email = reader["Email"] != DBNull.Value ?
                                       reader["Email"].ToString() : string.Empty,
                                Address = reader["Address"] != DBNull.Value ?
                                         reader["Address"].ToString() : string.Empty,
                                JoinDate = Convert.ToDateTime(reader["JoinDate"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                            sellers.Add(seller);
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في البحث عن البائعين: {ex.Message}");
                    }
                }

                return sellers;
            }

            // تغيير كلمة مرور البائع
            public bool ChangePassword(int sellerId, string newPassword)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = "UPDATE tblSeller SET SellerPass = @NewPassword WHERE SellerID = @SellerID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SellerID", sellerId);
                    cmd.Parameters.AddWithValue("@NewPassword", newPassword);

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في تغيير كلمة المرور: {ex.Message}");
                    }
                }
            }
        }
    }
