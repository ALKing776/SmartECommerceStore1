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
    public partial class frmAddNewSeller : Form
    {
        private SellerDAL _sellerDAL;
        private int _selectedSellerId = 0;
        private bool _isEditMode = false;

        // ألوان للتحقق
        private Color validColor = Color.LightGreen;
        private Color invalidColor = Color.LightPink;
        private Color normalColor = Color.White;
        public frmAddNewSeller()
        {
            InitializeComponent();
            _sellerDAL = new SellerDAL();
        }

        private void frmAddNewSeller_Load(object sender, EventArgs e)
        {
            InitializeForm();
            LoadSellers();
            UpdateFormState();

            // إضافة أحداث التحقق الفوري
            AddRealTimeValidation();
        }


        private void AddRealTimeValidation()
        {
            // تحقق فوري عند تغيير النص
            txtPhone.TextChanged += ValidatePhoneRealTime;
            txtEmail.TextChanged += ValidateEmailRealTime;
            txtPass.TextChanged += ValidatePasswordRealTime;
            txtAge.TextChanged += ValidateAgeRealTime;
            txtFullName.TextChanged += ValidateNameRealTime;
        }


        private void InitializeForm()
        {
            // إعداد الحالة الأولية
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
            txtSellerName.Focus();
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

            // عمود ID
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "SellerID";
            colId.HeaderText = "ID";
            colId.DataPropertyName = "SellerID";
            colId.Width = 50;
            dataGridView1.Columns.Add(colId);

            // عمود اسم المستخدم
            DataGridViewTextBoxColumn colUsername = new DataGridViewTextBoxColumn();
            colUsername.Name = "SellerName";
            colUsername.HeaderText = "Username";
            colUsername.DataPropertyName = "SellerName";
            colUsername.Width = 100;
            dataGridView1.Columns.Add(colUsername);

            // عمود الاسم الكامل
            DataGridViewTextBoxColumn colFullName = new DataGridViewTextBoxColumn();
            colFullName.Name = "FullName";
            colFullName.HeaderText = "Full Name";
            colFullName.DataPropertyName = "FullName";
            colFullName.Width = 150;
            dataGridView1.Columns.Add(colFullName);

            // عمود العمر
            DataGridViewTextBoxColumn colAge = new DataGridViewTextBoxColumn();
            colAge.Name = "SellerAge";
            colAge.HeaderText = "Age";
            colAge.DataPropertyName = "SellerAge";
            colAge.Width = 60;
            dataGridView1.Columns.Add(colAge);

            // عمود الهاتف
            DataGridViewTextBoxColumn colPhone = new DataGridViewTextBoxColumn();
            colPhone.Name = "SellerPhone";
            colPhone.HeaderText = "Phone";
            colPhone.DataPropertyName = "SellerPhone";
            colPhone.Width = 100;
            dataGridView1.Columns.Add(colPhone);

            // عمود البريد الإلكتروني
            DataGridViewTextBoxColumn colEmail = new DataGridViewTextBoxColumn();
            colEmail.Name = "Email";
            colEmail.HeaderText = "Email";
            colEmail.DataPropertyName = "Email";
            colEmail.Width = 150;
            dataGridView1.Columns.Add(colEmail);

            // عمود تاريخ الانضمام
            DataGridViewTextBoxColumn colJoinDate = new DataGridViewTextBoxColumn();
            colJoinDate.Name = "JoinDate";
            colJoinDate.HeaderText = "Join Date";
            colJoinDate.DataPropertyName = "JoinDate";
            colJoinDate.Width = 120;
            colJoinDate.DefaultCellStyle.Format = "yyyy-MM-dd";
            dataGridView1.Columns.Add(colJoinDate);
        }

        private void SetupToolTips()
        {
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(txtSellerName, "Enter unique username for login");
            toolTip.SetToolTip(txtPass, "Enter password for login");
            toolTip.SetToolTip(txtFullName, "Enter seller's full name");
            toolTip.SetToolTip(txtAge, "Enter seller's age (optional)");
            toolTip.SetToolTip(txtPhone, "Enter phone number (optional)");
            toolTip.SetToolTip(txtEmail, "Enter email address (optional)");
            toolTip.SetToolTip(txtAddress, "Enter address (optional)");
            toolTip.SetToolTip(btnAdd, "Add new seller");
            toolTip.SetToolTip(btnUpdate, "Update selected seller");
            toolTip.SetToolTip(btnDelete, "Delete selected seller");
            toolTip.SetToolTip(btnClear, "Clear all fields");
        }

        private void LoadSellers()
        {
            try
            {
                var sellers = _sellerDAL.GetAllSellers();
                dataGridView1.DataSource = sellers;

                // تحديث العداد
                lblTotalSellers.Text = $"Total Sellers: {sellers.Count}";

                if (sellers.Count == 0)
                {
                    ShowStatusMessage("No sellers found. Add your first seller.", Color.Orange);
                }
                else
                {
                    ClearStatusMessage();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading sellers: {ex.Message}");
            }
        }

        private void UpdateFormState()
        {
            // تحديث حالة الأزرار حسب وضع التحرير
            if (_isEditMode)
            {
                lblMode.Text = "Edit Mode - Seller ID: " + _selectedSellerId;
                lblMode.ForeColor = Color.Blue;
            }
            else
            {
                lblMode.Text = "Add New Seller Mode";
                lblMode.ForeColor = Color.Green;
            }
        }

        private void SetEditMode(bool isEdit)
        {
            _isEditMode = isEdit;

            btnAdd.Visible = !isEdit;
            btnUpdate.Visible = isEdit;
            btnDelete.Visible = isEdit;

            txtSellerName.ReadOnly = isEdit; // لا يمكن تغيير اسم المستخدم في وضع التحرير

            UpdateFormState();
        }

        private void ClearForm()
        {
            txtSellerName.Clear();
            txtPass.Clear();
            txtFullName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();

            _selectedSellerId = 0;
            SetEditMode(false);

            txtSellerName.Focus();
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

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        #region تحديث دالة ValidateInput

        private bool ValidateInput()
        {
            bool allValid = true;
            string errorMessages = "";

            // التحقق من اسم المستخدم
            if (string.IsNullOrWhiteSpace(txtSellerName.Text))
            {
                errorMessages += "• الرجاء إدخال اسم المستخدم\n";
                txtSellerName.BackColor = invalidColor;
                allValid = false;
            }
            else
            {
                txtSellerName.BackColor = validColor;
            }

            // التحقق من كلمة المرور
            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                errorMessages += "• الرجاء إدخال كلمة المرور\n";
                txtPass.BackColor = invalidColor;
                allValid = false;
            }
            else if (!ValidationHelper.IsStrongPassword(txtPass.Text))
            {
                errorMessages += "• " + ValidationHelper.GetPasswordErrorMessage() + "\n";
                txtPass.BackColor = invalidColor;
                allValid = false;
            }
            else
            {
                txtPass.BackColor = validColor;
            }

            // التحقق من الاسم الكامل
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errorMessages += "• الرجاء إدخال الاسم الكامل\n";
                txtFullName.BackColor = invalidColor;
                allValid = false;
            }
            else if (!ValidationHelper.IsValidName(txtFullName.Text))
            {
                errorMessages += "• " + ValidationHelper.GetNameErrorMessage() + "\n";
                txtFullName.BackColor = invalidColor;
                allValid = false;
            }
            else
            {
                txtFullName.BackColor = validColor;
            }

            // التحقق من العمر (إذا تم إدخاله)
            if (!string.IsNullOrWhiteSpace(txtAge.Text))
            {
                if (!int.TryParse(txtAge.Text, out int age))
                {
                    errorMessages += "• الرجاء إدخال عمر صحيح\n";
                    txtAge.BackColor = invalidColor;
                    allValid = false;
                }
                else if (!ValidationHelper.IsValidAge(age))
                {
                    errorMessages += "• " + ValidationHelper.GetAgeErrorMessage() + "\n";
                    txtAge.BackColor = invalidColor;
                    allValid = false;
                }
                else
                {
                    txtAge.BackColor = validColor;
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
                else
                {
                    txtPhone.BackColor = validColor;
                }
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
                else
                {
                    txtEmail.BackColor = validColor;
                }
            }

            // إذا كان هناك أخطاء، عرضها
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


        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من المدخلات
                if (!ValidateInput())
                    return;

                // التحقق من عدم تكرار اسم المستخدم
                if (_sellerDAL.IsSellerNameExists(txtSellerName.Text.Trim()))
                {
                    ShowErrorMessage($"Username '{txtSellerName.Text}' already exists");
                    txtSellerName.Focus();
                    txtSellerName.SelectAll();
                    return;
                }

                // إنشاء كائن Seller جديد
                Seller newSeller = new Seller
                {
                    SellerName = txtSellerName.Text.Trim(),
                    SellerPass = txtPass.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    SellerAge = !string.IsNullOrWhiteSpace(txtAge.Text) ? int.Parse(txtAge.Text) : (int?)null,
                    SellerPhone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    JoinDate = DateTime.Now,
                    IsActive = true
                };

                // إضافة البائع إلى قاعدة البيانات
                int newSellerId = _sellerDAL.AddSeller(newSeller);

                if (newSellerId > 0)
                {
                    ShowSuccessMessage($"Seller '{newSeller.FullName}' added successfully with ID: {newSellerId}");
                    ClearForm();
                    LoadSellers();
                }
                else
                {
                    ShowErrorMessage("Failed to add seller");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error adding seller: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedSellerId == 0)
                {
                    ShowErrorMessage("Please select a seller to update");
                    return;
                }

                // التحقق من المدخلات
                if (!ValidateInput())
                    return;

                // إنشاء كائن Seller للتحديث
                Seller seller = new Seller
                {
                    SellerID = _selectedSellerId,
                    SellerName = txtSellerName.Text.Trim(), // اسم المستخدم لا يتغير عادة
                    SellerPass = txtPass.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    SellerAge = !string.IsNullOrWhiteSpace(txtAge.Text) ? int.Parse(txtAge.Text) : (int?)null,
                    SellerPhone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                };

                // تحديث البائع في قاعدة البيانات
                bool success = _sellerDAL.UpdateSeller(seller);

                if (success)
                {
                    ShowSuccessMessage($"Seller '{seller.FullName}' updated successfully");
                    ClearForm();
                    LoadSellers();
                }
                else
                {
                    ShowErrorMessage("Seller not found or update failed");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error updating seller: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedSellerId == 0)
                {
                    ShowErrorMessage("Please select a seller to delete");
                    return;
                }

                // الحصول على معلومات البائع المحدد
                var seller = _sellerDAL.GetSellerById(_selectedSellerId);
                if (seller == null)
                {
                    ShowErrorMessage("Seller not found");
                    return;
                }

                // تأكيد الحذف
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete seller '{seller.FullName}'?\n\n" +
                    "Note: Sellers can only be deleted if they have no sales records.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // حذف البائع
                    bool success = _sellerDAL.DeleteSeller(_selectedSellerId);

                    if (success)
                    {
                        ShowSuccessMessage($"Seller '{seller.FullName}' deleted successfully");
                        ClearForm();
                        LoadSellers();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error deleting seller: {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            ClearStatusMessage();
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // استخراج بيانات البائع المحدد
                _selectedSellerId = Convert.ToInt32(row.Cells["SellerID"].Value);
                txtSellerName.Text = row.Cells["SellerName"].Value.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();

                // كلمة المرور لا تظهر في الجدول لأسباب أمنية
                // سنحتاج لاستعادتها من قاعدة البيانات إذا أردنا
                var seller = _sellerDAL.GetSellerById(_selectedSellerId);
                if (seller != null)
                {
                    txtPass.Text = seller.SellerPass;
                }

                txtAge.Text = row.Cells["SellerAge"].Value != null ?
                             row.Cells["SellerAge"].Value.ToString() : string.Empty;
                txtPhone.Text = row.Cells["SellerPhone"].Value != null ?
                               row.Cells["SellerPhone"].Value.ToString() : string.Empty;
                txtEmail.Text = row.Cells["Email"].Value != null ?
                               row.Cells["Email"].Value.ToString() : string.Empty;

                // العنوان لا يظهر في الجدول عادة
                if (seller != null)
                {
                    txtAddress.Text = seller.Address;
                }

                // الانتقال إلى وضع التحرير
                SetEditMode(true);

                // إظهار رسالة حالة
                ShowStatusMessage($"Selected seller: {txtFullName.Text}", Color.Blue);
            }
        }


        private void SearchSellers()
        {
            try
            {
                var sellers = _sellerDAL.SearchSellers(txtSearch.Text.Trim());
                dataGridView1.DataSource = sellers;

                // تحديث العداد
                lblTotalSellers.Text = $"Found: {sellers.Count} sellers";

                // إظهار رسالة إذا لم توجد نتائج
                if (sellers.Count == 0)
                {
                    ShowStatusMessage($"No sellers found for '{txtSearch.Text}'", Color.Orange);
                }
                else
                {
                    ClearStatusMessage();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error searching sellers: {ex.Message}");
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadSellers();
            }
            else
            {
                SearchSellers();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchSellers();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadSellers();
        }
        // حدث مزدوج النقر على صف في DataGridView
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dataGridView1_CellClick(sender, e);
            }
        }



        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchSellers();
                e.Handled = true;
            }
        }

        // حدث عند محاولة إدخال أرقام فقط في حقل العمر
        private void txtAge_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام ومفاتيح التحكم فقط
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                ShowToolTip(txtAge, "يُسمح بإدخال الأرقام فقط");
            }
        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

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

            if (!isValid && !string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                lblPhoneError.Text = "رقم هاتف غير صحيح";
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

            if (!isValid && !string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblEmailError.Text = "بريد إلكتروني غير صحيح";
            }
        }

        private void ValidatePasswordRealTime(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                txtPass.BackColor = normalColor;
                lblPasswordError.Visible = false;
                return;
            }

            bool isValid = ValidationHelper.IsStrongPassword(txtPass.Text);
            txtPass.BackColor = isValid ? validColor : invalidColor;
            lblPasswordError.Visible = !isValid;

            if (!isValid)
            {
                // عرض نقاط القوة
                UpdatePasswordStrength(txtPass.Text);
            }
            else
            {
                lblPasswordError.Text = "كلمة مرور قوية ✓";
                lblPasswordError.ForeColor = Color.Green;
            }
        }

        private void ValidateAgeRealTime(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAge.Text))
            {
                txtAge.BackColor = normalColor;
                lblAgeError.Visible = false;
                return;
            }

            if (int.TryParse(txtAge.Text, out int age))
            {
                bool isValid = ValidationHelper.IsValidAge(age);
                txtAge.BackColor = isValid ? validColor : invalidColor;
                lblAgeError.Visible = !isValid;

                if (!isValid)
                {
                    lblAgeError.Text = "العمر يجب أن يكون بين 18 و 70";
                }
            }
            else
            {
                txtAge.BackColor = invalidColor;
                lblAgeError.Visible = true;
                lblAgeError.Text = "يجب إدخال أرقام فقط";
            }
        }

        private void ValidateNameRealTime(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                txtFullName.BackColor = normalColor;
                lblNameError.Visible = false;
                return;
            }

            bool isValid = ValidationHelper.IsValidName(txtFullName.Text);
            txtFullName.BackColor = isValid ? validColor : invalidColor;
            lblNameError.Visible = !isValid;

            if (!isValid)
            {
                lblNameError.Text = "الاسم يجب أن يحتوي على أحرف فقط";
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

            //if (Regex.IsMatch(password, "[0-9]")) score++;
            //else message += "\n• رقم واحد (0-9)";

            //if (Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>]")) score++;
            //else message += "\n• حرف خاص واحد (!@#$%^&*)";

            //if (!Regex.IsMatch(password, @"^[a-zA-Z0-9!@#$%^&*(),.?\""{ }|<>]+$"))
            //{
            //    message += "\n• أحرف إنجليزية فقط";
            //}

            lblPasswordError.Text = message;
            lblPasswordError.ForeColor = GetPasswordStrengthColor(score);
        }

        private Color GetPasswordStrengthColor(int score)
        {
            switch (score)
            {
                case 5: return Color.Green;     // قوية
                case 4: return Color.Orange;    // متوسطة
                case 3: return Color.OrangeRed; // ضعيفة
                default: return Color.Red;      // ضعيفة جداً
            }
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام ومفاتيح التحكم فقط
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                ShowToolTip(txtPhone, "يُسمح بإدخال الأرقام فقط (مثال: 771234567)");
            }
        }



        private void txtSellerName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
            {
                e.Handled = true;
                ShowToolTip(txtSellerName, "اسم المستخدم لا يمكن أن يحتوي على مسافات");
            }
        }

        private void txtEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالحروف الإنجليزية والأرقام والرموز الشائعة في البريد
            if (!char.IsControl(e.KeyChar) &&
                !char.IsLetterOrDigit(e.KeyChar) &&
                e.KeyChar != '@' &&
                e.KeyChar != '.' &&
                e.KeyChar != '_' &&
                e.KeyChar != '-')
            {
                e.Handled = true;
                ShowToolTip(txtEmail, "يُسمح بالحروف الإنجليزية والأرقام فقط (@ . _ -)");
            }
        }

        private void ShowToolTip(Control control, string message)
        {
            ToolTip toolTip = new ToolTip();
            toolTip.Show(message, control, 0, -20, 2000);
        }

        #endregion
        // إضافة تنسيق تلقائي للهاتف
        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            // إذا كان المستخدم يكتب 05 في البداية، قم بإزالته
            if (txtPhone.Text.StartsWith("05") && txtPhone.Text.Length > 2)
            {
                txtPhone.Text = txtPhone.Text.Substring(2);
                txtPhone.SelectionStart = txtPhone.Text.Length;
            }

            // تنسيق الرقم: 771-234-567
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

        private void btnGeneratePassword_Click(object sender, EventArgs e)
        {
            string generatedPassword = GenerateStrongPassword();
            txtPass.Text = generatedPassword;
            txtPass.PasswordChar = '\0'; // إظهار كلمة المرور مؤقتاً
                                         // btnShowPassword.Text = "Hide";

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

            // تأكد من وجود حرف كبير واحد على الأقل
            password[0] = uppercase[random.Next(uppercase.Length)];

            // تأكد من وجود حرف صغير واحد على الأقل
            password[1] = lowercase[random.Next(lowercase.Length)];

            // تأكد من وجود رقم واحد على الأقل
            password[2] = numbers[random.Next(numbers.Length)];

            // تأكد من وجود رمز واحد على الأقل
            password[3] = symbols[random.Next(symbols.Length)];

            // باقي الأحرف عشوائية
            string allChars = uppercase + lowercase + numbers + symbols;
            for (int i = 4; i < 12; i++)
            {
                password[i] = allChars[random.Next(allChars.Length)];
            }

            // خلط الأحرف عشوائياً
            for (int i = 0; i < password.Length; i++)
            {
                int randomIndex = random.Next(password.Length);
                char temp = password[i];
                password[i] = password[randomIndex];
                password[randomIndex] = temp;
            }

            return new string(password);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
