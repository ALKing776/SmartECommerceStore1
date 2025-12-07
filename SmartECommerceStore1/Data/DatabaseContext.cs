using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using Microsoft.Data.SqlClient;


namespace SmartECommerceStore1.Data
{
    public class DatabaseContext
    {
        private readonly string _connectionString;

        public DatabaseContext()
        {
            // اتصال بقاعدة البيانات ECommerceDB1 التي أنشأتها
            _connectionString = @"Server=.\SQLEXPRESS;Database=ECommerce_DB;Integrated Security=true;TrustServerCertificate=True;";

        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // يمكنك تسجيل الخطأ للتصحيح
                Console.WriteLine($"خطأ في الاتصال: {ex.Message}");
                return false;
            }
        }

        // طريقة إضافية لاختبار الاتصال مع رسالة مفصلة
        public string TestConnectionWithMessage()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return "✅ الاتصال بقاعدة البيانات ناجح!";
                }
            }
            catch (SqlException sqlEx)
            {
                return $"❌ خطأ في SQL: {sqlEx.Message}";
            }
            catch (Exception ex)
            {
                return $"❌ خطأ عام: {ex.Message}";
            }
        }
    }
}
