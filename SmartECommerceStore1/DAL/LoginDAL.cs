using System;
using Microsoft.Data.SqlClient;
using SmartECommerceStore1.Data;
using SmartECommerceStore1.Model;

namespace SmartECommerceStore1.DAL
{
    public class LoginDAL
    {
        private readonly DatabaseContext _dbContext;

        public LoginDAL()
        {
            _dbContext = new DatabaseContext();
        }



        // التحقق من تسجيل دخول المسؤول
        public Admin ValidateAdmin(string adminID, string password)
        {
            Admin admin = null;

            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = @"
                    SELECT AdminID, Password, FullName, Email, Phone, CreatedDate, LastLoginDate, IsActive 
                    FROM tblAdmin 
                    WHERE AdminID = @AdminID AND Password = @Password AND IsActive = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@AdminID", adminID);
                cmd.Parameters.AddWithValue("@Password", password);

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

                        // تحديث آخر تاريخ دخول
                        UpdateLastLoginDate(adminID);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception($"خطأ في التحقق من المسؤول: {ex.Message}");
                }
            }

            return admin;
        }

        // التحقق من تسجيل دخول البائع
        public Seller ValidateSeller(string sellerName, string password)
        {
            Seller seller = null;

            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = @"
                    SELECT SellerID, SellerName, SellerPass, FullName, SellerAge, SellerPhone, 
                           Email, Address, JoinDate, IsActive 
                    FROM tblSeller 
                    WHERE SellerName = @SellerName AND SellerPass = @SellerPass AND IsActive = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SellerName", sellerName);
                cmd.Parameters.AddWithValue("@SellerPass", password);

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
                    throw new Exception($"خطأ في التحقق من البائع: {ex.Message}");
                }
            }

            return seller;
        }

        // تحديث آخر تاريخ دخول للمسؤول
        private void UpdateLastLoginDate(string adminID)
        {
            using (SqlConnection con = _dbContext.GetConnection())
            {
                string query = "UPDATE tblAdmin SET LastLoginDate = GETDATE() WHERE AdminID = @AdminID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@AdminID", adminID);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // لا نرمي استثناء هنا لأنها عملية ثانوية
                    Console.WriteLine($"خطأ في تحديث آخر تاريخ دخول: {ex.Message}");
                }
            }
        }

        // طريقة موحدة للتحقق من أي مستخدم
        public UserSession ValidateUser(string username, string password, string userType)
        {
            UserSession userSession = null;

            if (userType == "Admin")
            {
                var admin = ValidateAdmin(username, password);
                if (admin != null)
                {
                    userSession = new UserSession
                    {
                        UserName = admin.AdminID,
                        FullName = admin.FullName,
                        UserType = "Admin"
                    };
                }
            }
            else if (userType == "Seller")
            {
                var seller = ValidateSeller(username, password);
                if (seller != null)
                {
                    userSession = new UserSession
                    {
                        UserName = seller.SellerName,
                        FullName = seller.FullName,
                        UserType = "Seller",
                        SellerID = seller.SellerID
                    };
                }
            }

            return userSession;
        }
    }
}