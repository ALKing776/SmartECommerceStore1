using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartECommerceStore1.Model
{
    public class Product
    {
     
            public int ProdID { get; set; }
            public string ProdName { get; set; } = string.Empty; // قيمة افتراضية
            public int ProdCatID { get; set; }
            public string CategoryName { get; set; } = "غير محدد"; // قيمة افتراضية
            public decimal ProdPrice { get; set; }
            public int ProdQty { get; set; }
            public string Description { get; set; } = string.Empty; // قيمة افتراضية
            public string Barcode { get; set; } = string.Empty; // قيمة افتراضية
            public DateTime CreatedDate { get; set; }
            public string CreatedBy { get; set; } = "System"; // قيمة افتراضية
            public bool IsActive { get; set; } = true;

            // خاصية محسوبة
            public decimal TotalValue => ProdPrice * ProdQty;

            public bool IsValid()
            {
                return !string.IsNullOrWhiteSpace(ProdName) &&
                       ProdCatID > 0 &&
                       ProdPrice >= 0 &&
                       ProdQty >= 0;
            }
        }
 }
