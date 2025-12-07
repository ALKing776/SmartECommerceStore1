using SmartECommerceStore1.DAL;
using SmartECommerceStore1.Model;
using SmartECommerceStore1.Valid;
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
    public partial class AddProduct : Form
    {
        private ProductDAL _productDAL;
        private CategoryDAL _categoryDAL;
        private int _selectedProductId = 0;
        private bool _isEditMode = false;

        // ألوان للتحقق
        private Color validColor = Color.LightGreen;
        private Color invalidColor = Color.LightPink;
        private Color normalColor = Color.White;
        public AddProduct()
        {
            InitializeComponent();
            _productDAL = new ProductDAL();
            _categoryDAL = new CategoryDAL();
        }

        private void AddProduct_Load(object sender, EventArgs e)
        {
            InitializeForm();
            LoadCategories();
            LoadProducts();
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
            txtProdName.Focus();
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
            colId.Name = "ProdID";
            colId.HeaderText = "ID";
            colId.DataPropertyName = "ProdID";
            colId.Width = 50;
            colId.Visible = false; // إخفاء ID
            dataGridView1.Columns.Add(colId);

            // عمود اسم المنتج
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "ProdName";
            colName.HeaderText = "Product Name";
            colName.DataPropertyName = "ProdName";
            colName.Width = 150;
            dataGridView1.Columns.Add(colName);

            // عمود اسم القسم
            DataGridViewTextBoxColumn colCategory = new DataGridViewTextBoxColumn();
            colCategory.Name = "CategoryName";
            colCategory.HeaderText = "Category";
            colCategory.DataPropertyName = "CategoryName";
            colCategory.Width = 100;
            dataGridView1.Columns.Add(colCategory);

            // عمود السعر
            DataGridViewTextBoxColumn colPrice = new DataGridViewTextBoxColumn();
            colPrice.Name = "ProdPrice";
            colPrice.HeaderText = "Price";
            colPrice.DataPropertyName = "ProdPrice";
            colPrice.Width = 80;
            colPrice.DefaultCellStyle.Format = "C2";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns.Add(colPrice);

            // عمود الكمية
            DataGridViewTextBoxColumn colQty = new DataGridViewTextBoxColumn();
            colQty.Name = "ProdQty";
            colQty.HeaderText = "Quantity";
            colQty.DataPropertyName = "ProdQty";
            colQty.Width = 70;
            colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns.Add(colQty);

            // عمود الباركود
            DataGridViewTextBoxColumn colBarcode = new DataGridViewTextBoxColumn();
            colBarcode.Name = "Barcode";
            colBarcode.HeaderText = "Barcode";
            colBarcode.DataPropertyName = "Barcode";
            colBarcode.Width = 120;
            dataGridView1.Columns.Add(colBarcode);

            // عمود القيمة الإجمالية (محسوب)
            DataGridViewTextBoxColumn colTotalValue = new DataGridViewTextBoxColumn();
            colTotalValue.Name = "TotalValue";
            colTotalValue.HeaderText = "Total Value";
            colTotalValue.Width = 100;
            colTotalValue.DefaultCellStyle.Format = "C2";
            colTotalValue.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns.Add(colTotalValue);

            // عمود الوصف
            DataGridViewTextBoxColumn colDesc = new DataGridViewTextBoxColumn();
            colDesc.Name = "Description";
            colDesc.HeaderText = "Description";
            colDesc.DataPropertyName = "Description";
            colDesc.Width = 200;
            dataGridView1.Columns.Add(colDesc);
        }

        private void SetupToolTips()
        {
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(txtProdName, "أدخل اسم المنتج (2-200 حرف)");
            toolTip.SetToolTip(cmbCategory, "اختر قسم المنتج");
            toolTip.SetToolTip(txtPrice, "أدخل سعر المنتج (أكبر من 0)");
            toolTip.SetToolTip(txtQty, "أدخل الكمية المتاحة (0-100,000)");
            toolTip.SetToolTip(txtBarcode, "أدخل الباركود (اختياري) - EAN13, UPC-A, EAN-8");
            toolTip.SetToolTip(txtDescription, "أدخل وصف المنتج (اختياري - حتى 500 حرف)");
            toolTip.SetToolTip(btnAdd, "إضافة منتج جديد");
            toolTip.SetToolTip(btnUpdate, "تحديث المنتج المحدد");
            toolTip.SetToolTip(btnDelete, "حذف المنتج المحدد");
            toolTip.SetToolTip(btnClear, "مسح جميع الحقول");
            toolTip.SetToolTip(btnGenerateBarcode, "توليد باركود تلقائياً");
            //toolTip.SetToolTip(btnValidateAll, "التحقق من جميع الحقول");
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _categoryDAL.GetAllCategories();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CatID";

                // أيضاً للبحث
                cmbSearchCategory.DataSource = categories.ToList();
                cmbSearchCategory.DisplayMember = "CategoryName";
                cmbSearchCategory.ValueMember = "CatID";
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في تحميل الأقسام: {ex.Message}");
            }
        }

        private void LoadProducts()
        {
            try
            {
                var products = _productDAL.GetAllProducts();
                dataGridView1.DataSource = products;

                // حساب القيمة الإجمالية لكل منتج
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.DataBoundItem is Product product)
                    {
                        row.Cells["TotalValue"].Value = product.TotalValue;
                    }
                }

                // تحديث العداد والإحصائيات
                UpdateStatistics(products);

                if (products.Count == 0)
                {
                    ShowStatusMessage("لم يتم العثور على منتجات. أضف منتجك الأول.", Color.Orange);
                }
                else
                {
                    ClearStatusMessage();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في تحميل المنتجات: {ex.Message}");
            }
        }

        private void UpdateStatistics(List<Product> products)
        {
            // عدد المنتجات
            lblTotalProducts.Text = $"المنتجات: {products.Count}";

            // إجمالي قيمة المخزون
            decimal totalValue = 0;
            int lowStockCount = 0;

            foreach (var product in products)
            {
                totalValue += product.TotalValue;
                if (product.ProdQty <= 10) // مستوى إعادة الطلب
                    lowStockCount++;
            }

            lblInventoryValue.Text = $"قيمة المخزون: {totalValue:C}";
            lblLowStock.Text = $"منخفضة المخزون: {lowStockCount}";

            // تحذير إذا كان هناك منتجات منخفضة المخزون
            if (lowStockCount > 0)
            {
                lblLowStock.ForeColor = Color.Red;
                lblLowStock.Font = new Font(lblLowStock.Font, FontStyle.Bold);
            }
            else
            {
                lblLowStock.ForeColor = Color.Black;
                lblLowStock.Font = new Font(lblLowStock.Font, FontStyle.Regular);
            }
        }

        private void UpdateFormState()
        {
            if (_isEditMode)
            {
                lblMode.Text = $"وضع التحرير - المنتج رقم: {_selectedProductId}";
                lblMode.ForeColor = Color.Blue;
            }
            else
            {
                lblMode.Text = "وضع الإضافة - منتج جديد";
                lblMode.ForeColor = Color.Green;
            }
        }

        private void SetEditMode(bool isEdit)
        {
            _isEditMode = isEdit;

            btnAdd.Visible = !isEdit;
            btnUpdate.Visible = isEdit;
            btnDelete.Visible = isEdit;

            UpdateFormState();
        }

        private void ClearForm()
        {
            txtProdName.Clear();
            cmbCategory.SelectedIndex = -1;
            txtPrice.Clear();
            txtQty.Clear();
            txtBarcode.Clear();
            txtDescription.Clear();

            _selectedProductId = 0;
            SetEditMode(false);

            txtProdName.Focus();
        }

       

        private void AddRealTimeValidation()
        {
            txtProdName.TextChanged += ValidateProductNameRealTime;
            txtPrice.TextChanged += ValidatePriceRealTime;
            txtQty.TextChanged += ValidateQuantityRealTime;
            txtBarcode.TextChanged += ValidateBarcodeRealTime;
            txtDescription.TextChanged += ValidateDescriptionRealTime;
        }

        private void ValidateProductNameRealTime(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProdName.Text))
            {
                txtProdName.BackColor = normalColor;
                lblNameError.Visible = false;
                return;
            }

            bool isValid = ValidationProduct.IsValidProductName(txtProdName.Text);
            txtProdName.BackColor = isValid ? validColor : invalidColor;
            lblNameError.Visible = !isValid;

            if (!isValid)
            {
                lblNameError.Text = "اسم المنتج غير صحيح";
            }


        }

        private void ValidatePriceRealTime(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                txtPrice.BackColor = normalColor;
                lblPriceError.Visible = false;
                return;
            }

            if (decimal.TryParse(txtPrice.Text, out decimal price))
            {
                bool isValid = ValidationProduct.IsValidPrice(price);
                txtPrice.BackColor = isValid ? validColor : invalidColor;
                lblPriceError.Visible = !isValid;

                if (!isValid)
                {
                    lblPriceError.Text = "السعر يجب أن يكون بين 0 و 1,000,000";
                }
            }
            else
            {
                txtPrice.BackColor = invalidColor;
                lblPriceError.Visible = true;
                lblPriceError.Text = "يجب إدخال رقم عشري";
            }
        }

        private void ValidateQuantityRealTime(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQty.Text))
            {
                txtQty.BackColor = normalColor;
                lblQtyError.Visible = false;
                return;
            }

            if (int.TryParse(txtQty.Text, out int quantity))
            {
                bool isValid = ValidationProduct.IsValidQuantity(quantity);
                txtQty.BackColor = isValid ? validColor : invalidColor;
                lblQtyError.Visible = !isValid;

                if (!isValid)
                {
                    lblQtyError.Text = "الكمية يجب أن تكون بين 0 و 100,000";
                }
            }
            else
            {
                txtQty.BackColor = invalidColor;
                lblQtyError.Visible = true;
                lblQtyError.Text = "يجب إدخال أرقام فقط";
            }
        }

        private void ValidateBarcodeRealTime(object sender, EventArgs e)
        {
            //if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            //{
            //    txtBarcode.BackColor = normalColor;
            //    lblBarcodeError.Visible = false;
            //    return;
            //}

            //bool isValid = ValidationHelper.IsValidBarcode(txtBarcode.Text);
            //txtBarcode.BackColor = isValid ? validColor : invalidColor;
            //lblBarcodeError.Visible = !isValid;

            //if (!isValid)
            //{
            //    lblBarcodeError.Text = "باركود غير صحيح";
            //}
        }

        private void ValidateDescriptionRealTime(object sender, EventArgs e)
        {
            //if (string.IsNullOrWhiteSpace(txtDescription.Text))
            //{
            //    txtDescription.BackColor = normalColor;
            //    lblDescError.Visible = false;
            //    return;
            //}

            //bool isValid = ValidationProduct.IsValidDescription(txtDescription.Text);
            //txtDescription.BackColor = isValid ? validColor : invalidColor;
            //lblDescError.Visible = !isValid;

            //if (!isValid)
            //{
            //  //  lblDescError.Text = "الوصف طويل جداً (الحد 500 حرف)";
            //}
        }

       // #endregion
        #region أحداث التحقق عند الإدخال

        private bool ValidateInput()
        {
            bool allValid = true;
            string errorMessages = "";

            // التحقق من اسم المنتج
            if (string.IsNullOrWhiteSpace(txtProdName.Text))
            {
                errorMessages += "• الرجاء إدخال اسم المنتج\n";
                txtProdName.BackColor = invalidColor;
                allValid = false;
            }
            else if (!ValidationProduct.IsValidProductName(txtProdName.Text))
            {
                errorMessages += "• " + ValidationProduct.GetProductNameErrorMessage() + "\n";
                txtProdName.BackColor = invalidColor;
                allValid = false;
            }

            // التحقق من القسم
            if (cmbCategory.SelectedIndex < 0)
            {
                errorMessages += "• الرجاء اختيار قسم للمنتج\n";
                cmbCategory.BackColor = invalidColor;
                allValid = false;
            }
            else
            {
                cmbCategory.BackColor = validColor;
            }

            // التحقق من السعر
            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                errorMessages += "• الرجاء إدخال سعر المنتج\n";
                txtPrice.BackColor = invalidColor;
                allValid = false;
            }
            else if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                errorMessages += "• الرجاء إدخال سعر صحيح\n";
                txtPrice.BackColor = invalidColor;
                allValid = false;
            }
            else if (!ValidationProduct.IsValidPrice(price))
            {
                errorMessages += "• " + ValidationProduct.GetPriceErrorMessage() + "\n";
                txtPrice.BackColor = invalidColor;
                allValid = false;
            }

            // التحقق من الكمية
            if (string.IsNullOrWhiteSpace(txtQty.Text))
            {
                errorMessages += "• الرجاء إدخال كمية المنتج\n";
                txtQty.BackColor = invalidColor;
                allValid = false;
            }
            else if (!int.TryParse(txtQty.Text, out int quantity))
            {
                errorMessages += "• الرجاء إدخال كمية صحيحة\n";
                txtQty.BackColor = invalidColor;
                allValid = false;
            }
            else if (!ValidationProduct.IsValidQuantity(quantity))
            {
                errorMessages += "• " + ValidationProduct.GetQuantityErrorMessage() + "\n";
                txtQty.BackColor = invalidColor;
                allValid = false;
            }

            // التحقق من الباركود (إذا تم إدخاله)
            if (!string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                if (!ValidationProduct.IsValidBarcode(txtBarcode.Text))
                {
                    errorMessages += "• " + ValidationProduct.GetBarcodeErrorMessage() + "\n";
                    txtBarcode.BackColor = invalidColor;
                    allValid = false;
                }
            }

            // التحقق من الوصف (إذا تم إدخاله)
            if (!string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                if (!ValidationProduct.IsValidDescription(txtDescription.Text))
                {
                    errorMessages += "• " + ValidationProduct.GetDescriptionErrorMessage() + "\n";
                    txtDescription.BackColor = invalidColor;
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

                int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);

                // التحقق من عدم تكرار اسم المنتج في نفس القسم
                if (_productDAL.IsProductNameExists(txtProdName.Text.Trim(), categoryId))
                {
                    ShowErrorMessage($"اسم المنتج '{txtProdName.Text}' موجود مسبقاً في هذا القسم");
                    txtProdName.Focus();
                    txtProdName.SelectAll();
                    return;
                }

                // التحقق من عدم تكرار الباركود
                if (!string.IsNullOrWhiteSpace(txtBarcode.Text) &&
                    _productDAL.IsBarcodeExists(txtBarcode.Text.Trim()))
                {
                    ShowErrorMessage($"الباركود '{txtBarcode.Text}' موجود مسبقاً");
                    txtBarcode.Focus();
                    txtBarcode.SelectAll();
                    return;
                }

                // إنشاء كائن Product جديد
                Product newProduct = new Product
                {
                    ProdName = txtProdName.Text.Trim(),
                    ProdCatID = categoryId,
                    ProdPrice = decimal.Parse(txtPrice.Text),
                    ProdQty = int.Parse(txtQty.Text),
                    Barcode = txtBarcode.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    CreatedBy = UserSession.CurrentUser?.UserName ?? "System",
                    IsActive = true
                };

                // إضافة المنتج إلى قاعدة البيانات
                int newProductId = _productDAL.AddProduct(newProduct);

                if (newProductId > 0)
                {
                    ShowSuccessMessage($"تمت إضافة المنتج '{newProduct.ProdName}' بنجاح\nرقم المنتج: {newProductId}");
                    ClearForm();
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في إضافة المنتج: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedProductId == 0)
                {
                    ShowErrorMessage("الرجاء اختيار منتج للتحديث");
                    return;
                }

                if (!ValidateInput())
                    return;

                int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);

                // التحقق من عدم تكرار اسم المنتج (لغير هذا المنتج)
                if (_productDAL.IsProductNameExists(txtProdName.Text.Trim(), categoryId, _selectedProductId))
                {
                    ShowErrorMessage($"اسم المنتج '{txtProdName.Text}' موجود مسبقاً في هذا القسم");
                    txtProdName.Focus();
                    txtProdName.SelectAll();
                    return;
                }

                // التحقق من عدم تكرار الباركود (لغير هذا المنتج)
                if (!string.IsNullOrWhiteSpace(txtBarcode.Text) &&
                    _productDAL.IsBarcodeExists(txtBarcode.Text.Trim(), _selectedProductId))
                {
                    ShowErrorMessage($"الباركود '{txtBarcode.Text}' موجود مسبقاً");
                    txtBarcode.Focus();
                    txtBarcode.SelectAll();
                    return;
                }

                // إنشاء كائن Product للتحديث
                Product product = new Product
                {
                    ProdID = _selectedProductId,
                    ProdName = txtProdName.Text.Trim(),
                    ProdCatID = categoryId,
                    ProdPrice = decimal.Parse(txtPrice.Text),
                    ProdQty = int.Parse(txtQty.Text),
                    Barcode = txtBarcode.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                // تحديث المنتج
                bool success = _productDAL.UpdateProduct(product);

                if (success)
                {
                    ShowSuccessMessage($"تم تحديث المنتج '{product.ProdName}' بنجاح");
                    ClearForm();
                    LoadProducts();
                }
                else
                {
                    ShowErrorMessage("فشل في تحديث المنتج");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في تحديث المنتج: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            try
            {
                if (_selectedProductId == 0)
                {
                    ShowErrorMessage("الرجاء اختيار منتج للحذف");
                    return;
                }

                var product = _productDAL.GetProductById(_selectedProductId);
                if (product == null)
                {
                    ShowErrorMessage("المنتج غير موجود");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"هل أنت متأكد من حذف المنتج '{product.ProdName}'؟\n\n" +
                    "ملاحظة: لا يمكن حذف المنتجات المستخدمة في فواتير المبيعات.",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    bool success = _productDAL.DeleteProduct(_selectedProductId);

                    if (success)
                    {
                        ShowSuccessMessage($"تم حذف المنتج '{product.ProdName}' بنجاح");
                        ClearForm();
                        LoadProducts();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في حذف المنتج: {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SearchProducts();
        }

        private void SearchProducts()
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                int? categoryId = null;

                if (cmbSearchCategory.SelectedIndex >= 0)
                {
                    categoryId = Convert.ToInt32(cmbSearchCategory.SelectedValue);
                }

                var products = _productDAL.SearchProducts(searchText, categoryId);
                dataGridView1.DataSource = products;

                // حساب القيمة الإجمالية
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.DataBoundItem is Product product)
                    {
                        row.Cells["TotalValue"].Value = product.TotalValue;
                    }
                }

                // تحديث العداد
                lblSearchResults.Text = $"نتائج البحث: {products.Count} منتج";

                if (products.Count == 0)
                {
                    ShowStatusMessage("لم يتم العثور على منتجات تطابق البحث", Color.Orange);
                }
                else
                {
                    ClearStatusMessage();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في البحث: {ex.Message}");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbSearchCategory.SelectedIndex = -1;
            LoadProducts();
            lblSearchResults.Text = "جميع المنتجات";
        }
        #endregion

        #region أحداث إضافية

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // استخراج بيانات المنتج المحدد
                _selectedProductId = Convert.ToInt32(row.Cells["ProdID"].Value);
                txtProdName.Text = row.Cells["ProdName"].Value.ToString();

                // البحث عن القسم في ComboBox
                string categoryName = row.Cells["CategoryName"].Value?.ToString();
                foreach (var item in cmbCategory.Items)
                {
                    if (item is Category category && category.CategoryName == categoryName)
                    {
                        cmbCategory.SelectedValue = category.CatID;
                        break;
                    }
                }

                txtPrice.Text = row.Cells["ProdPrice"].Value.ToString();
                txtQty.Text = row.Cells["ProdQty"].Value.ToString();
                txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";

                SetEditMode(true);

                ShowStatusMessage($"تم اختيار المنتج: {txtProdName.Text}", Color.Blue);
            }
        }

        private void btnGenerateBarcode_Click(object sender, EventArgs e)
        {
            string barcode = ValidationProduct.GenerateBarcode();
            txtBarcode.Text = barcode;

            MessageBox.Show($"تم توليد باركود جديد:\n{barcode}\n\nتنسيق: EAN-13 (13 رقم)",
                "باركود مولج", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام والنقطة ومفاتيح التحكم
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // السماح بنقطة واحدة فقط
            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains('.'))
            {
                e.Handled = true;
            }
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام ومفاتيح التحكم فقط
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام ومفاتيح التحكم فقط
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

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

    }
}




