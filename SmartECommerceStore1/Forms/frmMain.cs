using SmartECommerceStore1.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartECommerceStore1.Forms
{
    public partial class frmMain : Form
    {
        // متغير لتتبع النافذة النشطة
        private Form activeForm = null;
        public frmMain()
        {
            InitializeComponent();
            SetupMenuPermissions();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // عرض معلومات المستخدم المسجل
            DisplayUserInfo();

            // تحديث حالة القائمة حسب صلاحيات المستخدم
            UpdateMenuBasedOnUserRole();

            // إظهار رسالة ترحيب
            ShowWelcomeMessage(); // عرض معلومات المستخدم المسجل
            DisplayUserInfo();

            // تحديث حالة القائمة حسب صلاحيات المستخدم
            UpdateMenuBasedOnUserRole();

            // إظهار رسالة ترحيب
            ShowWelcomeMessage();
        }

        private void DisplayUserInfo()
        {
            if (UserSession.CurrentUser != null)
            {
                // عرض اسم المستخدم في شريط الحالة
                toolStripStatusLabel1.Text = UserSession.CurrentUser.FullName;

                // عرض نوع المستخدم
                toolStripStatusLabel3.Text = $"({UserSession.CurrentUser.UserType})";

                // عرض الوقت الحالي
                toolStripStatusLabel2.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            }
            else
            {
                // إذا لم يكن هناك مستخدم مسجل، العودة إلى شاشة الدخول
                MessageBox.Show("No user session found. Returning to login.",
                    "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Hide();
                Form1 loginForm = new Form1();
                loginForm.Show();
            }
        }


        private void SetupMenuPermissions()
        {
            // إعداد ألوان وأيقونات القائمة
            masterToolStripMenuItem.ForeColor = Color.DarkBlue;
            productToolStripMenuItem.ForeColor = Color.DarkGreen;
            sellingToolStripMenuItem1.ForeColor = Color.DarkRed;
            addUserToolStripMenuItem.ForeColor = Color.Purple;
            helpToolStripMenuItem.ForeColor = Color.DarkOrange;
        }

        private void UpdateMenuBasedOnUserRole()
        {
            if (UserSession.CurrentUser != null)
            {
                if (UserSession.CurrentUser.UserType == "Seller")
                {
                    // تعطيل خيارات المسؤول للبائع
                    masterToolStripMenuItem.Enabled = false;
                    productToolStripMenuItem.Enabled = false;
                    addUserToolStripMenuItem.Enabled = false;

                    // تغيير لون العناصر المعطلة
                    masterToolStripMenuItem.ForeColor = Color.Gray;
                    productToolStripMenuItem.ForeColor = Color.Gray;
                    addUserToolStripMenuItem.ForeColor = Color.Gray;

                    // تمكين خيارات البائع فقط
                    sellingToolStripMenuItem1.Enabled = true;
                    sellerToolStripMenuItem.Enabled = true;
                }
                else if (UserSession.CurrentUser.UserType == "Admin")
                {
                    // تمكين جميع الخيارات للمسؤول
                    masterToolStripMenuItem.Enabled = true;
                    productToolStripMenuItem.Enabled = true;
                    addUserToolStripMenuItem.Enabled = true;
                    sellerToolStripMenuItem.Enabled = true;
                }
            }
        }
        private void ShowWelcomeMessage()
        {
            if (UserSession.CurrentUser != null)
            {
                string welcomeMessage = $"Welcome, {UserSession.CurrentUser.FullName}!";
                if (UserSession.CurrentUser.UserType == "Admin")
                {
                    welcomeMessage += " (Administrator)";
                }
                else
                {
                    welcomeMessage += " (Seller)";
                }

                // يمكنك إظهار رسالة ترحيب هنا إذا أردت
                // MessageBox.Show(welcomeMessage, "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void categoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCategory categoryForm = new frmCategory();
            categoryForm.ShowDialog();
        }

        private void sellingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddNewSeller sellerForm = new frmAddNewSeller();
            sellerForm.ShowDialog();
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddAdmin adminForm = new AddAdmin();
            adminForm.ShowDialog();
        }

        private void addProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddProduct productForm = new AddProduct();
            productForm.ShowDialog();
        }

        private void sellerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SellingForm sellingForm = new SellingForm();
            sellingForm.ShowDialog();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox1 aboutForm = new AboutBox1();
            aboutForm.ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExitApplication();
        }

        private void logouToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LogoutUser();
        }

        private void LogoutUser()
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // تسجيل خروج المستخدم
                UserSession.Logout();

                // إغلاق جميع النوافذ المفتوحة
                foreach (Form form in Application.OpenForms)
                {
                    if (form != this && form is Form1 == false)
                    {
                        form.Close();
                    }
                }

                // العودة إلى شاشة الدخول
                this.Hide();
                Form1 loginForm = new Form1();
                loginForm.Show();
            }
        }

        private void ExitApplication()
        {
            DialogResult result = MessageBox.Show(
                "Do you really want to exit the application?",
                "Exit Application",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void UpdateStatusBar()
        {
            // تحديث الوقت في شريط الحالة
            toolStripStatusLabel2.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }


        private void frmMain_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            // منع الإغلاق المباشر، استخدام Logout أو Exit بدلاً من ذلك
            LogoutUser();
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateStatusBar();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "GoMart Application v1.0\n\n" +
                "For assistance:\n" +
                "1. Contact System Administrator\n" +
                "2. Check User Manual\n" +
                "3. Email: support@gomart.com",
                "Help & Support",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

       
    }
}
