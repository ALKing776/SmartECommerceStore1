using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartECommerceStore1.Model
{
    public class Bill
    {
        public string Bill_ID { get; set; }        // رقم الفاتورة
        public int SellerID { get; set; }          // رقم البائع
        public string SellerName { get; set; }     // اسم البائع (للعرض)
        public DateTime SellDate { get; set; }     // تاريخ البيع
        public string CustomerName { get; set; }   // اسم العميل
        public string CustomerPhone { get; set; }  // هاتف العميل
        public decimal TotalAmount { get; set; }   // الإجمالي قبل الخصم
        public decimal Discount { get; set; }      // قيمة الخصم
        public decimal NetAmount { get; set; }     // الصافي بعد الخصم
        public string PaymentMethod { get; set; }  // طريقة الدفع
        public string PaymentStatus { get; set; }  // حالة الدفع
        public string Notes { get; set; }          // ملاحظات

        // قائمة تفاصيل الفاتورة
        public List<BillDetail> BillDetails { get; set; } = new List<BillDetail>();

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Bill_ID) &&
                   SellerID > 0 &&
                   NetAmount >= 0;
        }
    }
}
