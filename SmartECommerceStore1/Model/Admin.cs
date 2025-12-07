using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartECommerceStore1.Model
{
    
        public class Admin
        {
            public string AdminID { get; set; }        // معرف المسؤول (يستخدم كاسم مستخدم)
            public string Password { get; set; }       // كلمة المرور
            public string FullName { get; set; }       // الاسم الكامل
            public string Email { get; set; }          // البريد الإلكتروني
            public string Phone { get; set; }          // رقم الهاتف
            public DateTime CreatedDate { get; set; }  // تاريخ الإنشاء
            public DateTime? LastLoginDate { get; set; } // آخر تاريخ دخول (قابل للقبول كقيمة فارغة)
            public bool IsActive { get; set; }         // حالة النشاط

            // خاصية للتحقق من صحة البيانات
            public bool IsValid()
            {
                return !string.IsNullOrWhiteSpace(AdminID) &&
                       !string.IsNullOrWhiteSpace(Password) &&
                       !string.IsNullOrWhiteSpace(FullName);
            }
        }
    
}
