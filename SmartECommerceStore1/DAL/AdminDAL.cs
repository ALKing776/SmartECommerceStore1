using SmartECommerceStore1.Data;
using SmartECommerceStore1.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace SmartECommerceStore1.DAL
{
    public class AdminDAL
    {
        
            private readonly DatabaseContext _dbContext;

            public AdminDAL()
            {
                _dbContext = new DatabaseContext();
            }

            // الحصول على جميع المسؤولين النشطين
            public List<Admin> GetAllAdmins()
            {
                List<Admin> admins = new List<Admin>();

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT AdminID, Password, FullName, Email, Phone, 
                           CreatedDate, LastLoginDate, IsActive 
                    FROM tblAdmin 
                    WHERE IsActive = 1 
                    ORDER BY CreatedDate DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            Admin admin = new Admin
                            {
                                AdminID = reader["AdminID"].ToString(),
                                Password = reader["Password"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"] != DBNull.Value ?
                                       reader["Email"].ToString() : string.Empty,
                                Phone = reader["Phone"] != DBNull.Value ?
                                       reader["Phone"].ToString() : string.Empty,
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                                LastLoginDate = reader["LastLoginDate"] != DBNull.Value ?
                                               Convert.ToDateTime(reader["LastLoginDate"]) : (DateTime?)null,
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                            admins.Add(admin);
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب المسؤولين: {ex.Message}");
                    }
                }

                return admins;
            }

            // الحصول على مسؤول بواسطة ID
            public Admin GetAdminById(string adminId)
            {
                Admin admin = null;

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT AdminID, Password, FullName, Email, Phone, 
                           CreatedDate, LastLoginDate, IsActive 
                    FROM tblAdmin 
                    WHERE AdminID = @AdminID AND IsActive = 1";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@AdminID", adminId);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            admin = new Admin
                            {
                                AdminID = reader["AdminID"].ToString(),
                                Password = reader["Password"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"] != DBNull.Value ?
                                       reader["Email"].ToString() : string.Empty,
                                Phone = reader["Phone"] != DBNull.Value ?
                                       reader["Phone"].ToString() : string.Empty,
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                                LastLoginDate = reader["LastLoginDate"] != DBNull.Value ?
                                               Convert.ToDateTime(reader["LastLoginDate"]) : (DateTime?)null,
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب المسؤول: {ex.Message}");
                    }
                }

                return admin;
            }

            // إضافة مسؤول جديد
            public bool AddAdmin(Admin admin)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    INSERT INTO tblAdmin 
                    (AdminID, Password, FullName, Email, Phone)
                    VALUES (@AdminID, @Password, @FullName, @Email, @Phone)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@AdminID", admin.AdminID);
                    cmd.Parameters.AddWithValue("@Password", admin.Password);
                    cmd.Parameters.AddWithValue("@FullName", admin.FullName);
                    cmd.Parameters.AddWithValue("@Email",
                        string.IsNullOrEmpty(admin.Email) ? (object)DBNull.Value : admin.Email);
                    cmd.Parameters.AddWithValue("@Phone",
                        string.IsNullOrEmpty(admin.Phone) ? (object)DBNull.Value : admin.Phone);

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (SqlException sqlEx) when (sqlEx.Number == 2627) // تكرار مفتاح
                    {
                        throw new Exception($"اسم المستخدم '{admin.AdminID}' موجود مسبقاً.");
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في إضافة المسؤول: {ex.Message}");
                    }
                }
            }

            // تحديث مسؤول
            public bool UpdateAdmin(Admin admin)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    UPDATE tblAdmin 
                    SET Password = @Password,
                        FullName = @FullName,
                        Email = @Email,
                        Phone = @Phone
                    WHERE AdminID = @AdminID AND IsActive = 1";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@AdminID", admin.AdminID);
                    cmd.Parameters.AddWithValue("@Password", admin.Password);
                    cmd.Parameters.AddWithValue("@FullName", admin.FullName);
                    cmd.Parameters.AddWithValue("@Email",
                        string.IsNullOrEmpty(admin.Email) ? (object)DBNull.Value : admin.Email);
                    cmd.Parameters.AddWithValue("@Phone",
                        string.IsNullOrEmpty(admin.Phone) ? (object)DBNull.Value : admin.Phone);

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في تحديث المسؤول: {ex.Message}");
                    }
                }
            }

            // حذف مسؤول (Soft Delete)
            public bool DeleteAdmin(string adminId)
            {
                // التحقق مما إذا كان هذا هو المسؤول الأخير
                if (IsLastAdmin(adminId))
                {
                    throw new Exception("لا يمكن حذف آخر مسؤول نشط في النظام.");
                }

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    UPDATE tblAdmin 
                    SET IsActive = 0 
                    WHERE AdminID = @AdminID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@AdminID", adminId);

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في حذف المسؤول: {ex.Message}");
                    }
                }
            }

            // التحقق مما إذا كان هذا هو المسؤول الأخير
            public bool IsLastAdmin(string excludeAdminId)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT COUNT(*) 
                    FROM tblAdmin 
                    WHERE IsActive = 1 
                    AND AdminID != @ExcludeAdminID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ExcludeAdminID", excludeAdminId);

                    try
                    {
                        con.Open();
                        int adminCount = Convert.ToInt32(cmd.ExecuteScalar());
                        return adminCount == 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في التحقق من عدد المسؤولين: {ex.Message}");
                    }
                }
            }

            // التحقق من وجود اسم المستخدم
            public bool IsAdminIdExists(string adminId)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = "SELECT COUNT(*) FROM tblAdmin WHERE AdminID = @AdminID AND IsActive = 1";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@AdminID", adminId);

                    try
                    {
                        con.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في التحقق من اسم المسؤول: {ex.Message}");
                    }
                }
            }

            // تغيير كلمة مرور المسؤول
            public bool ChangePassword(string adminId, string newPassword)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = "UPDATE tblAdmin SET Password = @NewPassword WHERE AdminID = @AdminID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@AdminID", adminId);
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

            // الحصول على عدد المسؤولين
            public int GetAdminsCount()
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = "SELECT COUNT(*) FROM tblAdmin WHERE IsActive = 1";
                    SqlCommand cmd = new SqlCommand(query, con);

                    try
                    {
                        con.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في حساب عدد المسؤولين: {ex.Message}");
                    }
                }
            }

            // تحديث آخر تاريخ دخول
            public bool UpdateLastLogin(string adminId)
            {
                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = "UPDATE tblAdmin SET LastLoginDate = GETDATE() WHERE AdminID = @AdminID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@AdminID", adminId);

                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في تحديث آخر تاريخ دخول: {ex.Message}");
                    }
                }
            }
        }
    }