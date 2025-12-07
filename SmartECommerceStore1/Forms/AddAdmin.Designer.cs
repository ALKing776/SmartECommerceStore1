namespace SmartECommerceStore1.Forms
{
    partial class AddAdmin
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
            lblEmailError = new Label();
            lblPhoneError = new Label();
            lblPasswordError = new Label();
            btnGeneratePassword = new Button();
            label5 = new Label();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            label4 = new Label();
            lblMode = new Label();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtAdminID = new TextBox();
            txtAdminPass = new TextBox();
            txtAdminName = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            lblAdminsCount = new Label();
            lblStatus = new Label();
            lblUsernameError = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(34, 87, 122);
            groupBox1.Controls.Add(lblUsernameError);
            groupBox1.Controls.Add(lblEmailError);
            groupBox1.Controls.Add(lblPhoneError);
            groupBox1.Controls.Add(lblPasswordError);
            groupBox1.Controls.Add(btnGeneratePassword);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(lblMode);
            groupBox1.Controls.Add(btnClear);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(txtAdminID);
            groupBox1.Controls.Add(txtAdminPass);
            groupBox1.Controls.Add(txtAdminName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            groupBox1.Location = new Point(12, 397);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(960, 252);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "أضافة مدير جديد";
            // 
            // lblEmailError
            // 
            lblEmailError.AutoSize = true;
            lblEmailError.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmailError.Location = new Point(502, 82);
            lblEmailError.Name = "lblEmailError";
            lblEmailError.Size = new Size(12, 15);
            lblEmailError.TabIndex = 18;
            lblEmailError.Text = "-";
            // 
            // lblPhoneError
            // 
            lblPhoneError.AutoSize = true;
            lblPhoneError.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhoneError.Location = new Point(287, 155);
            lblPhoneError.Name = "lblPhoneError";
            lblPhoneError.Size = new Size(12, 15);
            lblPhoneError.TabIndex = 17;
            lblPhoneError.Text = "-";
            // 
            // lblPasswordError
            // 
            lblPasswordError.AutoSize = true;
            lblPasswordError.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPasswordError.Location = new Point(56, 139);
            lblPasswordError.Name = "lblPasswordError";
            lblPasswordError.Size = new Size(12, 15);
            lblPasswordError.TabIndex = 16;
            lblPasswordError.Text = "-";
            // 
            // btnGeneratePassword
            // 
            btnGeneratePassword.Location = new Point(463, 107);
            btnGeneratePassword.Name = "btnGeneratePassword";
            btnGeneratePassword.Size = new Size(75, 23);
            btnGeneratePassword.TabIndex = 15;
            btnGeneratePassword.Text = "توليد كلمة مرور";
            btnGeneratePassword.UseVisualStyleBackColor = true;
            btnGeneratePassword.Click += btnGeneratePassword_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(447, 25);
            label5.Name = "label5";
            label5.Size = new Size(112, 21);
            label5.TabIndex = 14;
            label5.Text = "البريد الالكتروني";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(447, 50);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(193, 29);
            txtEmail.TabIndex = 13;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(218, 116);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(188, 29);
            txtPhone.TabIndex = 12;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(223, 92);
            label4.Name = "label4";
            label4.Size = new Size(52, 21);
            label4.TabIndex = 11;
            label4.Text = "الهاتف";
            // 
            // lblMode
            // 
            lblMode.AutoSize = true;
            lblMode.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMode.Location = new Point(539, 195);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(17, 15);
            lblMode.TabIndex = 10;
            lblMode.Text = "--";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(392, 195);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 41);
            btnClear.TabIndex = 9;
            btnClear.Text = "مسح";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(264, 195);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 28);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.RoyalBlue;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(150, 195);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 28);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "تحديث";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Green;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(37, 195);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 28);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "اضافة";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtAdminID
            // 
            txtAdminID.Location = new Point(218, 55);
            txtAdminID.Name = "txtAdminID";
            txtAdminID.Size = new Size(188, 29);
            txtAdminID.TabIndex = 5;
            txtAdminID.KeyPress += txtAdminID_KeyPress;
            // 
            // txtAdminPass
            // 
            txtAdminPass.Location = new Point(12, 105);
            txtAdminPass.Name = "txtAdminPass";
            txtAdminPass.Size = new Size(173, 29);
            txtAdminPass.TabIndex = 4;
            txtAdminPass.TextChanged += ValidatePasswordRealTime;
            // 
            // txtAdminName
            // 
            txtAdminName.Location = new Point(12, 50);
            txtAdminName.Name = "txtAdminName";
            txtAdminName.Size = new Size(173, 29);
            txtAdminName.TabIndex = 3;
            txtAdminName.TextChanged += ValidateFullNameRealTime;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(223, 25);
            label3.Name = "label3";
            label3.Size = new Size(79, 21);
            label3.TabIndex = 2;
            label3.Text = "رقم الايدي:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(12, 81);
            label2.Name = "label2";
            label2.Size = new Size(87, 21);
            label2.TabIndex = 1;
            label2.Text = "كلمة المرور:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(82, 21);
            label1.TabIndex = 0;
            label1.Text = "أسم المدير:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 139);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ShowEditingIcon = false;
            dataGridView1.Size = new Size(960, 252);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(34, 87, 122);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblAdminsCount);
            panel1.Controls.Add(lblStatus);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(984, 133);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // lblAdminsCount
            // 
            lblAdminsCount.AutoSize = true;
            lblAdminsCount.Location = new Point(289, 65);
            lblAdminsCount.Name = "lblAdminsCount";
            lblAdminsCount.Size = new Size(12, 15);
            lblAdminsCount.TabIndex = 1;
            lblAdminsCount.Text = "-";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(179, 76);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(17, 15);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "--";
            // 
            // lblUsernameError
            // 
            lblUsernameError.AutoSize = true;
            lblUsernameError.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsernameError.Location = new Point(108, 83);
            lblUsernameError.Name = "lblUsernameError";
            lblUsernameError.Size = new Size(12, 15);
            lblUsernameError.TabIndex = 19;
            lblUsernameError.Text = "-";
            // 
            // AddAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 661);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Name = "AddAdmin";
            Text = "AddAdmin";
            Load += AddAdmin_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtAdminID;
        private TextBox txtAdminPass;
        private TextBox txtAdminName;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private DataGridView dataGridView1;
        private Button btnClear;
        private Label lblMode;
        private Label label4;
        private Label label5;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private Panel panel1;
        private Button btnGeneratePassword;
        private Label lblStatus;
        private Label lblPasswordError;
        private Label lblPhoneError;
        private Label lblEmailError;
        private Label lblAdminsCount;
        private Label lblUsernameError;
    }
}