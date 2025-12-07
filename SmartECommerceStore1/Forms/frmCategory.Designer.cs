namespace SmartECommerceStore1.Forms
{
    partial class frmCategory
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
            lblCatID = new Label();
            label6 = new Label();
            lblTotalCount = new Label();
            label5 = new Label();
            label4 = new Label();
            lblStatus = new Label();
            txtCatname = new TextBox();
            rtbCatDesc = new RichTextBox();
            label3 = new Label();
            btnDelete = new Button();
            label2 = new Label();
            btnUpdate = new Button();
            btnAdd = new Button();
            panel1 = new Panel();
            btnClear = new Button();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dataGridView1 = new DataGridView();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(34, 87, 122);
            groupBox1.Controls.Add(lblCatID);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(lblTotalCount);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(lblStatus);
            groupBox1.Controls.Add(txtCatname);
            groupBox1.Controls.Add(rtbCatDesc);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Location = new Point(3, 381);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(814, 184);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "أضافة فئة";
            // 
            // lblCatID
            // 
            lblCatID.AutoSize = true;
            lblCatID.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCatID.ForeColor = Color.Crimson;
            lblCatID.Location = new Point(656, 19);
            lblCatID.Name = "lblCatID";
            lblCatID.Size = new Size(36, 25);
            lblCatID.TabIndex = 8;
            lblCatID.Text = "0,0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(545, 82);
            label6.Name = "label6";
            label6.Size = new Size(65, 15);
            label6.TabIndex = 11;
            label6.Text = "عدد الاقسام";
            // 
            // lblTotalCount
            // 
            lblTotalCount.AutoSize = true;
            lblTotalCount.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalCount.ForeColor = Color.White;
            lblTotalCount.Location = new Point(656, 74);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(36, 25);
            lblTotalCount.TabIndex = 9;
            lblTotalCount.Text = "0,0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(541, 29);
            label5.Name = "label5";
            label5.Size = new Size(57, 15);
            label5.TabIndex = 10;
            label5.Text = "رقم القسم";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(564, 129);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 9;
            label4.Text = "الحالة";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(656, 121);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(36, 25);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "---";
           
            // 
            // txtCatname
            // 
            txtCatname.Location = new Point(6, 45);
            txtCatname.Name = "txtCatname";
            txtCatname.Size = new Size(194, 23);
            txtCatname.TabIndex = 3;
            // 
            // rtbCatDesc
            // 
            rtbCatDesc.Location = new Point(222, 45);
            rtbCatDesc.Name = "rtbCatDesc";
            rtbCatDesc.Size = new Size(194, 25);
            rtbCatDesc.TabIndex = 2;
            rtbCatDesc.Text = "";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(221, 23);
            label3.Name = "label3";
            label3.Size = new Size(62, 21);
            label3.TabIndex = 1;
            label3.Text = "الوصف:";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.75F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(289, 118);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(80, 35);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 29);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 0;
            label2.Text = "اسم الفئة:";
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(231, 76, 60);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.75F);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(189, 118);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(80, 35);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "تحديث";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click_1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(46, 204, 113);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.75F);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(85, 118);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(80, 35);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "اضافة";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(34, 87, 122);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnRefresh);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(btnSearch);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(817, 68);
            panel1.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(241, 196, 15);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.75F);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(533, 19);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(80, 35);
            btnClear.TabIndex = 10;
            btnClear.Text = "مسح";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(52, 152, 219);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.75F);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(631, 19);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(113, 35);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "اعادة تحميل";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(21, 24);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "بحث باسم الفئة";
            txtSearch.Size = new Size(398, 30);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(155, 89, 182);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.75F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(425, 19);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 35);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "بحث";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 74);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(809, 301);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellClick += dataGridView1_CellClick_1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // frmCategory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(817, 564);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(groupBox1);
            Name = "frmCategory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmCategory";
            Load += frmCategory_Load_1;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Panel panel1;
        private TextBox txtCatname;
        private RichTextBox rtbCatDesc;
        private Label label3;
        private Label label2;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private DataGridView dataGridView1;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private Button btnRefresh;
        private Label lblTotalCount;
        private Label lblCatID;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label lblStatus;
    }
}