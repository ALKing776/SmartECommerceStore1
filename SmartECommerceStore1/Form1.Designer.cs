namespace SmartECommerceStore1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label4 = new Label();
            groupBox1 = new GroupBox();
            linkLabelForgotPassword = new LinkLabel();
            button3 = new Button();
            btnLogin = new Button();
            btnExit = new Button();
            label1 = new Label();
            txtPass = new TextBox();
            txtUsername = new TextBox();
            cmbRole = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(label4);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(604, 44);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(236, 9);
            label4.Name = "label4";
            label4.Size = new Size(111, 30);
            label4.TabIndex = 0;
            label4.Text = "التجر الذكي";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.SandyBrown;
            groupBox1.Controls.Add(linkLabelForgotPassword);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(btnLogin);
            groupBox1.Controls.Add(btnExit);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtPass);
            groupBox1.Controls.Add(txtUsername);
            groupBox1.Controls.Add(cmbRole);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(236, 50);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(356, 249);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "تسجيل دخول";
            // 
            // linkLabelForgotPassword
            // 
            linkLabelForgotPassword.AutoSize = true;
            linkLabelForgotPassword.Location = new Point(196, 233);
            linkLabelForgotPassword.Name = "linkLabelForgotPassword";
            linkLabelForgotPassword.Size = new Size(94, 15);
            linkLabelForgotPassword.TabIndex = 10;
            linkLabelForgotPassword.TabStop = true;
            linkLabelForgotPassword.Text = "نسيت كلمة المرور";
            linkLabelForgotPassword.LinkClicked += linkLabelForgotPassword_LinkClicked_1;
            // 
            // button3
            // 
            button3.BackColor = Color.Yellow;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(36, 198);
            button3.Name = "button3";
            button3.Size = new Size(75, 41);
            button3.TabIndex = 9;
            button3.Text = "اختبار قاعدة البيانات";
            button3.UseVisualStyleBackColor = false;
          
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.SeaGreen;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(129, 203);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(80, 28);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "دخول";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Red;
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(252, 203);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(80, 28);
            btnExit.TabIndex = 7;
            btnExit.Text = "الغاء";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(48, 40);
            label1.Name = "label1";
            label1.Size = new Size(42, 21);
            label1.TabIndex = 6;
            label1.Text = "الدور";
            // 
            // txtPass
            // 
            txtPass.Location = new Point(129, 161);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(221, 23);
            txtPass.TabIndex = 5;
            txtPass.TextChanged += txtPass_TextChanged;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(129, 96);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(221, 23);
            txtUsername.TabIndex = 4;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(129, 35);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(221, 23);
            cmbRole.TabIndex = 3;
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(18, 161);
            label3.Name = "label3";
            label3.Size = new Size(83, 21);
            label3.TabIndex = 2;
            label3.Text = "كلمة المرور";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 98);
            label2.Name = "label2";
            label2.Size = new Size(95, 21);
            label2.TabIndex = 1;
            label2.Text = "الاسم بالكامل";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Image = Properties.Resources.ux;
            pictureBox1.InitialImage = Properties.Resources.ux;
            pictureBox1.Location = new Point(12, 50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(218, 243);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(604, 311);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            FormClosing += Form1_FormClosing_1;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private PictureBox pictureBox1;
        private TextBox txtPass;
        private TextBox txtUsername;
        private ComboBox cmbRole;
        private Button btnLogin;
        private Button btnExit;
        private Label label1;
        private Label label4;
        private Button button3;
        private LinkLabel linkLabelForgotPassword;
    }
}
