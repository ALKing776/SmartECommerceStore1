using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartECommerceStore1.Model
{
    public class Seller
    {
        public int SellerID { get; set; }          // رقم البائع (تلقائي)
        public string SellerName { get; set; }     // اسم المستخدم للدخول
        public string SellerPass { get; set; }     // كلمة المرور
        public string FullName { get; set; }       // الاسم الكامل
        public int? SellerAge { get; set; }        // العمر (قابل للقبول كقيمة فارغة)
        public string SellerPhone { get; set; }    // رقم الهاتف
        public string Email { get; set; }          // البريد الإلكتروني
        public string Address { get; set; }        // العنوان
        public DateTime JoinDate { get; set; }     // تاريخ الانضمام
        public bool IsActive { get; set; }         // حالة النشاط

        // خاصية للعرض
        public string DisplayName => $"{FullName} ({SellerName})";

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(SellerName) &&
                   !string.IsNullOrWhiteSpace(SellerPass) &&
                   !string.IsNullOrWhiteSpace(FullName);
        }
    }
}

