using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartECommerceStore1.Model
{

    public class Category
    {
        public int CatID { get; set; }             // رقم القسم
        public string CategoryName { get; set; }   // اسم القسم
        public string CategoryDesc { get; set; }   // وصف القسم
        public DateTime CreatedDate { get; set; }  // تاريخ الإنشاء
        public string CreatedBy { get; set; }      // منشئ القسم
        public bool IsActive { get; set; }         // حالة النشاط

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(CategoryName);
        }
    }
}
