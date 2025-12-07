using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SmartECommerceStore1.DAL
{
    public class ValidationHelper
    {
            // التحقق من رقم الهاتف السعودي
            public static bool IsValidSaudiPhoneNumber(string phoneNumber)
            {
                if (string.IsNullOrWhiteSpace(phoneNumber))
                    return false;

                // إزالة المسافات والرموز
                phoneNumber = phoneNumber.Trim().Replace(" ", "").Replace("-", "").Replace("+", "");

                // يجب أن يكون طول الرقم 9 أرقام (بدون 966 أو 05)
                if (phoneNumber.Length != 9)
                    return false;

                // يجب أن يبدأ بـ 71 أو 77 أو 73 
                string[] validPrefixes = { "71", "77", "73", "78" };

                // أخذ أول رقمين من الرقم
                if (phoneNumber.Length >= 2)
                {
                    string prefix = phoneNumber.Substring(0, 2);
                    foreach (string validPrefix in validPrefixes)
                    {
                        if (prefix == validPrefix)
                        {
                            // التحقق من أن باقي الرقم أرقام فقط
                            return Regex.IsMatch(phoneNumber, @"^\d{9}$");
                        }
                    }
                }

                return false;
            }

            // التحقق من صحة البريد الإلكتروني
            public static bool IsValidEmail(string email)
            {
                if (string.IsNullOrWhiteSpace(email))
                    return true; // السماح بأن يكون فارغاً (اختياري)

                // تحقق من صيغة البريد الإلكتروني العامة
                string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

                if (!Regex.IsMatch(email, emailPattern))
                    return false;

                // تحقق أن الحروف إنجليزية فقط
                if (!Regex.IsMatch(email, @"^[a-zA-Z0-9@._-]+$"))
                    return false;

                // تحقق من نطاق معين (اختياري)
                if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) &&
                    !email.EndsWith("@yahoo.com", StringComparison.OrdinalIgnoreCase) &&
                    !email.EndsWith("@hotmail.com", StringComparison.OrdinalIgnoreCase) &&
                    !email.EndsWith("@outlook.com", StringComparison.OrdinalIgnoreCase))
                {
                    // يمكنك إضافة المزيد من النطاقات المسموحة
                    return false;
                }

                return true;
            }

            // التحقق من قوة كلمة المرور
            public static bool IsStrongPassword(string password)
            {
                if (string.IsNullOrWhiteSpace(password))
                    return false;

                // يجب أن لا تقل عن 8 أحرف
                if (password.Length < 8)
                    return false;

                // يجب أن تحتوي على حرف كبير واحد على الأقل
                if (!Regex.IsMatch(password, "[A-Z]"))
                    return false;

                // يجب أن تحتوي على حرف صغير واحد على الأقل
                if (!Regex.IsMatch(password, "[a-z]"))
                    return false;

                // يجب أن تحتوي على رقم واحد على الأقل
                if (!Regex.IsMatch(password, "[0-9]"))
                    return false;

                // يجب أن تحتوي على حرف خاص واحد على الأقل
                if (!Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>]"))
                    return false;

            // يجب أن تكون الحروف إنجليزية فقط
            if (!Regex.IsMatch(password, @"^[a-zA-Z0-9!@#$%^&*(),.?\"":{ }|<>]+$"))
                return false;
        

                return true;
            }

            // الحصول على رسالة خطأ للهاتف
            public static string GetPhoneErrorMessage()
            {
                return "رقم الهاتف غير صحيح. يجب أن:\n" +
                       "• يتكون من 9 أرقام\n" +
                       "• يبدأ بـ: 71, 77, 73, 70, 76, 78, 79, 50-59\n" +
                       "• أمثلة: 771234567, 501234567";
            }

            // الحصول على رسالة خطأ للبريد الإلكتروني
            public static string GetEmailErrorMessage()
            {
                return "البريد الإلكتروني غير صحيح. يجب أن:\n" +
                       "• يحتوي على @ ونقطة\n" +
                       "• الحروف إنجليزية فقط\n" +
                       "• ينتهي بـ: @gmail.com, @yahoo.com, @hotmail.com, @outlook.com\n" +
                       "• أمثلة: user@gmail.com, name@yahoo.com";
            }

            // الحصول على رسالة خطأ لكلمة المرور
            public static string GetPasswordErrorMessage()
            {
                return "كلمة المرور ضعيفة. يجب أن:\n" +
                       "• لا تقل عن 8 أحرف\n" +
                       "• تحتوي على حرف كبير (A-Z)\n" +
                       "• تحتوي على حرف صغير (a-z)\n" +
                       "• تحتوي على رقم (0-9)\n" +
                       "• تحتوي على حرف خاص (!@#$%^&*)\n" +
                       "• الحروف إنجليزية فقط\n" +
                       "• أمثلة: Password123!, Secure@2024";
            }

            // التحقق من أن العمر بين 18 و 70
            public static bool IsValidAge(int? age)
            {
                if (!age.HasValue)
                    return true; // السماح بأن يكون فارغاً

                return age >= 18 && age <= 70;
            }

            public static string GetAgeErrorMessage()
            {
                return "العمر غير صحيح. يجب أن يكون بين 18 و 70 سنة.";
            }

            // التحقق من أن الاسم يحتوي على أحرف فقط
            public static bool IsValidName(string name)
            {
                if (string.IsNullOrWhiteSpace(name))
                    return false;

                // السماح بالحروف العربية والإنجليزية والمسافات
                return Regex.IsMatch(name, @"^[\p{L}\p{M}\s.'-]+$");
            }

            public static string GetNameErrorMessage()
            {
                return "الاسم يجب أن يحتوي على أحرف فقط (عربية أو إنجليزية)";
            }








        // التحقق من اسم مستخدم المسؤول
        public static bool IsValidAdminUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            // يجب أن يكون طول الاسم بين 3 و 50 حرف
            if (username.Length < 3 || username.Length > 50)
                return false;

            // السماح بالحروف الإنجليزية والأرقام والنقطة والشرطة السفلية فقط
            return Regex.IsMatch(username, @"^[a-zA-Z0-9._]+$");
        }

        public static string GetAdminUsernameErrorMessage()
        {
            return "اسم المستخدم غير صحيح. يجب أن:\n" +
                   "• لا يقل عن 3 أحرف ولا يزيد عن 50 حرف\n" +
                   "• يحتوي على حروف إنجليزية وأرقام فقط\n" +
                   "• المسموح: ( . _ )\n" +
                   "• أمثلة: admin, user123, admin.user";
        }

        // التحقق من اسم المسؤول الكامل
        public static bool IsValidAdminFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return false;

            // يجب أن يكون طول الاسم بين 2 و 100 حرف
            if (fullName.Length < 2 || fullName.Length > 100)
                return false;

            // السماح بالحروف العربية والإنجليزية والمسافات
            return Regex.IsMatch(fullName, @"^[\p{L}\p{M}\s.'-]+$");
        }

        public static string GetAdminFullNameErrorMessage()
        {
            return "الاسم الكامل غير صحيح. يجب أن:\n" +
                   "• لا يقل عن حرفين ولا يزيد عن 100 حرف\n" +
                   "• يحتوي على أحرف عربية/إنجليزية ومسافات فقط\n" +
                   "• المسموح: ( ' - . )";
        }

        // التحقق من صلاحية الاسم للمسؤول (أكثر صرامة)
        public static bool IsValidAdminName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            // يجب أن يبدأ بحرف
            if (!char.IsLetter(name[0]))
                return false;

            // يجب أن ينتهي بحرف أو رقم
            if (!char.IsLetterOrDigit(name[name.Length - 1]))
                return false;

            return true;
        }

        // التحقق من صلاحية الاسم للعرض
        public static string FormatAdminName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return name;

            // جعل أول حرف كبير والباقي صغير
            return char.ToUpper(name[0]) + name.Substring(1).ToLower();
        }

    }


}
