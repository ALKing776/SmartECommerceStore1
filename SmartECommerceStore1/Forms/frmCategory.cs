using SmartECommerceStore1.DAL;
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
    public partial class frmCategory : Form
    {
        private CategoryDAL _categoryDAL;
        private int _selectedCategoryId = 0;
        private string _currentUserName;

        public frmCategory()
        {
            InitializeComponent();
            _categoryDAL = new CategoryDAL();
            _currentUserName = UserSession.CurrentUser?.UserName ?? "System";
        }

        private void frmCategory_Load_1(object sender, EventArgs e)
        {
            InitializeForm();
            LoadCategories();
            UpdateFormState();
        }

        private void InitializeForm()
        {
            // إعداد الحالة الأولية للأزرار
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnClear.Enabled = true;

            // إخفاء labels
            lblCatID.Visible = false;
            lblStatus.Visible = false;

            // إعداد ألوان الأزرار
            btnAdd.BackColor = Color.FromArgb(40, 167, 69); // أخضر
            btnUpdate.BackColor = Color.FromArgb(0, 123, 255); // أزرق
            btnDelete.BackColor = Color.FromArgb(220, 53, 69); // أحمر
            btnClear.BackColor = Color.FromArgb(108, 117, 125); // رمادي

            // إعداد DataGridView
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            // إضافة أعمدة DataGridView
            ConfigureDataGridViewColumns();

            // إعداد ToolTips
            SetupToolTips();

            // تحديث العنوان
            this.Text = $"Categories Management - {_currentUserName}";
        }

        private void ConfigureDataGridViewColumns()
        {
            dataGridView1.Columns.Clear();

            // عمود ID (مخفي)
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "CatID";
            colId.HeaderText = "ID";
            colId.DataPropertyName = "CatID";
            colId.Visible = false;
            dataGridView1.Columns.Add(colId);

            // عمود اسم القسم
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "CategoryName";
            colName.HeaderText = "Category Name";
            colName.DataPropertyName = "CategoryName";
            colName.Width = 200;
            dataGridView1.Columns.Add(colName);

            // عمود الوصف
            DataGridViewTextBoxColumn colDesc = new DataGridViewTextBoxColumn();
            colDesc.Name = "CategoryDesc";
            colDesc.HeaderText = "Description";
            colDesc.DataPropertyName = "CategoryDesc";
            colDesc.Width = 300;
            dataGridView1.Columns.Add(colDesc);

            // عمود تاريخ الإنشاء
            DataGridViewTextBoxColumn colDate = new DataGridViewTextBoxColumn();
            colDate.Name = "CreatedDate";
            colDate.HeaderText = "Created Date";
            colDate.DataPropertyName = "CreatedDate";
            colDate.Width = 150;
            colDate.DefaultCellStyle.Format = "yyyy-MM-dd";
            dataGridView1.Columns.Add(colDate);

            // عمود المنشئ
            DataGridViewTextBoxColumn colCreator = new DataGridViewTextBoxColumn();
            colCreator.Name = "CreatedBy";
            colCreator.HeaderText = "Created By";
            colCreator.DataPropertyName = "CreatedBy";
            colCreator.Width = 100;
            dataGridView1.Columns.Add(colCreator);
        }

        private void SetupToolTips()
        {
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(btnAdd, "Add new category");
            toolTip.SetToolTip(btnUpdate, "Update selected category");
            toolTip.SetToolTip(btnDelete, "Delete selected category");
            toolTip.SetToolTip(btnClear, "Clear form fields");
            toolTip.SetToolTip(txtSearch, "Search categories by name or description");
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _categoryDAL.GetAllCategories();
                dataGridView1.DataSource = categories;

                // تحديث العداد
                lblTotalCount.Text = $"Total Categories: {categories.Count}";

                // إظهار رسالة إذا لم توجد أقسام
                if (categories.Count == 0)
                {
                    ShowStatusMessage("No categories found. Add your first category.", Color.Orange);
                }
                else
                {
                    ClearStatusMessage();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading categories: {ex.Message}");
            }
        }

        private void UpdateFormState()
        {
            bool hasSelection = _selectedCategoryId > 0;

            btnAdd.Enabled = !hasSelection;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;

            lblCatID.Visible = hasSelection;
            lblCatID.Text = hasSelection ? _selectedCategoryId.ToString() : "0";
        }

        private void ClearForm()
        {
            txtCatname.Clear();
            rtbCatDesc.Clear();
            _selectedCategoryId = 0;
            UpdateFormState();
            txtCatname.Focus();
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

        // حدث النقر على زر الإضافة
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            try
            {
                // التحقق من المدخلات
                if (string.IsNullOrWhiteSpace(txtCatname.Text))
                {
                    ShowErrorMessage("Please enter category name");
                    txtCatname.Focus();
                    return;
                }

                // التحقق من عدم تكرار اسم القسم
                if (_categoryDAL.IsCategoryNameExists(txtCatname.Text.Trim()))
                {
                    ShowErrorMessage($"Category '{txtCatname.Text}' already exists");
                    txtCatname.Focus();
                    txtCatname.SelectAll();
                    return;
                }

                // إنشاء كائن Category جديد
                Category newCategory = new Category
                {
                    CategoryName = txtCatname.Text.Trim(),
                    CategoryDesc = rtbCatDesc.Text.Trim(),
                    CreatedBy = _currentUserName,
                    IsActive = true
                };

                // إضافة القسم إلى قاعدة البيانات
                int newCategoryId = _categoryDAL.AddCategory(newCategory);

                if (newCategoryId > 0)
                {
                    ShowSuccessMessage($"Category '{newCategory.CategoryName}' added successfully with ID: {newCategoryId}");
                    ClearForm();
                    LoadCategories();
                }
                else
                {
                    ShowErrorMessage("Failed to add category");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error adding category: {ex.Message}");
            }
        }

        // حدث النقر على زر التحديث
        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (_selectedCategoryId == 0)
                {
                    ShowErrorMessage("Please select a category to update");
                    return;
                }

                // التحقق من المدخلات
                if (string.IsNullOrWhiteSpace(txtCatname.Text))
                {
                    ShowErrorMessage("Please enter category name");
                    txtCatname.Focus();
                    return;
                }

                // التحقق من عدم تكرار اسم القسم (لأقسام أخرى)
                if (_categoryDAL.IsCategoryNameExists(txtCatname.Text.Trim(), _selectedCategoryId))
                {
                    ShowErrorMessage($"Category name '{txtCatname.Text}' already exists for another category");
                    txtCatname.Focus();
                    txtCatname.SelectAll();
                    return;
                }

                // إنشاء كائن Category للتحديث
                Category category = new Category
                {
                    CatID = _selectedCategoryId,
                    CategoryName = txtCatname.Text.Trim(),
                    CategoryDesc = rtbCatDesc.Text.Trim()
                };

                // تحديث القسم في قاعدة البيانات
                bool success = _categoryDAL.UpdateCategory(category);

                if (success)
                {
                    ShowSuccessMessage($"Category '{category.CategoryName}' updated successfully");
                    ClearForm();
                    LoadCategories();
                }
                else
                {
                    ShowErrorMessage("Category not found or update failed");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error updating category: {ex.Message}");
            }
        }

        // حدث النقر على زر الحذف
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (_selectedCategoryId == 0)
                {
                    ShowErrorMessage("Please select a category to delete");
                    return;
                }

                // الحصول على معلومات القسم المحدد
                var category = _categoryDAL.GetCategoryById(_selectedCategoryId);
                if (category == null)
                {
                    ShowErrorMessage("Category not found");
                    return;
                }

                // تأكيد الحذف
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete category '{category.CategoryName}'?\n\n" +
                    "Note: Categories can only be deleted if they are not used in any products.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // حذف القسم
                    bool success = _categoryDAL.DeleteCategory(_selectedCategoryId);

                    if (success)
                    {
                        ShowSuccessMessage($"Category '{category.CategoryName}' deleted successfully");
                        ClearForm();
                        LoadCategories();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error deleting category: {ex.Message}");
            }
        }

        // حدث النقر على زر المسح
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            ClearStatusMessage();
        }

        // حدث النقر على صف في DataGridView
        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // استخراج بيانات القسم المحدد
                _selectedCategoryId = Convert.ToInt32(row.Cells["CatID"].Value);
                txtCatname.Text = row.Cells["CategoryName"].Value.ToString();
                rtbCatDesc.Text = row.Cells["CategoryDesc"].Value != null ?
                                 row.Cells["CategoryDesc"].Value.ToString() : string.Empty;

                // تحديث حالة النموذج
                UpdateFormState();

                // إظهار رسالة حالة
                ShowStatusMessage($"Selected category: {txtCatname.Text}", Color.Blue);
            }
        }

        // حدث البحث
        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadCategories();
            }
            else
            {
                SearchCategories();
            }
        }

        private void SearchCategories()
        {
            try
            {
                var categories = _categoryDAL.SearchCategories(txtSearch.Text.Trim());
                dataGridView1.DataSource = categories;

                // تحديث العداد
                lblTotalCount.Text = $"Found: {categories.Count} categories";

                // إظهار رسالة إذا لم توجد نتائج
                if (categories.Count == 0)
                {
                    ShowStatusMessage($"No categories found for '{txtSearch.Text}'", Color.Orange);
                }
                else
                {
                    ClearStatusMessage();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error searching categories: {ex.Message}");
            }
        }

        // حدث مزدوج النقر على صف في DataGridView
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // عند النقر المزدوج، نقوم بنفس عمل النقر العادي
                dataGridView1_CellClick_1(sender, e);
            }
        }

        // حدث تغيير نص اسم القسم
        private void txtCatname_TextChanged(object sender, EventArgs e)
        {
            // يمكنك إضافة تحقق فوري هنا إذا أردت
        }

        // حدث الضغط على مفتاح في حقل البحث
        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchCategories();
                e.Handled = true;
            }
        }

        // حدث النقر على زر البحث

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            SearchCategories();
        }

        // حدث النقر على زر إعادة التحميل

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCategories();
        }

      

        
    }
}
