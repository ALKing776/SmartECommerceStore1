namespace SmartECommerceStore1.Forms
{
    partial class frmAddNewSeller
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
            btnGeneratePassword = new Button();
            lblNameError = new Label();
            lblAgeError = new Label();
            lblPasswordError = new Label();
            lblEmailError = new Label();
            lblPhoneError = new Label();
            label8 = new Label();
            txtAddress = new TextBox();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            label7 = new Label();
            txtEmail = new TextBox();
            txtFullName = new TextBox();
            btnAdd = new Button();
            label6 = new Label();
            txtPass = new TextBox();
            txtAge = new TextBox();
            txtPhone = new TextBox();
            txtSellerName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            label5 = new Label();
            panel2 = new Panel();
            lblMode = new Label();
            lblStatus = new Label();
            lblTotalSellers = new Label();
            btnRefresh = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(34, 87, 122);
            groupBox1.Controls.Add(btnGeneratePassword);
            groupBox1.Controls.Add(lblNameError);
            groupBox1.Controls.Add(lblAgeError);
            groupBox1.Controls.Add(lblPasswordError);
            groupBox1.Controls.Add(lblEmailError);
            groupBox1.Controls.Add(lblPhoneError);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(btnClear);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(txtFullName);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtPass);
            groupBox1.Controls.Add(txtAge);
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(txtSellerName);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 447);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(996, 270);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "أضافة بائع جديد";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnGeneratePassword
            // 
            btnGeneratePassword.Location = new Point(720, 191);
            btnGeneratePassword.Name = "btnGeneratePassword";
            btnGeneratePassword.Size = new Size(127, 39);
            btnGeneratePassword.TabIndex = 23;
            btnGeneratePassword.Text = "توليد كلمة مرور";
            btnGeneratePassword.UseVisualStyleBackColor = true;
            btnGeneratePassword.Click += btnGeneratePassword_Click;
            // 
            // lblNameError
            // 
            lblNameError.AutoSize = true;
            lblNameError.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNameError.ForeColor = Color.Red;
            lblNameError.Location = new Point(425, 173);
            lblNameError.Name = "lblNameError";
            lblNameError.Size = new Size(0, 15);
            lblNameError.TabIndex = 22;
            // 
            // lblAgeError
            // 
            lblAgeError.AutoSize = true;
            lblAgeError.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgeError.ForeColor = Color.Red;
            lblAgeError.Location = new Point(96, 296);
            lblAgeError.Name = "lblAgeError";
            lblAgeError.Size = new Size(0, 15);
            lblAgeError.TabIndex = 21;
            // 
            // lblPasswordError
            // 
            lblPasswordError.AutoSize = true;
            lblPasswordError.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPasswordError.ForeColor = Color.Red;
            lblPasswordError.Location = new Point(113, 233);
            lblPasswordError.Name = "lblPasswordError";
            lblPasswordError.Size = new Size(0, 15);
            lblPasswordError.TabIndex = 20;
            // 
            // lblEmailError
            // 
            lblEmailError.AutoSize = true;
            lblEmailError.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmailError.Location = new Point(335, 86);
            lblEmailError.Name = "lblEmailError";
            lblEmailError.Size = new Size(0, 15);
            lblEmailError.TabIndex = 19;
            // 
            // lblPhoneError
            // 
            lblPhoneError.AutoSize = true;
            lblPhoneError.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhoneError.Location = new Point(64, 155);
            lblPhoneError.Name = "lblPhoneError";
            lblPhoneError.Size = new Size(0, 15);
            lblPhoneError.TabIndex = 18;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(526, 100);
            label8.Name = "label8";
            label8.Size = new Size(56, 21);
            label8.TabIndex = 17;
            label8.Text = "العنوان";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(512, 124);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(233, 29);
            txtAddress.TabIndex = 13;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(538, 191);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(127, 39);
            btnClear.TabIndex = 11;
            btnClear.Text = "مسح";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 128, 0);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(185, 191);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(127, 39);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Blue;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(354, 191);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(127, 39);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "تحديث";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(503, 35);
            label7.Name = "label7";
            label7.Size = new Size(95, 21);
            label7.TabIndex = 16;
            label7.Text = "الاسم بالكامل";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(749, 59);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(233, 29);
            txtEmail.TabIndex = 14;
            txtEmail.TextChanged += txtEmail_TextChanged;
            txtEmail.KeyPress += txtEmail_KeyPress;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(503, 59);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(233, 29);
            txtFullName.TabIndex = 12;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(0, 192, 0);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(6, 191);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(127, 39);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "اضافة";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(749, 35);
            label6.Name = "label6";
            label6.Size = new Size(112, 21);
            label6.TabIndex = 15;
            label6.Text = "البريد الالكتروني";
            // 
            // txtPass
            // 
            txtPass.Location = new Point(254, 59);
            txtPass.Multiline = true;
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(233, 29);
            txtPass.TabIndex = 7;
            txtPass.TextChanged += ValidatePasswordRealTime;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(254, 123);
            txtAge.Multiline = true;
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(243, 29);
            txtAge.TabIndex = 6;
            txtAge.TextChanged += ValidateAgeRealTime;
            txtAge.KeyPress += txtAge_KeyPress;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(6, 123);
            txtPhone.Multiline = true;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(233, 29);
            txtPhone.TabIndex = 5;
            txtPhone.TextChanged += txtPhone_TextChanged;
            txtPhone.KeyPress += txtPhone_KeyPress;
            // 
            // txtSellerName
            // 
            txtSellerName.Location = new Point(6, 59);
            txtSellerName.Multiline = true;
            txtSellerName.Name = "txtSellerName";
            txtSellerName.Size = new Size(233, 29);
            txtSellerName.TabIndex = 4;
            txtSellerName.TextChanged += ValidateNameRealTime;
            txtSellerName.KeyPress += txtSellerName_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(264, 35);
            label4.Name = "label4";
            label4.Size = new Size(83, 21);
            label4.TabIndex = 3;
            label4.Text = "كلمة المرور";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(254, 100);
            label3.Name = "label3";
            label3.Size = new Size(44, 21);
            label3.TabIndex = 2;
            label3.Text = "العمر";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 91);
            label2.Name = "label2";
            label2.Size = new Size(42, 21);
            label2.TabIndex = 1;
            label2.Text = "الرقم";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 35);
            label1.Name = "label1";
            label1.Size = new Size(72, 21);
            label1.TabIndex = 0;
            label1.Text = "أسم البائع";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 157);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Size = new Size(996, 284);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(34, 87, 122);
            panel1.Controls.Add(label5);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1008, 63);
            panel1.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(420, 17);
            label5.Name = "label5";
            label5.Size = new Size(111, 25);
            label5.TabIndex = 0;
            label5.Text = "ادارة البائعين";
            // 
            // panel2
            // 
            panel2.BackColor = Color.CornflowerBlue;
            panel2.Controls.Add(lblMode);
            panel2.Controls.Add(lblStatus);
            panel2.Controls.Add(lblTotalSellers);
            panel2.Controls.Add(btnRefresh);
            panel2.Controls.Add(btnSearch);
            panel2.Controls.Add(txtSearch);
            panel2.Location = new Point(12, 74);
            panel2.Name = "panel2";
            panel2.Size = new Size(984, 77);
            panel2.TabIndex = 3;
            // 
            // lblMode
            // 
            lblMode.AutoSize = true;
            lblMode.Location = new Point(736, 28);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(22, 15);
            lblMode.TabIndex = 5;
            lblMode.Text = "0,0";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(636, 28);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(22, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "---";
            // 
            // lblTotalSellers
            // 
            lblTotalSellers.AutoSize = true;
            lblTotalSellers.Location = new Point(541, 24);
            lblTotalSellers.Name = "lblTotalSellers";
            lblTotalSellers.Size = new Size(22, 15);
            lblTotalSellers.TabIndex = 3;
            lblTotalSellers.Text = "0,0";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(390, 21);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(107, 23);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "اعادة التحميل";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(286, 20);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "بحث";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(16, 21);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "بحث باسم البائع";
            txtSearch.Size = new Size(264, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.KeyPress += txtSearch_KeyPress;
            // 
            // frmAddNewSeller
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 729);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Name = "frmAddNewSeller";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmAddNewSeller";
            WindowState = FormWindowState.Maximized;
            Load += frmAddNewSeller_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtPass;
        private TextBox txtAge;
        private TextBox txtPhone;
        private TextBox txtSellerName;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private DataGridView dataGridView1;
        private Button btnClear;
        private Panel panel1;
        private Label label5;
        private Panel panel2;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnRefresh;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label lblTotalSellers;
        private Label lblStatus;
        private Label lblMode;
        private Label lblPhoneError;
        private Label lblEmailError;
        private Label lblPasswordError;
        private Label lblAgeError;
        private Label lblNameError;
        private Button btnGeneratePassword;
    }
}