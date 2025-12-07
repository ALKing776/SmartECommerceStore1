using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartECommerceStore1.Model
{
    public class BillDetail
    {
        public int BillDetailID { get; set; }      // رقم التفصيل
        public string Bill_ID { get; set; }        // رقم الفاتورة
        public int ProdID { get; set; }            // رقم المنتج
        public string ProductName { get; set; }    // اسم المنتج (للعرض)
        public int Quantity { get; set; }          // الكمية
        public decimal UnitPrice { get; set; }     // سعر الوحدة
        public decimal TotalPrice { get; set; }    // الإجمالي
        public decimal Discount { get; set; }      // الخصم على هذا المنتج

        // خاصية محسوبة
        public decimal LineTotal => (UnitPrice * Quantity) - Discount;

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Bill_ID) &&
                   ProdID > 0 &&
                   Quantity > 0 &&
                   UnitPrice >= 0;
        }
    }
}
