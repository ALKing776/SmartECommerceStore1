namespace SmartECommerceStore1.Forms
{
    partial class AddProduct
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
            groupBox1 = new GroupBox();
            lblNameError = new Label();
            lblPriceError = new Label();
            lblQtyError = new Label();
            btnGenerateBarcode = new Button();
            btnClear = new Button();
            label6 = new Label();
            الوصف = new Label();
            txtBarcode = new TextBox();
            txtDescription = new TextBox();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            cmbCategory = new ComboBox();
            txtQty = new TextBox();
            txtPrice = new TextBox();
            txtProdName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            lblTotalProducts = new Label();
            lblInventoryValue = new Label();
            lblLowStock = new Label();
            lblMode = new Label();
            lblSearchResults = new Label();
            lblStatus = new Label();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            cmbSearchCategory = new ComboBox();
            button2 = new Button();
            btnSearch = new Button();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            label7 = new Label();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(34, 87, 122);
            groupBox1.Controls.Add(lblNameError);
            groupBox1.Controls.Add(lblPriceError);
            groupBox1.Controls.Add(lblQtyError);
            groupBox1.Controls.Add(btnGenerateBarcode);
            groupBox1.Controls.Add(btnClear);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(الوصف);
            groupBox1.Controls.Add(txtBarcode);
            groupBox1.Controls.Add(txtDescription);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(cmbCategory);
            groupBox1.Controls.Add(txtQty);
            groupBox1.Controls.Add(txtPrice);
            groupBox1.Controls.Add(txtProdName);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 427);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(984, 247);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // lblNameError
            // 
            lblNameError.AutoSize = true;
            lblNameError.Location = new Point(142, 84);
            lblNameError.Name = "lblNameError";
            lblNameError.Size = new Size(17, 15);
            lblNameError.TabIndex = 20;
            lblNameError.Text = "--";
            // 
            // lblPriceError
            // 
            lblPriceError.AutoSize = true;
            lblPriceError.Location = new Point(531, 81);
            lblPriceError.Name = "lblPriceError";
            lblPriceError.Size = new Size(17, 15);
            lblPriceError.TabIndex = 19;
            lblPriceError.Text = "--";
            // 
            // lblQtyError
            // 
            lblQtyError.AutoSize = true;
            lblQtyError.Location = new Point(663, 86);
            lblQtyError.Name = "lblQtyError";
            lblQtyError.Size = new Size(17, 15);
            lblQtyError.TabIndex = 18;
            lblQtyError.Text = "--";
            // 
            // btnGenerateBarcode
            // 
            btnGenerateBarcode.Location = new Point(544, 111);
            btnGenerateBarcode.Name = "btnGenerateBarcode";
            btnGenerateBarcode.Size = new Size(75, 23);
            btnGenerateBarcode.TabIndex = 17;
            btnGenerateBarcode.Text = "توليد باركود";
            btnGenerateBarcode.UseVisualStyleBackColor = true;
            btnGenerateBarcode.Click += btnGenerateBarcode_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(518, 210);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 16;
            btnClear.Text = "مسح";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(293, 84);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 15;
            label6.Text = "الباركود";
            // 
            // الوصف
            // 
            الوصف.AutoSize = true;
            الوصف.Location = new Point(41, 86);
            الوصف.Name = "الوصف";
            الوصف.Size = new Size(44, 15);
            الوصف.TabIndex = 14;
            الوصف.Text = "الوصف";
            // 
            // txtBarcode
            // 
            txtBarcode.Location = new Point(268, 111);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(200, 23);
            txtBarcode.TabIndex = 13;
            txtBarcode.TextChanged += ValidateBarcodeRealTime;
            txtBarcode.KeyPress += txtBarcode_KeyPress;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(41, 111);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(200, 23);
            txtDescription.TabIndex = 12;
            txtDescription.TextChanged += ValidateDescriptionRealTime;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Crimson;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(330, 196);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(80, 28);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Blue;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(194, 196);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(80, 28);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "تحديث";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Green;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(64, 196);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(80, 28);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "أضافة";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(268, 50);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(200, 23);
            cmbCategory.TabIndex = 8;
            // 
            // txtQty
            // 
            txtQty.Location = new Point(729, 49);
            txtQty.Multiline = true;
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(200, 30);
            txtQty.TabIndex = 7;
            txtQty.TextChanged += ValidateQuantityRealTime;
            txtQty.KeyPress += txtQty_KeyPress;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(494, 50);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(200, 23);
            txtPrice.TabIndex = 6;
            txtPrice.TextChanged += ValidatePriceRealTime;
            txtPrice.KeyPress += txtPrice_KeyPress;
            // 
            // txtProdName
            // 
            txtProdName.Location = new Point(41, 50);
            txtProdName.Name = "txtProdName";
            txtProdName.Size = new Size(200, 23);
            txtProdName.TabIndex = 4;
            txtProdName.TextChanged += ValidateProductNameRealTime;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(628, 25);
            label4.Name = "label4";
            label4.Size = new Size(49, 21);
            label4.TabIndex = 3;
            label4.Text = "الكمية";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(466, 25);
            label3.Name = "label3";
            label3.Size = new Size(48, 21);
            label3.TabIndex = 2;
            label3.Text = "السعر";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(261, 25);
            label2.Name = "label2";
            label2.Size = new Size(40, 21);
            label2.TabIndex = 1;
            label2.Text = "الفئة";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(34, 25);
            label1.Name = "label1";
            label1.Size = new Size(77, 21);
            label1.TabIndex = 0;
            label1.Text = "اسم المنتج";
            // 
            // panel1
            // 
            panel1.BackColor = Color.CornflowerBlue;
            panel1.Controls.Add(lblTotalProducts);
            panel1.Controls.Add(lblInventoryValue);
            panel1.Controls.Add(lblLowStock);
            panel1.Controls.Add(lblMode);
            panel1.Controls.Add(lblSearchResults);
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(btnRefresh);
            panel1.Controls.Add(cmbSearchCategory);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(12, 73);
            panel1.Name = "panel1";
            panel1.Size = new Size(996, 132);
            panel1.TabIndex = 1;
            // 
            // lblTotalProducts
            // 
            lblTotalProducts.AutoSize = true;
            lblTotalProducts.Location = new Point(858, 102);
            lblTotalProducts.Name = "lblTotalProducts";
            lblTotalProducts.Size = new Size(22, 15);
            lblTotalProducts.TabIndex = 13;
            lblTotalProducts.Text = "---";
            // 
            // lblInventoryValue
            // 
            lblInventoryValue.AutoSize = true;
            lblInventoryValue.Location = new Point(559, 102);
            lblInventoryValue.Name = "lblInventoryValue";
            lblInventoryValue.Size = new Size(22, 15);
            lblInventoryValue.TabIndex = 12;
            lblInventoryValue.Text = "---";
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.Location = new Point(198, 99);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(22, 15);
            lblLowStock.TabIndex = 11;
            lblLowStock.Text = "---";
            // 
            // lblMode
            // 
            lblMode.AutoSize = true;
            lblMode.Location = new Point(709, 102);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(17, 15);
            lblMode.TabIndex = 10;
            lblMode.Text = "--";
            // 
            // lblSearchResults
            // 
            lblSearchResults.AutoSize = true;
            lblSearchResults.Location = new Point(416, 102);
            lblSearchResults.Name = "lblSearchResults";
            lblSearchResults.Size = new Size(22, 15);
            lblSearchResults.TabIndex = 9;
            lblSearchResults.Text = "0,0";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(45, 99);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(17, 15);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "--";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(126, 43);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "بحث";
            txtSearch.Size = new Size(355, 23);
            txtSearch.TabIndex = 6;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(729, 14);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "اعادة تحميل";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // cmbSearchCategory
            // 
            cmbSearchCategory.FormattingEnabled = true;
            cmbSearchCategory.Location = new Point(126, 14);
            cmbSearchCategory.Name = "cmbSearchCategory";
            cmbSearchCategory.Size = new Size(355, 23);
            cmbSearchCategory.TabIndex = 4;
            cmbSearchCategory.Text = "قائمة البحث";
            // 
            // button2
            // 
            button2.BackColor = Color.RoyalBlue;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9.75F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(619, 11);
            button2.Name = "button2";
            button2.Size = new Size(75, 26);
            button2.TabIndex = 3;
            button2.Text = "تحديث";
            button2.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.RoyalBlue;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.75F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(506, 14);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 26);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "بحث";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(25, 14);
            label5.Name = "label5";
            label5.Size = new Size(65, 15);
            label5.TabIndex = 0;
            label5.Text = "قائمة البحث";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 226);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ShowEditingIcon = false;
            dataGridView1.Size = new Size(984, 195);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(34, 87, 122);
            panel2.Controls.Add(label7);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1008, 67);
            panel2.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(455, 23);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 0;
            label7.Text = "label7";
            // 
            // AddProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 686);
            Controls.Add(panel2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(groupBox1);
            Name = "AddProduct";
            Text = "AddProduct";
            Load += AddProduct_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtQty;
        private TextBox txtPrice;
        private TextBox txtProdName;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cmbCategory;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private Panel panel1;
        private Button button2;
        private Button btnSearch;
        private Label label5;
        private ComboBox cmbSearchCategory;
        private DataGridView dataGridView1;
        private Label الوصف;
        private TextBox txtBarcode;
        private TextBox txtDescription;
        private Label label6;
        private Panel panel2;
        private Button btnClear;
        private Button btnRefresh;
        private TextBox txtSearch;
        private Button btnGenerateBarcode;
        private Label lblStatus;
        private Label lblSearchResults;
        private Label lblQtyError;
        private Label lblPriceError;
        private Label lblNameError;
        private Label lblMode;
        private Label lblLowStock;
        private Label lblInventoryValue;
        private Label lblTotalProducts;
        private Label label7;
    }
}