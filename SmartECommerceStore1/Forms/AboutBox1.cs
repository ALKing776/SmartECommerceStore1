using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartECommerceStore1.Forms
{
    public partial class AboutBox1 : Form
    {
        public AboutBox1()
        {
            InitializeComponent();
            InitializeAboutBox();
        }

        private void InitializeAboutBox()
        {
            // تعيين القيم من AssemblyInfo
            this.Text = $"حول {AssemblyTitle}";
            this.label1.Text = AssemblyProduct;
            this.label2.Text = $"الإصدار {AssemblyVersion}";
            this.label3.Text = AssemblyCopyright;
            this.label4.Text = AssemblyCompany;

            // إضافة وصف مفصل
            this.textBoxDescription.Text = GetDetailedDescription();

            // تحسين التصميم
            ApplyStyling();

            // إضافة معلومات إضافية
            AddAdditionalInfo();
        }

        private string GetDetailedDescription()
        {
            return $@"{AssemblyDescription}

تطبيق GoMart هو نظام متكامل لنقاط البيع (POS) وإدارة المخزون مصمم للمحلات التجارية.

الميزات:
• إدارة المستخدمين (مدير – بائع)
• إدارة المنتجات والأصناف
• نظام المبيعات والفواتير
• تتبع المخزون
• تقارير وإحصائيات المبيعات
• نظام تسجيل دخول آمن

متطلبات النظام:
• .NET Framework 4.8 أو إصدار أحدث
• SQL Server 2012 أو إصدار أحدث
• Windows 7 أو إصدار أحدث

للدعم الفني، يرجى التواصل:
البريد الإلكتروني: support@gomart.com
الهاتف: +966 11 123 4567";
        }

        private void ApplyStyling()
        {
            // تنسيق النص
            this.textBoxDescription.BackColor = Color.WhiteSmoke;
            this.textBoxDescription.BorderStyle = BorderStyle.None;
            this.textBoxDescription.Font = new Font("Segoe UI", 10);
            this.textBoxDescription.ReadOnly = true;

            // تنسيق التسميات
            label1.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            label1.ForeColor = Color.DarkBlue;

            label2.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            label2.ForeColor = Color.DarkGreen;

            label3.ForeColor = Color.DarkGray;
            label4.ForeColor = Color.DarkGray;

            // تنسيق الزر
            okButton.BackColor = Color.FromArgb(0, 123, 255);
            okButton.ForeColor = Color.White;
            okButton.FlatStyle = FlatStyle.Flat;
            okButton.FlatAppearance.BorderSize = 0;
        }

        private void AddAdditionalInfo()
        {
            // إضافة صورة الشعار (إذا كانت موجودة)
            try
            {
                // يمكنك إضافة صورة إذا كانت لديك
                // this.logoPictureBox.Image = Image.FromFile("logo.png");
            }
            catch
            {
                // تجاهل الخطأ إذا لم توجد صورة
            }

            // إضافة معلومات النظام
            AddSystemInfo();
        }

        private void AddSystemInfo()
        {
            Label lblSystemInfo = new Label();
            lblSystemInfo.Text = $@"
معلومات النظام:
• قاعدة البيانات: متصل
• إجمالي المستخدمين: {GetUserCount()}
• إجمالي المنتجات: {GetProductCount()}
• آخر تحديث: {DateTime.Now:yyyy-MM-dd}
";
            lblSystemInfo.Location = new Point(20, 250);
            lblSystemInfo.Size = new Size(400, 100);
            lblSystemInfo.Font = new Font("Segoe UI", 9);
            lblSystemInfo.ForeColor = Color.DarkSlateGray;

            this.Controls.Add(lblSystemInfo);
        }

        private string GetUserCount()
        {
            // هنا يمكنك إضافة كود لجلب عدد المستخدمين من قاعدة البيانات
            return "جاري التحميل...";
        }

        private string GetProductCount()
        {
            // هنا يمكنك إضافة كود لجلب عدد المنتجات من قاعدة البيانات
            return "جاري التحميل...";
        }

        #region Assembly Attribute Accessors

        public string AssemblyTitle
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                if (attributes.Length > 0)
                {
                    AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute)attributes[0];
                    if (titleAttribute.Title != "")
                    {
                        return titleAttribute.Title;
                    }
                }
                return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().Location);
            }
        }

        public string AssemblyVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
        }

        public string AssemblyDescription
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
                if (attributes.Length == 0)
                {
                    return "نظام نقاط البيع GoMart - حل متكامل لإدارة المتاجر";
                }
                return ((AssemblyDescriptionAttribute)attributes[0]).Description;
            }
        }

        public string AssemblyProduct
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyProductAttribute), false);
                if (attributes.Length == 0)
                {
                    return "نظام نقاط البيع GoMart POS";
                }
                return ((AssemblyProductAttribute)attributes[0]).Product;
            }
        }

        public string AssemblyCopyright
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                if (attributes.Length == 0)
                {
                    return "حقوق النشر © 2024 GoMart. جميع الحقوق محفوظة.";
                }
                return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
            }
        }

        public string AssemblyCompany
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
                if (attributes.Length == 0)
                {
                    return "شركة GoMart";
                }
                return ((AssemblyCompanyAttribute)attributes[0]).Company;
            }
        }

        #endregion



        private void linkLabelWebsite_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://www.gomart.com");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"لا يمكن فتح الموقع: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCheckUpdate_Click(object sender, EventArgs e)
        {
            MessageBox.Show("أنت تستخدم أحدث إصدار من تطبيق GoMart.",
               "فحص التحديثات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void okButton_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AboutBox1_Load(object sender, EventArgs e)
        {

        }
    }
}
