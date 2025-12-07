using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartECommerceStore1.Model
{
    public class UserSession
    {
        public string UserName { get; set; }       // اسم المستخدم (AdminID أو SellerName)
        public string FullName { get; set; }       // الاسم الكامل
        public string UserType { get; set; }       // نوع المستخدم (Admin أو Seller)
        public int? SellerID { get; set; }         // رقم البائع (إذا كان بائعاً)

        // خاصية للتحقق مما إذا كان المستخدم مسؤولاً
        public bool IsAdmin => UserType == "Admin";

        // خاصية للتحقق مما إذا كان المستخدم بائعاً
        public bool IsSeller => UserType == "Seller";

        public static UserSession CurrentUser { get; set; }

        // طريقة لتسجيل الخروج
        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
