namespace SmartECommerceStore1.Forms
{
    partial class SellingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblDate = new Label();
            lblSearchResults = new Label();
            btnSearch = new Button();
            cmbCategory = new ComboBox();
            label1 = new Label();
            panel2 = new Panel();
            btnAddOrder = new Button();
            lblAvailableQty = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtQty = new TextBox();
            txtPrice = new TextBox();
            txtProductName = new TextBox();
            txtProdID = new TextBox();
            dataGridView_Products = new DataGridView();
            panel3 = new Panel();
            lblGrandTotal = new Label();
            lblItemsCount = new Label();
            btnClearCart = new Button();
            dataGridView_Cart = new DataGridView();
            panel4 = new Panel();
            btnOpenInvoicesFolder = new Button();
            btnExportPDF = new Button();
            btnCreateBill = new Button();
            txtNotes = new TextBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            cmbPaymentMethod = new ComboBox();
            txtDiscount = new TextBox();
            txtCustomerPhone = new TextBox();
            txtCustomerName = new TextBox();
            txtBillNo = new TextBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_Products).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_Cart).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonShadow;
            panel1.Controls.Add(lblDate);
            panel1.Controls.Add(lblSearchResults);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(cmbCategory);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(984, 71);
            panel1.TabIndex = 0;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(773, 42);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(17, 15);
            lblDate.TabIndex = 4;
            lblDate.Text = "--";
            // 
            // lblSearchResults
            // 
            lblSearchResults.AutoSize = true;
            lblSearchResults.Location = new Point(708, 39);
            lblSearchResults.Name = "lblSearchResults";
            lblSearchResults.Size = new Size(12, 15);
            lblSearchResults.TabIndex = 3;
            lblSearchResults.Text = "-";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(248, 44);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "بحث";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(35, 44);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(121, 23);
            cmbCategory.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(388, 19);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 0;
            label1.Text = "واجهه المبيعات";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(btnAddOrder);
            panel2.Controls.Add(lblAvailableQty);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtQty);
            panel2.Controls.Add(txtPrice);
            panel2.Controls.Add(txtProductName);
            panel2.Controls.Add(txtProdID);
            panel2.Controls.Add(dataGridView_Products);
            panel2.Location = new Point(12, 77);
            panel2.Name = "panel2";
            panel2.Size = new Size(972, 167);
            panel2.TabIndex = 1;
            // 
            // btnAddOrder
            // 
            btnAddOrder.Location = new Point(760, 115);
            btnAddOrder.Name = "btnAddOrder";
            btnAddOrder.Size = new Size(75, 23);
            btnAddOrder.TabIndex = 10;
            btnAddOrder.Text = "اضافة";
            btnAddOrder.UseVisualStyleBackColor = true;
            btnAddOrder.Click += btnAddOrder_Click;
            // 
            // lblAvailableQty
            // 
            lblAvailableQty.AutoSize = true;
            lblAvailableQty.Location = new Point(784, 29);
            lblAvailableQty.Name = "lblAvailableQty";
            lblAvailableQty.Size = new Size(17, 15);
            lblAvailableQty.TabIndex = 9;
            lblAvailableQty.Text = "--";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(506, 115);
            label5.Name = "label5";
            label5.Size = new Size(37, 15);
            label5.TabIndex = 8;
            label5.Text = "الكمية";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(506, 80);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 7;
            label4.Text = "السعر";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(502, 51);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 6;
            label3.Text = "الاسم";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(499, 18);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 5;
            label2.Text = "رقم المننتج";
            // 
            // txtQty
            // 
            txtQty.Location = new Point(588, 106);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(100, 23);
            txtQty.TabIndex = 4;
            txtQty.KeyPress += txtQty_KeyPress;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(588, 77);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(100, 23);
            txtPrice.TabIndex = 3;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(588, 48);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(100, 23);
            txtProductName.TabIndex = 2;
            // 
            // txtProdID
            // 
            txtProdID.Location = new Point(588, 19);
            txtProdID.Name = "txtProdID";
            txtProdID.Size = new Size(100, 23);
            txtProdID.TabIndex = 1;
            // 
            // dataGridView_Products
            // 
            dataGridView_Products.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_Products.Location = new Point(15, 3);
            dataGridView_Products.Name = "dataGridView_Products";
            dataGridView_Products.Size = new Size(455, 150);
            dataGridView_Products.TabIndex = 0;
            dataGridView_Products.CellClick += dataGridView_Products_CellClick;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lblGrandTotal);
            panel3.Controls.Add(lblItemsCount);
            panel3.Controls.Add(btnClearCart);
            panel3.Controls.Add(dataGridView_Cart);
            panel3.Location = new Point(12, 250);
            panel3.Name = "panel3";
            panel3.Size = new Size(972, 163);
            panel3.TabIndex = 2;
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Location = new Point(683, 103);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(17, 15);
            lblGrandTotal.TabIndex = 3;
            lblGrandTotal.Text = "--";
            // 
            // lblItemsCount
            // 
            lblItemsCount.AutoSize = true;
            lblItemsCount.Location = new Point(680, 44);
            lblItemsCount.Name = "lblItemsCount";
            lblItemsCount.Size = new Size(17, 15);
            lblItemsCount.TabIndex = 2;
            lblItemsCount.Text = "--";
            // 
            // btnClearCart
            // 
            btnClearCart.Location = new Point(493, 23);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(75, 23);
            btnClearCart.TabIndex = 1;
            btnClearCart.Text = "تفريغ السلة";
            btnClearCart.UseVisualStyleBackColor = true;
            btnClearCart.Click += btnClearCart_Click;
            // 
            // dataGridView_Cart
            // 
            dataGridView_Cart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_Cart.Location = new Point(15, 15);
            dataGridView_Cart.Name = "dataGridView_Cart";
            dataGridView_Cart.Size = new Size(455, 132);
            dataGridView_Cart.TabIndex = 0;
            dataGridView_Cart.CellClick += dataGridView_Cart_CellClick;
            dataGridView_Cart.CellEndEdit += dataGridView_Cart_CellEndEdit;
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(btnOpenInvoicesFolder);
            panel4.Controls.Add(btnExportPDF);
            panel4.Controls.Add(btnCreateBill);
            panel4.Controls.Add(txtNotes);
            panel4.Controls.Add(label11);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(label9);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label6);
            panel4.Controls.Add(cmbPaymentMethod);
            panel4.Controls.Add(txtDiscount);
            panel4.Controls.Add(txtCustomerPhone);
            panel4.Controls.Add(txtCustomerName);
            panel4.Controls.Add(txtBillNo);
            panel4.Location = new Point(12, 419);
            panel4.Name = "panel4";
            panel4.Size = new Size(972, 238);
            panel4.TabIndex = 3;
            // 
            // btnOpenInvoicesFolder
            // 
            btnOpenInvoicesFolder.Location = new Point(91, 184);
            btnOpenInvoicesFolder.Name = "btnOpenInvoicesFolder";
            btnOpenInvoicesFolder.Size = new Size(75, 23);
            btnOpenInvoicesFolder.TabIndex = 14;
            btnOpenInvoicesFolder.Text = "فتح مجلد الفواتير";
            btnOpenInvoicesFolder.UseVisualStyleBackColor = true;
            btnOpenInvoicesFolder.Click += btnOpenInvoicesFolder_Click;
            // 
            // btnExportPDF
            // 
            btnExportPDF.Location = new Point(223, 183);
            btnExportPDF.Name = "btnExportPDF";
            btnExportPDF.Size = new Size(111, 23);
            btnExportPDF.TabIndex = 13;
            btnExportPDF.Text = "تصدير الفاتورة";
            btnExportPDF.UseVisualStyleBackColor = true;
            btnExportPDF.Click += btnExportPDF_Click;
            // 
            // btnCreateBill
            // 
            btnCreateBill.Location = new Point(386, 206);
            btnCreateBill.Name = "btnCreateBill";
            btnCreateBill.Size = new Size(120, 23);
            btnCreateBill.TabIndex = 12;
            btnCreateBill.Text = "أنشاء الفاتورة";
            btnCreateBill.UseVisualStyleBackColor = true;
            btnCreateBill.Click += btnCreateBill_Click;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(282, 78);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(100, 23);
            txtNotes.TabIndex = 11;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(282, 60);
            label11.Name = "label11";
            label11.Size = new Size(54, 15);
            label11.TabIndex = 10;
            label11.Text = "ملاحضات";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(298, 8);
            label10.Name = "label10";
            label10.Size = new Size(68, 15);
            label10.TabIndex = 9;
            label10.Text = "طريقة الدفع";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(150, 65);
            label9.Name = "label9";
            label9.Size = new Size(40, 15);
            label9.TabIndex = 8;
            label9.Text = "الخصم";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(165, 8);
            label8.Name = "label8";
            label8.Size = new Size(70, 15);
            label8.TabIndex = 7;
            label8.Text = "هاتف العميل";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 65);
            label7.Name = "label7";
            label7.Size = new Size(73, 15);
            label7.TabIndex = 6;
            label7.Text = "اسسم العميل";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 8);
            label6.Name = "label6";
            label6.Size = new Size(63, 15);
            label6.TabIndex = 5;
            label6.Text = "رقم الفاتورة";
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Location = new Point(298, 26);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(121, 23);
            cmbPaymentMethod.TabIndex = 4;
            // 
            // txtDiscount
            // 
            txtDiscount.Location = new Point(150, 83);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(100, 23);
            txtDiscount.TabIndex = 3;
            txtDiscount.TextChanged += txtDiscount_TextChanged;
            txtDiscount.KeyPress += txtDiscount_KeyPress;
            // 
            // txtCustomerPhone
            // 
            txtCustomerPhone.Location = new Point(150, 26);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.Size = new Size(100, 23);
            txtCustomerPhone.TabIndex = 2;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(22, 83);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(100, 23);
            txtCustomerName.TabIndex = 1;
            // 
            // txtBillNo
            // 
            txtBillNo.Location = new Point(22, 26);
            txtBillNo.Name = "txtBillNo";
            txtBillNo.Size = new Size(100, 23);
            txtBillNo.TabIndex = 0;
            // 
            // SellingForm
            // 
            ClientSize = new Size(984, 661);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SellingForm";
            Text = " نقطة البيع";
            Load += SellingForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_Products).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_Cart).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);

        }
        private Panel panel1;
        private Label label1;
        private Button btnSearch;
        private ComboBox cmbCategory;
        private Panel panel2;
        private Label lblSearchResults;
        private DataGridView dataGridView_Products;
        private Button btnAddOrder;
        private Label lblAvailableQty;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtQty;
        private TextBox txtPrice;
        private TextBox txtProductName;
        private TextBox txtProdID;
        private Panel panel3;
        private DataGridView dataGridView_Cart;
        private Label lblDate;
        private Label lblGrandTotal;
        private Label lblItemsCount;
        private Button btnClearCart;
        private Panel panel4;
        private TextBox txtBillNo;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private ComboBox cmbPaymentMethod;
        private TextBox txtDiscount;
        private TextBox txtCustomerPhone;
        private TextBox txtCustomerName;
        private Button btnOpenInvoicesFolder;
        private Button btnExportPDF;
        private Button btnCreateBill;
        private TextBox txtNotes;
        private Label label11;
    }
}
        #endregion
   
