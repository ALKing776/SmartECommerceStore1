using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SmartECommerceStore1.Valid
{
    public class ValidationSelling
    {

        // التحقق من اسم العميل
        public static bool IsValidCustomerName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return true; // اختياري

            // يجب أن يكون طول الاسم بين 2 و 100 حرف
            if (name.Length < 2 || name.Length > 100)
                return false;

            // السماح بالحروف العربية والإنجليزية والمسافات
            return Regex.IsMatch(name, @"^[\p{L}\p{M}\s.'-]+$");
        }

        public static string GetCustomerNameErrorMessage()
        {
            return "اسم العميل غير صحيح. يجب أن:\n" +
                   "• لا يقل عن حرفين ولا يزيد عن 100 حرف\n" +
                   "• يحتوي على أحرف عربية/إنجليزية ومسافات فقط";
        }

        // التحقق من خصم الفاتورة
        public static bool IsValidDiscount(decimal discount, decimal totalAmount)
        {
            return discount >= 0 && discount <= totalAmount;
        }

        public static string GetDiscountErrorMessage(decimal totalAmount)
        {
            return $"الخصم غير صحيح. يجب أن:\n" +
                   $"• يكون أكبر من أو يساوي صفر\n" +
                   $"• لا يتجاوز المبلغ الإجمالي ({totalAmount:C})";
        }

        // التحقق من الكمية في الفاتورة
        public static bool IsValidSaleQuantity(int quantity)
        {
            return quantity > 0 && quantity <= 1000;
        }

        public static string GetSaleQuantityErrorMessage()
        {
            return "الكمية غير صحيحة. يجب أن:\n" +
                   "• تكون أكبر من صفر\n" +
                   "• لا تتجاوز 1,000\n" +
                   "• أمثلة: 1, 5, 10";
        }

        // التحقق من طريقة الدفع
        public static bool IsValidPaymentMethod(string method)
        {
            if (string.IsNullOrWhiteSpace(method))
                return true; // ستستخدم القيمة الافتراضية

            string[] validMethods = { "Cash", "Credit Card", "Debit Card", "Bank Transfer", "Check" };
            return validMethods.Contains(method, StringComparer.OrdinalIgnoreCase);
        }

        public static string GetPaymentMethodErrorMessage()
        {
            return "طريقة الدفع غير صحيحة. المسموح:\n" +
                   "• Cash, Credit Card, Debit Card, Bank Transfer, Check";
        }

        // التحقق من رقم فاتورة
        public static bool IsValidBillNumber(string billNumber)
        {
            if (string.IsNullOrWhiteSpace(billNumber))
                return false;

            // تنسيق: INV-YYYYMMDD-XXXX
            return Regex.IsMatch(billNumber, @"^INV-\d{8}-\d{4}$");
        }
    }
}
