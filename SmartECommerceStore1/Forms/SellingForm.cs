using Microsoft.Data.SqlClient;
using SmartECommerceStore1.DAL;
using SmartECommerceStore1.Model;
using SmartECommerceStore1.Valid;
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
    public partial class SellingForm : Form
    {
        private ProductDAL _productDAL;
        private CategoryDAL _categoryDAL;
        private BillDAL _billDAL;
        private List<BillDetail> _cartItems;
        private decimal _grandTotal;
        private string _currentBillNumber;

        // مجلد تخزين الفواتير
        private string _invoicesFolder = @"D:\Smart_Invoices";



        public SellingForm()
        {
            InitializeComponent();
            _productDAL = new ProductDAL();
            _categoryDAL = new CategoryDAL();
            _billDAL = new BillDAL();
            _cartItems = new List<BillDetail>();
            _grandTotal = 0;


        }

        private void SellingForm_Load(object sender, EventArgs e)
        {
            InitializeForm();
            LoadCategories();
            GenerateBillNumber();
            UpdateCartDisplay();
        }

        private void InitializeForm()
        {
            // إعداد الحقول
            txtBillNo.ReadOnly = true;
            txtBillNo.BackColor = Color.LightYellow;

            lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            // إعداد DataGridViews
            ConfigureDataGridViews();

            // إعداد ألوان الأزرار
            btnAddOrder.BackColor = Color.FromArgb(40, 167, 69); // أخضر
            btnClearCart.BackColor = Color.FromArgb(255, 193, 7); // أصفر
            btnCreateBill.BackColor = Color.FromArgb(0, 123, 255); // أزرق
            btnExportPDF.BackColor = Color.FromArgb(111, 66, 193); // بنفسجي
            btnSearch.BackColor = Color.FromArgb(108, 117, 125); // رمادي

            // تعيين التركيز
            cmbCategory.Focus();

            // إنشاء مجلد الفواتير إذا لم يكن موجوداً
            if (!Directory.Exists(_invoicesFolder))
                Directory.CreateDirectory(_invoicesFolder);
        }

        private void ConfigureDataGridViews()
        {
            // DataGridView للمنتجات
            dataGridView_Products.AutoGenerateColumns = false;
            dataGridView_Products.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView_Products.MultiSelect = false;
            dataGridView_Products.AllowUserToAddRows = false;
            dataGridView_Products.AllowUserToDeleteRows = false;

            // أعمدة منتجات البحث
            AddProductGridColumns();

            // DataGridView للسلة
            dataGridView_Cart.AutoGenerateColumns = false;
            dataGridView_Cart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView_Cart.AllowUserToAddRows = false;
            dataGridView_Cart.AllowUserToDeleteRows = false;

            // أعمدة السلة
            AddCartGridColumns();
        }

        private void AddProductGridColumns()
        {
            dataGridView_Products.Columns.Clear();

            // عمود ID
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "ProdID";
            colId.HeaderText = "ID";
            colId.DataPropertyName = "ProdID";
            colId.Width = 50;
            dataGridView_Products.Columns.Add(colId);

            // عمود اسم المنتج
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "ProdName";
            colName.HeaderText = "Product";
            colName.DataPropertyName = "ProdName";
            colName.Width = 150;
            dataGridView_Products.Columns.Add(colName);

            // عمود السعر
            DataGridViewTextBoxColumn colPrice = new DataGridViewTextBoxColumn();
            colPrice.Name = "ProdPrice";
            colPrice.HeaderText = "Price";
            colPrice.DataPropertyName = "ProdPrice";
            colPrice.Width = 80;
            colPrice.DefaultCellStyle.Format = "C2";
            dataGridView_Products.Columns.Add(colPrice);

            // عمود الكمية المتاحة
            DataGridViewTextBoxColumn colQty = new DataGridViewTextBoxColumn();
            colQty.Name = "ProdQty";
            colQty.HeaderText = "Available";
            colQty.DataPropertyName = "ProdQty";
            colQty.Width = 70;
            dataGridView_Products.Columns.Add(colQty);
        }

        private void AddCartGridColumns()
        {
            dataGridView_Cart.Columns.Clear();

            // عمود اسم المنتج
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "ProductName";
            colName.HeaderText = "Product";
            colName.Width = 150;
            dataGridView_Cart.Columns.Add(colName);

            // عمود السعر
            DataGridViewTextBoxColumn colPrice = new DataGridViewTextBoxColumn();
            colPrice.Name = "UnitPrice";
            colPrice.HeaderText = "Price";
            colPrice.Width = 80;
            colPrice.DefaultCellStyle.Format = "C2";
            dataGridView_Cart.Columns.Add(colPrice);

            // عمود الكمية
            DataGridViewTextBoxColumn colQty = new DataGridViewTextBoxColumn();
            colQty.Name = "Quantity";
            colQty.HeaderText = "Qty";
            colQty.Width = 60;
            dataGridView_Cart.Columns.Add(colQty);

            // عمود الإجمالي
            DataGridViewTextBoxColumn colTotal = new DataGridViewTextBoxColumn();
            colTotal.Name = "TotalPrice";
            colTotal.HeaderText = "Total";
            colTotal.Width = 90;
            colTotal.DefaultCellStyle.Format = "C2";
            dataGridView_Cart.Columns.Add(colTotal);
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _categoryDAL.GetAllCategories();
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CatID";
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في تحميل الأقسام: {ex.Message}");
            }
        }

        private void GenerateBillNumber()
        {
            _currentBillNumber = _billDAL.GenerateBillNumber();
            txtBillNo.Text = _currentBillNumber;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchProducts();
        }

        private void SearchProducts()
        {
            try
            {
                if (cmbCategory.SelectedIndex < 0)
                {
                    ShowErrorMessage("الرجاء اختيار قسم أولاً");
                    return;
                }

                int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);
                var products = _productDAL.GetProductsByCategory(categoryId);
                dataGridView_Products.DataSource = products;

                lblSearchResults.Text = $"عدد المنتجات: {products.Count}";
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في البحث: {ex.Message}");
            }
        }

        private void dataGridView_Products_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView_Products.Rows.Count)
            {
                DataGridViewRow row = dataGridView_Products.Rows[e.RowIndex];

                txtProdID.Text = row.Cells["ProdID"].Value.ToString();
                txtProductName.Text = row.Cells["ProdName"].Value.ToString();
                txtPrice.Text = row.Cells["ProdPrice"].Value.ToString();

                // عرض الكمية المتاحة
                int availableQty = Convert.ToInt32(row.Cells["ProdQty"].Value);
                lblAvailableQty.Text = $"المتاحة: {availableQty}";

                txtQty.Clear();
                txtQty.Focus();
            }
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من المدخلات
                if (string.IsNullOrWhiteSpace(txtProdID.Text))
                {
                    ShowErrorMessage("الرجاء اختيار منتج من القائمة");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtQty.Text))
                {
                    ShowErrorMessage("الرجاء إدخال الكمية");
                    txtQty.Focus();
                    return;
                }

                if (!int.TryParse(txtQty.Text, out int quantity) || quantity <= 0)
                {
                    ShowErrorMessage("الرجاء إدخال كمية صحيحة أكبر من صفر");
                    txtQty.Focus();
                    txtQty.SelectAll();
                    return;
                }

                // الحصول على المنتج المحدد
                int productId = Convert.ToInt32(txtProdID.Text);
                var product = _productDAL.GetProductById(productId);

                if (product == null)
                {
                    ShowErrorMessage("المنتج غير موجود");
                    return;
                }

                // التحقق من توفر الكمية
                if (quantity > product.ProdQty)
                {
                    ShowErrorMessage($"الكمية المتاحة: {product.ProdQty} فقط");
                    txtQty.Focus();
                    txtQty.SelectAll();
                    return;
                }

                // التحقق من أن المنتج غير مكرر في السلة
                foreach (var item in _cartItems)
                {
                    if (item.ProdID == productId)
                    {
                        // تحديث الكمية بدلاً من الإضافة
                        item.Quantity += quantity;
                        item.TotalPrice = item.UnitPrice * item.Quantity;
                        UpdateCartDisplay();
                        ClearProductSelection();
                        return;
                    }
                }

                // إضافة المنتج للسلة
                BillDetail newItem = new BillDetail
                {
                    ProdID = productId,
                    ProductName = product.ProdName,
                    Quantity = quantity,
                    UnitPrice = product.ProdPrice,
                    TotalPrice = product.ProdPrice * quantity,
                    Discount = 0
                };

                _cartItems.Add(newItem);
                UpdateCartDisplay();
                ClearProductSelection();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في إضافة المنتج: {ex.Message}");
            }
        }


        private void UpdateCartDisplay()
        {
            // تحديث DataGridView
            dataGridView_Cart.DataSource = null;
            dataGridView_Cart.DataSource = _cartItems;

            // حساب الإجمالي
            _grandTotal = 0;
            foreach (var item in _cartItems)
            {
                _grandTotal += item.TotalPrice;
            }

            // تطبيق الخصم إذا كان موجوداً
            if (!string.IsNullOrWhiteSpace(txtDiscount.Text) && decimal.TryParse(txtDiscount.Text, out decimal discount))
            {
                if (discount > 0 && discount <= _grandTotal)
                {
                    _grandTotal -= discount;
                }
            }

            lblGrandTotal.Text = $"الإجمالي: {_grandTotal:C}";
            lblItemsCount.Text = $"عدد الأصناف: {_cartItems.Count}";
        }

        private void ClearProductSelection()
        {
            txtProdID.Clear();
            txtProductName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            lblAvailableQty.Text = "المتاحة: 0";
            cmbCategory.Focus();
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {

            if (_cartItems.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "هل تريد مسح جميع المنتجات من السلة؟",
                    "تأكيد المسح",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _cartItems.Clear();
                    UpdateCartDisplay();
                    ClearProductSelection();
                }
            }
        }

        private void dataGridView_Cart_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.RowIndex < dataGridView_Cart.Rows.Count && e.ColumnIndex >= 0)
            {
                string columnName = dataGridView_Cart.Columns[e.ColumnIndex].Name;

                if (columnName == "Quantity" || columnName == "UnitPrice")
                {
                    // السماح بتعديل الكمية أو السعر بالنقر المزدوج
                    DataGridViewCell cell = dataGridView_Cart.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    dataGridView_Cart.BeginEdit(true);
                }
            }
        }

        private void dataGridView_Cart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.RowIndex < _cartItems.Count)
            {
                string columnName = dataGridView_Cart.Columns[e.ColumnIndex].Name;
                DataGridViewCell cell = dataGridView_Cart.Rows[e.RowIndex].Cells[e.ColumnIndex];

                if (columnName == "Quantity")
                {
                    if (int.TryParse(cell.Value?.ToString(), out int newQty) && newQty > 0)
                    {
                        _cartItems[e.RowIndex].Quantity = newQty;
                        _cartItems[e.RowIndex].TotalPrice = _cartItems[e.RowIndex].UnitPrice * newQty;
                        UpdateCartDisplay();
                    }
                    else
                    {
                        ShowErrorMessage("الرجاء إدخال كمية صحيحة");
                        cell.Value = _cartItems[e.RowIndex].Quantity;
                    }
                }
                else if (columnName == "UnitPrice")
                {
                    if (decimal.TryParse(cell.Value?.ToString(), out decimal newPrice) && newPrice > 0)
                    {
                        _cartItems[e.RowIndex].UnitPrice = newPrice;
                        _cartItems[e.RowIndex].TotalPrice = newPrice * _cartItems[e.RowIndex].Quantity;
                        UpdateCartDisplay();
                    }
                    else
                    {
                        ShowErrorMessage("الرجاء إدخال سعر صحيح");
                        cell.Value = _cartItems[e.RowIndex].UnitPrice;
                    }
                }
            }
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                if (decimal.TryParse(txtDiscount.Text, out decimal discount))
                {
                    decimal cartTotal = 0;
                    foreach (var item in _cartItems)
                    {
                        cartTotal += item.TotalPrice;
                    }

                    if (discount > 0 && discount <= cartTotal)
                    {
                        _grandTotal = cartTotal - discount;
                        lblGrandTotal.Text = $"الإجمالي بعد الخصم: {_grandTotal:C}";
                        lblGrandTotal.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblGrandTotal.Text = $"الإجمالي: {cartTotal:C}";
                        lblGrandTotal.ForeColor = Color.Black;
                    }
                }
            }
            else
            {
                UpdateCartDisplay();
            }
        }

        private void btnCreateBill_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من وجود منتجات في السلة
                if (_cartItems.Count == 0)
                {
                    ShowErrorMessage("السلة فارغة. أضف منتجات أولاً");
                    return;
                }

                // إنشاء كائن الفاتورة
                Bill newBill = new Bill
                {
                    Bill_ID = _currentBillNumber,
                    SellerID = UserSession.CurrentUser?.SellerID ?? 0,
                    SellDate = DateTime.Now,
                    CustomerName = txtCustomerName.Text.Trim(),
                    CustomerPhone = txtCustomerPhone.Text.Trim(),
                    TotalAmount = CalculateCartTotal(),
                    Discount = string.IsNullOrWhiteSpace(txtDiscount.Text) ? 0 : decimal.Parse(txtDiscount.Text),
                    NetAmount = _grandTotal,
                    PaymentMethod = cmbPaymentMethod.SelectedItem?.ToString() ?? "نقدي",
                    PaymentStatus = "Paid",
                    Notes = txtNotes.Text.Trim(),
                    BillDetails = new List<BillDetail>(_cartItems)
                };

                // التحقق من صحة البيانات
                if (newBill.SellerID == 0)
                {
                    ShowErrorMessage("يجب تسجيل الدخول كبائع لإنشاء فاتورة");
                    return;
                }

                // حفظ الفاتورة في قاعدة البيانات
                string billId = _billDAL.CreateBill(newBill);

                if (!string.IsNullOrEmpty(billId))
                {
                    ShowSuccessMessage($"تم إنشاء الفاتورة رقم {billId} بنجاح");

                    // تصدير الفاتورة إلى PDF تلقائياً
                    ExportCurrentBillToPDF();

                    // إعادة تعيين النموذج
                    ResetForm();
                }
                else
                {
                    ShowErrorMessage("فشل في إنشاء الفاتورة");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في إنشاء الفاتورة: {ex.Message}");
            }
        }


        private decimal CalculateCartTotal()
        {
            decimal total = 0;
            foreach (var item in _cartItems)
            {
                total += item.TotalPrice;
            }
            return total;
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {

            try
            {
                // تصدير الفاتورة الحالية إذا كانت موجودة
                if (string.IsNullOrWhiteSpace(txtBillNo.Text) || txtBillNo.Text == _currentBillNumber)
                {
                    // تصدير السلة الحالية كفاتورة مؤقتة
                    ExportCurrentCartToPDF();
                }
                else
                {
                    // تصدير فاتورة سابقة
                    ExportExistingBillToPDF(txtBillNo.Text);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في التصدير: {ex.Message}");
            }
        }


        private void ExportCurrentCartToPDF()
        {
            try
            {
                if (_cartItems.Count == 0)
                {
                    ShowErrorMessage("لا توجد منتجات في السلة للتصدير");
                    return;
                }

                // إنشاء فاتورة مؤقتة للتصدير
                Bill tempBill = new Bill
                {
                    Bill_ID = _currentBillNumber,
                    SellerID = UserSession.CurrentUser?.SellerID ?? 0,
                    SellerName = UserSession.CurrentUser?.FullName ?? "غير معروف",
                    SellDate = DateTime.Now,
                    CustomerName = txtCustomerName.Text.Trim(),
                    CustomerPhone = txtCustomerPhone.Text.Trim(),
                    TotalAmount = CalculateCartTotal(),
                    Discount = string.IsNullOrWhiteSpace(txtDiscount.Text) ? 0 : decimal.Parse(txtDiscount.Text),
                    NetAmount = _grandTotal,
                    PaymentMethod = cmbPaymentMethod.SelectedItem?.ToString() ?? "نقدي",
                    PaymentStatus = "Paid",
                    Notes = txtNotes.Text.Trim(),
                    BillDetails = new List<BillDetail>(_cartItems)
                };

                // تصدير إلى PDF
                string filePath = PDFExporter.ExportBillToPDF(tempBill, _invoicesFolder);

                ShowSuccessMessage($"تم تصدير الفاتورة إلى:\n{filePath}", true);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في تصدير الفاتورة: {ex.Message}");
            }
        }

        private void ExportCurrentBillToPDF()
        {
            try
            {
                // الحصول على الفاتورة من قاعدة البيانات
                var bill = _billDAL.GetBillWithDetails(_currentBillNumber);

                if (bill != null)
                {
                    string filePath = PDFExporter.ExportBillToPDF(bill, _invoicesFolder);

                    DisplaySuccessMessage($"تم حفظ الفاتورة في:\n{filePath}", true);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في تصدير الفاتورة: {ex.Message}");
            }
        }

        private void ExportExistingBillToPDF(string billNumber)
        {
            try
            {
                var bill = _billDAL.GetBillWithDetails(billNumber);

                if (bill != null)
                {
                    string filePath = PDFExporter.ExportBillToPDF(bill, _invoicesFolder);

                    DisplaySuccessMessage($"تم تصدير الفاتورة إلى:\n{filePath}", true);
                }
                else
                {
                    ShowErrorMessage("الفاتورة غير موجودة");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في تصدير الفاتورة: {ex.Message}");
            }
        }

        private void ShowSuccessMessage(string message, bool askToOpen = false)
        {
            if (askToOpen)
            {
                DialogResult result = MessageBox.Show(message + "\n\nهل تريد فتح مجلد الفواتير؟",
                    "نجاح", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    // فتح مجلد الفواتير
                    System.Diagnostics.Process.Start("explorer.exe", _invoicesFolder);
                }
            }
            else
            {
                MessageBox.Show(message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ResetForm()
        {
            // إعادة تعيين كل شيء
            _cartItems.Clear();
            UpdateCartDisplay();
            ClearProductSelection();

            txtCustomerName.Clear();
            txtCustomerPhone.Clear();
            txtDiscount.Clear();
            txtNotes.Clear();
            cmbPaymentMethod.SelectedIndex = 0;

            GenerateBillNumber();

            cmbCategory.Focus();
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // استبدل الدالة المكررة بهذا:
        private void DisplaySuccessMessage(string message, bool askToOpen = false)
        {
            if (askToOpen)
            {
                DialogResult result = MessageBox.Show(message + "\n\nOpen invoices folder?",
                    "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start("explorer.exe", _invoicesFolder);
                }
            }
            else
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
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

        private void btnOpenInvoicesFolder_Click(object sender, EventArgs e)
        {
            try
            {
                if (Directory.Exists(_invoicesFolder))
                {
                    System.Diagnostics.Process.Start("explorer.exe", _invoicesFolder);
                }
                else
                {
                    ShowErrorMessage("مجلد الفواتير غير موجود");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطأ في فتح المجلد: {ex.Message}");
            }
        }
    }
}
    

