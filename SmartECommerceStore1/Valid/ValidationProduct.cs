using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SmartECommerceStore1.Valid
{
    public class ValidationProduct
    {
           

            // التحقق من اسم المنتج
            public static bool IsValidProductName(string productName)
            {
                if (string.IsNullOrWhiteSpace(productName))
                    return false;

                // يجب أن يكون طول الاسم بين 2 و 200 حرف
                if (productName.Length < 2 || productName.Length > 200)
                    return false;

                // السماح بالحروف العربية والإنجليزية والأرقام والمسافات وبعض الرموز
                return Regex.IsMatch(productName, @"^[\p{L}\p{M}\p{N}\s\-_,.()&]+$");
            }

            public static string GetProductNameErrorMessage()
            {
                return "اسم المنتج غير صحيح. يجب أن:\n" +
                       "• لا يقل عن حرفين ولا يزيد عن 200 حرف\n" +
                       "• يحتوي على أحرف عربية/إنجليزية وأرقام ومسافات فقط\n" +
                       "• المسموح: (- , . _ () &)";
            }

            // التحقق من السعر
            public static bool IsValidPrice(decimal price)
            {
                return price > 0 && price <= 1000000; // بين 0 و مليون
            }

            public static string GetPriceErrorMessage()
            {
                return "السعر غير صحيح. يجب أن:\n" +
                       "• يكون أكبر من صفر\n" +
                       "• لا يتجاوز 1,000,000\n" +
                       "• أمثلة: 100.50, 25.00";
            }

            // التحقق من الكمية
            public static bool IsValidQuantity(int quantity)
            {
                return quantity >= 0 && quantity <= 100000; // بين 0 و 100,000
            }

            public static string GetQuantityErrorMessage()
            {
                return "الكمية غير صحيحة. يجب أن:\n" +
                       "• تكون أكبر من أو تساوي صفر\n" +
                       "• لا تتجاوز 100,000\n" +
                       "• أمثلة: 50, 100, 0";
            }

            // التحقق من الباركود
            public static bool IsValidBarcode(string barcode)
            {
                if (string.IsNullOrWhiteSpace(barcode))
                    return true; // اختياري

                // EAN-13: 13 رقم
                if (barcode.Length == 13 && Regex.IsMatch(barcode, @"^\d{13}$"))
                    return true;

                // UPC-A: 12 رقم
                if (barcode.Length == 12 && Regex.IsMatch(barcode, @"^\d{12}$"))
                    return true;

                // EAN-8: 8 أرقام
                if (barcode.Length == 8 && Regex.IsMatch(barcode, @"^\d{8}$"))
                    return true;

                // يمكن إضافة المزيد من التنسيقات
                return false;
            }

            public static string GetBarcodeErrorMessage()
            {
                return "باركود غير صحيح. يجب أن يكون:\n" +
                       "• EAN-13: 13 رقم (مثال: 1234567890123)\n" +
                       "• UPC-A: 12 رقم (مثال: 123456789012)\n" +
                       "• EAN-8: 8 أرقام (مثال: 12345678)\n" +
                       "• أو اتركه فارغاً";
            }

            // التحقق من الوصف
            public static bool IsValidDescription(string description)
            {
                if (string.IsNullOrWhiteSpace(description))
                    return true; // اختياري

                return description.Length <= 500; // لا يزيد عن 500 حرف
            }

            public static string GetDescriptionErrorMessage()
            {
                return "الوصف طويل جداً. الحد الأقصى 500 حرف.";
            }

            // توليد باركود تلقائي
            public static string GenerateBarcode()
            {
                Random random = new Random();

                // توليد EAN-13 (13 رقم)
                // أول 3 أرقام: رمز البلد (مثلاً 628 للسعودية)
                // ثم 9 أرقام عشوائية
                // ثم رقم تحقق

                string countryCode = "628"; // السعودية
                string companyCode = random.Next(10000, 99999).ToString("D5");
                string productCode = random.Next(1000, 9999).ToString("D4");

                string barcode12 = countryCode + companyCode + productCode;

                // حساب رقم التحقق (Check Digit)
                int sum = 0;
                for (int i = 0; i < 12; i++)
                {
                    int digit = int.Parse(barcode12[i].ToString());
                    sum += (i % 2 == 0) ? digit : digit * 3;
                }

                int checkDigit = (10 - (sum % 10)) % 10;

                return barcode12 + checkDigit;
            }

    }    
}  // }
