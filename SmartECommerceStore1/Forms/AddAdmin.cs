using SmartECommerceStore1.DAL;
using SmartECommerceStore1.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartECommerceStore1.Forms
{
    public partial class AddAdmin : Form
    {
        private AdminDAL _adminDAL;
        private string _selectedAdminId = "";
        private bool _isEditMode = false;

        // ألوان للتحقق
        private Color validColor = Color.LightGreen;
        private Color invalidColor = Color.LightPink;
        private Color normalColor = Color.White;
        public AddAdmin()
        {
            InitializeComponent();
            _adminDAL = new AdminDAL();

        }

        private void AddAdmin_Load(object sender, EventArgs e)
        {
            InitializeForm();
            LoadAdmins();
            UpdateFormState();

            // إضافة أحداث التحقق الفوري
            AddRealTimeValidation();
        }

        private void InitializeForm()
        {
            SetEditMode(false);

            // إعداد ألوان الأزرار
            btnAdd.BackColor = Color.FromArgb(40, 167, 69); // أخضر
            btnUpdate.BackColor = Color.FromArgb(0, 123, 255); // أزرق
            btnDelete.BackColor = Color.FromArgb(220, 53, 69); // أحمر
            btnClear.BackColor = Color.FromArgb(108, 117, 125); // رمادي

            // إعداد DataGridView
            ConfigureDataGridView();

            // إعداد ToolTips
            SetupToolTips();

            // تعيين التركيز على أول حقل
            txtAdminID.Focus();

            // إعداد زر عرض/إخفاء كلمة المرور
            txtAdminPass.PasswordChar = '*';
        }

        private void ConfigureDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            // إضافة أعمدة
            AddDataGridViewColumns();
        }

        private void AddDataGridViewColumns()
        {
            dataGridView1.Columns.Clear();

            // عمود اسم المستخدم
            DataGridViewTextBoxColumn colUsername = new DataGridViewTextBoxColumn();
            colUsername.Name = "AdminID";
            colUsername.HeaderText = "Username";
            colUsername.DataPropertyName = "AdminID";
            colUsername.Width = 100;
            dataGridView1.Columns.Add(colUsername);

            // عمود الاسم الكامل
            DataGridViewTextBoxColumn colFullName = new DataGridViewTextBoxColumn();
            colFullName.Name = "FullName";
            colFullName.HeaderText = "Full Name";
            colFullName.DataPropertyName = "FullName";
            colFullName.Width = 150;
            dataGridView1.Columns.Add(colFullName);

            // عمود البريد الإلكتروني
            DataGridViewTextBoxColumn colEmail = new DataGridViewTextBoxColumn();
            colEmail.Name = "Email";
            colEmail.HeaderText = "Email";
            colEmail.DataPropertyName = "Email";
            colEmail.Width = 150;
            dataGridView1.Columns.Add(colEmail);

            // عمود الهاتف
            DataGridViewTextBoxColumn colPhone = new DataGridViewTextBoxColumn();
            colPhone.Name = "Phone";
            colPhone.HeaderText = "Phone";
            colPhone.DataPropertyName = "Phone";
            colPhone.Width = 100;
            dataGridView1.Columns.Add(colPhone);

            // عمود تاريخ الإنشاء
            DataGridViewTextBoxColumn colCreatedDate = new DataGridViewTextBoxColumn();
            colCreatedDate.Name = "CreatedDate";
            colCreatedDate.HeaderText = "Created Date";
            colCreatedDate.DataPropertyName = "CreatedDate";
            colCreatedDate.Width = 120;
            colCreatedDate.DefaultCellStyle.Format = "yyyy-MM-dd";
            dataGridView1.Columns.Add(colCreatedDate);

            // عمود آخر دخول
            DataGridViewTextBoxColumn colLastLogin = new DataGridViewTextBoxColumn();
            colLastLogin.Name = "LastLoginDate";
            colLastLogin.HeaderText = "Last Login";
            colLastLogin.DataPropertyName = "LastLoginDate";
            colLastLogin.Width = 120;
            colLastLogin.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            dataGridView1.Columns.Add(colLastLogin);
        }

        private void SetupToolTips()
        {
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(txtAdminID, "أدخل اسم المستخدم (3-50 حرف، إنجليزية فقط)");
            toolTip.SetToolTip(txtAdminPass, "أدخل كلمة مرور قوية");
            toolTip.SetToolTip(txtAdminName, "أدخل الاسم الكامل (2-100 حرف)");
            toolTip.SetToolTip(txtEmail, "أدخل البريد الإلكتروني (اختياري)");
            toolTip.SetToolTip(txtPhone, "أدخل رقم الهاتف (اختياري)");
            toolTip.SetToolTip(btnAdd, "إضافة مسؤول جديد");
            toolTip.SetToolTip(btnUpdate, "تحديث المسؤول المحدد");
            toolTip.SetToolTip(btnDelete, "حذف المسؤول المحدد");
            toolTip.SetToolTip(btnClear, "مسح جميع الحقول");
            //  toolTip.SetToolTip(btnShowPassword, "عرض/إخفاء كلمة المرور");
            toolTip.SetToolTip(btnGeneratePassword, "توليد كلمة مرور قوية");
            //  toolTip.SetToolTip(btnValidateAll, "التحقق من جميع الحقول");
        }

        private void LoadAdmins()
        {
            try
            {
                var admins = _adminDAL.GetAllAdmins();
                dataGridView1.DataSource = admins;

                // تحديث العداد
                lblAdminsCount.Text = $"عدد المسؤولين: {admins.Count}";

                if (admins.Count == 0)
                {
                    ShowStatusMessage("لم يتم العثور على مسؤولين. أضف أول مسؤول.", Color.Orange);
                }
                else
                {
                    ClearStatusMessage();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في تحميل المسؤولين: {ex.Message}");
            }
        }

        private void UpdateFormState()
        {
            if (_isEditMode)
            {
                lblMode.Text = $"وضع التحرير - المستخدم: {_selectedAdminId}";
                lblMode.ForeColor = Color.Blue;
            }
            else
            {
                lblMode.Text = "وضع الإضافة - مسؤول جديد";
                lblMode.ForeColor = Color.Green;
            }
        }

        private void SetEditMode(bool isEdit)
        {
            _isEditMode = isEdit;

            btnAdd.Visible = !isEdit;
            btnUpdate.Visible = isEdit;
            btnDelete.Visible = isEdit;

            // في وضع التحرير، لا يمكن تغيير اسم المستخدم
            txtAdminID.ReadOnly = isEdit;

            UpdateFormState();
        }

        private void ClearForm()
        {
            txtAdminID.Clear();
            txtAdminPass.Clear();
            txtAdminName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();

            _selectedAdminId = "";
            SetEditMode(false);

            txtAdminID.Focus();
        }

        #region التحقق الفوري

        private void AddRealTimeValidation()
        {
            txtAdminID.TextChanged += ValidateUsernameRealTime;
            txtAdminPass.TextChanged += ValidatePasswordRealTime;
            txtAdminName.TextChanged += ValidateFullNameRealTime;
            txtEmail.TextChanged += ValidateEmailRealTime;
            txtPhone.TextChanged += ValidatePhoneRealTime;
        }

        private void ValidateUsernameRealTime(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdminID.Text))
            {
                txtAdminID.BackColor = normalColor;
                lblUsernameError.Visible = false;
                return;
            }

            bool isValid = ValidationHelper.IsValidAdminUsername(txtAdminID.Text);
            txtAdminID.BackColor = isValid ? validColor : invalidColor;
            lblUsernameError.Visible = !isValid;

            if (!isValid)
            {
                lblUsernameError.Text = "اسم المستخدم غير صحيح";
            }
        }

        private void ValidatePasswordRealTime(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdminPass.Text))
            {
                txtAdminPass.BackColor = normalColor;
                lblPasswordError.Visible = false;
                return;
            }

            bool isValid = ValidationHelper.IsStrongPassword(txtAdminPass.Text);
            txtAdminPass.BackColor = isValid ? validColor : invalidColor;
            lblPasswordError.Visible = !isValid;

            if (!isValid)
            {
                UpdatePasswordStrength(txtAdminPass.Text);
            }
            else
            {
                lblPasswordError.Text = "كلمة مرور قوية ✓";
                lblPasswordError.ForeColor = Color.Green;
            }
        }

        private void ValidateEmailRealTime(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                txtEmail.BackColor = normalColor;
                lblEmailError.Visible = false;
                return;
            }

            bool isValid = ValidationHelper.IsValidEmail(txtEmail.Text);
            txtEmail.BackColor = isValid ? validColor : invalidColor;
            lblEmailError.Visible = !isValid;

            if (!isValid)
            {
                lblEmailError.Text = "بريد إلكتروني غير صحيح";
            }
        }

        private void ValidatePhoneRealTime(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                txtPhone.BackColor = normalColor;
                lblPhoneError.Visible = false;
                return;
            }

            bool isValid = ValidationHelper.IsValidSaudiPhoneNumber(txtPhone.Text);
            txtPhone.BackColor = isValid ? validColor : invalidColor;
            lblPhoneError.Visible = !isValid;

            if (!isValid)
            {
                lblPhoneError.Text = "رقم هاتف غير صحيح";
            }
        }


        private void UpdatePasswordStrength(string password)
        {
            int score = 0;
            string message = "كلمة المرور يجب أن تحتوي على:";

            if (password.Length >= 8) score++;
            else message += "\n• 8 أحرف على الأقل";

            if (Regex.IsMatch(password, "[A-Z]")) score++;
            else message += "\n• حرف كبير واحد (A-Z)";

            if (Regex.IsMatch(password, "[a-z]")) score++;
            else message += "\n• حرف صغير واحد (a-z)";

            if (Regex.IsMatch(password, "[0-9]")) score++;
            else message += "\n• رقم واحد (0-9)";

            if (Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>]")) score++;
            else message += "\n• حرف خاص واحد (!@#$%^&*)";

            if (!Regex.IsMatch(password, @"^[a-zA-Z0-9!@#$%^&*(),.?""{}|<>]+$"))
            {
                message += "\n• أحرف إنجليزية فقط";
            }


            lblPasswordError.Text = message;
            lblPasswordError.ForeColor = GetPasswordStrengthColor(score);
        }

        private Color GetPasswordStrengthColor(int score)
        {
            switch (score)
            {
                case 5: return Color.Green;
                case 4: return Color.Orange;
                case 3: return Color.OrangeRed;
                default: return Color.Red;
            }
        }

        #endregion

        #region التحقق الكامل

        private bool ValidateInput()
        {
            bool allValid = true;
            string errorMessages = "";

            // التحقق من اسم المستخدم
            if (string.IsNullOrWhiteSpace(txtAdminID.Text))
            {
                errorMessages += "• الرجاء إدخال اسم المستخدم\n";
                txtAdminID.BackColor = invalidColor;
                allValid = false;
            }
            else if (!ValidationHelper.IsValidAdminUsername(txtAdminID.Text))
            {
                errorMessages += "• " + ValidationHelper.GetAdminUsernameErrorMessage() + "\n";
                txtAdminID.BackColor = invalidColor;
                allValid = false;
            }

            // التحقق من كلمة المرور
            if (string.IsNullOrWhiteSpace(txtAdminPass.Text))
            {
                errorMessages += "• الرجاء إدخال كلمة المرور\n";
                txtAdminPass.BackColor = invalidColor;
                allValid = false;
            }
            else if (!ValidationHelper.IsStrongPassword(txtAdminPass.Text))
            {
                errorMessages += "• " + ValidationHelper.GetPasswordErrorMessage() + "\n";
                txtAdminPass.BackColor = invalidColor;
                allValid = false;
            }

            // التحقق من الاسم الكامل
            if (string.IsNullOrWhiteSpace(txtAdminName.Text))
            {
                errorMessages += "• الرجاء إدخال الاسم الكامل\n";
                txtAdminName.BackColor = invalidColor;
                allValid = false;
            }
            else if (!ValidationHelper.IsValidAdminFullName(txtAdminName.Text))
            {
                errorMessages += "• " + ValidationHelper.GetAdminFullNameErrorMessage() + "\n";
                txtAdminName.BackColor = invalidColor;
                allValid = false;
            }

            // التحقق من البريد الإلكتروني (إذا تم إدخاله)
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                if (!ValidationHelper.IsValidEmail(txtEmail.Text))
                {
                    errorMessages += "• " + ValidationHelper.GetEmailErrorMessage() + "\n";
                    txtEmail.BackColor = invalidColor;
                    allValid = false;
                }
            }

            // التحقق من الهاتف (إذا تم إدخاله)
            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                if (!ValidationHelper.IsValidSaudiPhoneNumber(txtPhone.Text))
                {
                    errorMessages += "• " + ValidationHelper.GetPhoneErrorMessage() + "\n";
                    txtPhone.BackColor = invalidColor;
                    allValid = false;
                }
            }

            if (!allValid)
            {
                ShowValidationError(errorMessages);
            }

            return allValid;
        }

        private void ShowValidationError(string errorMessages)
        {
            MessageBox.Show("يوجد أخطاء في المدخلات:\n\n" + errorMessages,
                "أخطاء في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


        #endregion

        #region أحداث الأزرار الرئيسية



        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput())
                    return;

                // التحقق من عدم تكرار اسم المستخدم
                if (_adminDAL.IsAdminIdExists(txtAdminID.Text.Trim()))
                {
                    ShowErrorMessage($"اسم المستخدم '{txtAdminID.Text}' موجود مسبقاً");
                    txtAdminID.Focus();
                    txtAdminID.SelectAll();
                    return;
                }

                // تنسيق الاسم
                string formattedName = ValidationHelper.FormatAdminName(txtAdminName.Text.Trim());

                // إنشاء كائن Admin جديد
                Admin newAdmin = new Admin
                {
                    AdminID = txtAdminID.Text.Trim(),
                    Password = txtAdminPass.Text.Trim(),
                    FullName = formattedName,
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                // إضافة المسؤول إلى قاعدة البيانات
                bool success = _adminDAL.AddAdmin(newAdmin);

                if (success)
                {
                    ShowSuccessMessage($"تمت إضافة المسؤول '{newAdmin.FullName}' بنجاح");
                    ClearForm();
                    LoadAdmins();
                }
                else
                {
                    ShowErrorMessage("فشل في إضافة المسؤول");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في إضافة المسؤول: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_selectedAdminId))
                {
                    ShowErrorMessage("الرجاء اختيار مسؤول للتحديث");
                    return;
                }

                if (!ValidateInput())
                    return;

                // تنسيق الاسم
                string formattedName = ValidationHelper.FormatAdminName(txtAdminName.Text.Trim());

                // إنشاء كائن Admin للتحديث
                Admin admin = new Admin
                {
                    AdminID = _selectedAdminId,
                    Password = txtAdminPass.Text.Trim(),
                    FullName = formattedName,
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone.Text.Trim()
                };

                // تحديث المسؤول
                bool success = _adminDAL.UpdateAdmin(admin);

                if (success)
                {
                    ShowSuccessMessage($"تم تحديث المسؤول '{admin.FullName}' بنجاح");
                    ClearForm();
                    LoadAdmins();
                }
                else
                {
                    ShowErrorMessage("فشل في تحديث المسؤول");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في تحديث المسؤول: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_selectedAdminId))
                {
                    ShowErrorMessage("الرجاء اختيار مسؤول للحذف");
                    return;
                }

                // منع حذف المسؤول الحالي
                if (_selectedAdminId == UserSession.CurrentUser?.UserName)
                {
                    ShowErrorMessage("لا يمكنك حذف حسابك الخاص أثناء تسجيل الدخول");
                    return;
                }

                var admin = _adminDAL.GetAdminById(_selectedAdminId);
                if (admin == null)
                {
                    ShowErrorMessage("المسؤول غير موجود");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"هل أنت متأكد من حذف المسؤول '{admin.FullName}'؟\n\n" +
                    "ملاحظة: لا يمكن حذف آخر مسؤول نشط في النظام.",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    bool success = _adminDAL.DeleteAdmin(_selectedAdminId);

                    if (success)
                    {
                        ShowSuccessMessage($"تم حذف المسؤول '{admin.FullName}' بنجاح");
                        ClearForm();
                        LoadAdmins();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في حذف المسؤول: {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                _selectedAdminId = row.Cells["AdminID"].Value.ToString();
                txtAdminID.Text = _selectedAdminId;
                txtAdminName.Text = row.Cells["FullName"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";

                // كلمة المرور لا تظهر في الجدول لأسباب أمنية
                var admin = _adminDAL.GetAdminById(_selectedAdminId);
                if (admin != null)
                {
                    txtAdminPass.Text = admin.Password;
                }

                SetEditMode(true);

                ShowStatusMessage($"تم اختيار المسؤول: {txtAdminName.Text}", Color.Blue);
            }
        }

        private void btnGeneratePassword_Click(object sender, EventArgs e)
        {
            string generatedPassword = GenerateStrongPassword();
            txtAdminPass.Text = generatedPassword;
            txtAdminPass.PasswordChar = '\0';


            MessageBox.Show($"تم توليد كلمة مرور قوية:\n{generatedPassword}\n\nيرجى نسخها وحفظها في مكان آمن.",
                "كلمة مرور مولدة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string GenerateStrongPassword()
        {
            string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string lowercase = "abcdefghijklmnopqrstuvwxyz";
            string numbers = "0123456789";
            string symbols = "!@#$%^&*";

            Random random = new Random();
            char[] password = new char[12];

            password[0] = uppercase[random.Next(uppercase.Length)];
            password[1] = lowercase[random.Next(lowercase.Length)];
            password[2] = numbers[random.Next(numbers.Length)];
            password[3] = symbols[random.Next(symbols.Length)];

            string allChars = uppercase + lowercase + numbers + symbols;
            for (int i = 4; i < 12; i++)
            {
                password[i] = allChars[random.Next(allChars.Length)];
            }

            for (int i = 0; i < password.Length; i++)
            {
                int randomIndex = random.Next(password.Length);
                char temp = password[i];
                password[i] = password[randomIndex];
                password[randomIndex] = temp;
            }

            return new string(password);
        }

        private void txtAdminID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
            {
                e.Handled = true;
                ShowToolTip(txtAdminID, "اسم المستخدم لا يمكن أن يحتوي على مسافات");
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEmail.Text) && txtEmail.Text.Contains("@"))
            {
                int cursorPos = txtEmail.SelectionStart;
                string beforeAt = txtEmail.Text.Substring(0, txtEmail.Text.IndexOf('@'));
                string afterAt = txtEmail.Text.Substring(txtEmail.Text.IndexOf('@')).ToLower();

                txtEmail.Text = beforeAt + afterAt;
                txtEmail.SelectionStart = cursorPos;
            }
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            if (txtPhone.Text.StartsWith("05") && txtPhone.Text.Length > 2)
            {
                txtPhone.Text = txtPhone.Text.Substring(2);
                txtPhone.SelectionStart = txtPhone.Text.Length;
            }

            if (txtPhone.Text.Length >= 3 && !txtPhone.Text.Contains("-"))
            {
                string formatted = txtPhone.Text;
                if (formatted.Length > 3)
                {
                    formatted = formatted.Insert(3, "-");
                }
                if (formatted.Length > 7)
                {
                    formatted = formatted.Insert(7, "-");
                }

                if (formatted != txtPhone.Text)
                {
                    int cursorPos = txtPhone.SelectionStart;
                    txtPhone.Text = formatted;
                    txtPhone.SelectionStart = cursorPos + (formatted.Length - txtPhone.Text.Length);
                }
            }
        }

        private void ShowToolTip(Control control, string message)
        {
            ToolTip toolTip = new ToolTip();
            toolTip.Show(message, control, 0, -20, 2000);
        }

        #endregion

        #region دوال المساعدة

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowStatusMessage(string message, Color color)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
            lblStatus.Visible = true;
        }

        private void ClearStatusMessage()
        {
            lblStatus.Visible = false;
            lblStatus.Text = string.Empty;
        }

        #endregion

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ValidateFullNameRealTime(object sender, EventArgs e)
        {
            //if (string.IsNullOrWhiteSpace(txtAdminName.Text))
            //{
            //    txtAdminName.BackColor = normalColor;
            //    lblNameError.Visible = false;
            //    return;
            //}

            //bool isValid = ValidationHelper.IsValidAdminFullName(txtAdminName.Text);
            //txtAdminName.BackColor = isValid ? validColor : invalidColor;
            //lblNameError.Visible = !isValid;

            //if (!isValid)
            //{
            //    lblNameError.Text = "الاسم الكامل غير صحيح";
            //}
        }
    }
}
