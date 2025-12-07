using SmartECommerceStore1.DAL;
using SmartECommerceStore1.Data;
using SmartECommerceStore1.Forms;
using SmartECommerceStore1.Model;
using System;
using System.Windows.Forms;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SmartECommerceStore1
{
    public partial class Form1 : Form
    {
        private LoginDAL loginDAL;
        //bool isExitButtonClicked = false;



        public Form1()
        {
            InitializeComponent();
            loginDAL = new LoginDAL();

            // مهم: نضيف عناصر ComboBox هنا في Constructor
            InitializeComboBox();
        }

        private void InitializeComboBox()
        {
            // تأكد من أن ComboBox فارغ أولاً
            cmbRole.Items.Clear();

            // إضافة العناصر
            cmbRole.Items.Add("Select Role");
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Seller");

            // تعيين الفهرس الافتراضي
            cmbRole.SelectedIndex = 0; // "Select Role"
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // فقط تعيين القيم الافتراضية للنص
            txtUsername.Text = "Admin";
            txtPass.Text = "12345";

            // تحديث حالة الأزرار
            UpdateLoginButtonState();



        }



        private void UpdateLoginButtonState()
        {
            // تفعيل زر الدخول فقط إذا:
            // 1. تم اختيار role (ليس "Select Role")
            // 2. حقل username ليس فارغاً
            // 3. حقل password ليس فارغاً

            bool isRoleSelected = cmbRole.SelectedIndex > 0;
            bool hasUsername = !string.IsNullOrWhiteSpace(txtUsername.Text);
            bool hasPassword = !string.IsNullOrWhiteSpace(txtPass.Text);

            btnLogin.Enabled = isRoleSelected && hasUsername && hasPassword;

            // تغيير لون الزر حسب الحالة (اختياري)
            btnLogin.BackColor = btnLogin.Enabled ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightGray;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateLoginButtonState();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            UpdateLoginButtonState();
        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {
            UpdateLoginButtonState();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من اختيار الدور
                if (cmbRole.SelectedIndex <= 0)
                {
                    MessageBox.Show("Please select a role (Admin or Seller)",
                        "Role Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbRole.Focus();
                    return;
                }

                // التحقق من اسم المستخدم
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Please enter username",
                        "Username Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                // التحقق من كلمة المرور
                if (string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    MessageBox.Show("Please enter password",
                        "Password Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPass.Focus();
                    return;
                }

                // الحصول على نوع المستخدم المحدد
                string userType = cmbRole.SelectedItem.ToString();

                // عرض مؤشر الانتظار
                Cursor = Cursors.WaitCursor;
                btnLogin.Enabled = false;

                // التحقق من بيانات الدخول
                UserSession userSession = loginDAL.ValidateUser(
                    txtUsername.Text.Trim(),
                    txtPass.Text.Trim(),
                    userType
                );

                // إعادة تعيين المؤشر
                Cursor = Cursors.Default;
                btnLogin.Enabled = true;

                if (userSession != null)
                {
                    // حفظ بيانات المستخدم في الجلسة
                    UserSession.CurrentUser = userSession;

                    // عرض رسالة نجاح
                    MessageBox.Show($"Login successful!\nWelcome {userSession.FullName}",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // إخفاء واجهة الدخول وفتح الواجهة الرئيسية
                    this.Hide();
                    frmMain mainForm = new frmMain();
                    mainForm.Show();
                }
                else
                {
                    // رسالة خطأ في حالة فشل الدخول
                    MessageBox.Show("Invalid username or password.\nPlease check and try again.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // مسح حقل كلمة المرور وإعادة التركيز
                    txtPass.Clear();
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                // إعادة تعيين المؤشر في حالة الخطأ
                Cursor = Cursors.Default;
                btnLogin.Enabled = true;

                MessageBox.Show($"An error occurred during login:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // تسجيل الخطأ للتصحيح
                Console.WriteLine($"Login Error: {ex.Message}\n{ex.StackTrace}");
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void Form1_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void linkLabelForgotPassword_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Please contact the system administrator to reset your password.",
                "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void txtPass_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالدخول بالضغط على Enter في حقل كلمة المرور
            if (e.KeyChar == (char)Keys.Enter && btnLogin.Enabled)
            {
                btnLogin_Click(sender, e);
            }
        }

        
        
    }
}