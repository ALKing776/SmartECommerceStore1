namespace SmartECommerceStore1.Forms
{
    partial class AboutBox1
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
            tableLayoutPanel1 = new TableLayoutPanel();
            textBoxDescription = new RichTextBox();
            panel1 = new Panel();
            labelCompanyName = new Label();
            labelCopyright = new Label();
            labelVersion = new Label();
            labelProductName = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            okButton = new Button();
            linkLabelWebsite = new LinkLabel();
            buttonCheckUpdate = new Button();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(textBoxDescription, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Location = new Point(143, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(447, 252);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(3, 129);
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(441, 120);
            textBoxDescription.TabIndex = 0;
            textBoxDescription.Text = "الوصف";
            // 
            // panel1
            // 
            panel1.Controls.Add(labelCompanyName);
            panel1.Controls.Add(labelCopyright);
            panel1.Controls.Add(labelVersion);
            panel1.Controls.Add(labelProductName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(441, 120);
            panel1.TabIndex = 1;
            // 
            // labelCompanyName
            // 
            labelCompanyName.AutoSize = true;
            labelCompanyName.Location = new Point(219, 105);
            labelCompanyName.Name = "labelCompanyName";
            labelCompanyName.Size = new Size(17, 15);
            labelCompanyName.TabIndex = 7;
            labelCompanyName.Text = "--";
            // 
            // labelCopyright
            // 
            labelCopyright.AutoSize = true;
            labelCopyright.Location = new Point(219, 70);
            labelCopyright.Name = "labelCopyright";
            labelCopyright.Size = new Size(17, 15);
            labelCopyright.TabIndex = 6;
            labelCopyright.Text = "--";
            // 
            // labelVersion
            // 
            labelVersion.AutoSize = true;
            labelVersion.Location = new Point(219, 35);
            labelVersion.Name = "labelVersion";
            labelVersion.Size = new Size(17, 15);
            labelVersion.TabIndex = 5;
            labelVersion.Text = "--";
            // 
            // labelProductName
            // 
            labelProductName.AutoSize = true;
            labelProductName.Location = new Point(219, 3);
            labelProductName.Name = "labelProductName";
            labelProductName.Size = new Size(17, 15);
            labelProductName.TabIndex = 4;
            labelProductName.Text = "--";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(2, 105);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 3;
            label4.Text = "أسم الشركة";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 70);
            label3.Name = "label3";
            label3.Size = new Size(66, 15);
            label3.TabIndex = 2;
            label3.Text = "حقوق النشر:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 35);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 1;
            label2.Text = "الاصدار:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 3);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "أسم المنتج:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(139, 252);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // okButton
            // 
            okButton.FlatStyle = FlatStyle.Flat;
            okButton.Location = new Point(505, 281);
            okButton.Name = "okButton";
            okButton.Size = new Size(75, 25);
            okButton.TabIndex = 2;
            okButton.Text = "موافق";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click_1;
            // 
            // linkLabelWebsite
            // 
            linkLabelWebsite.AutoSize = true;
            linkLabelWebsite.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabelWebsite.Location = new Point(68, 284);
            linkLabelWebsite.Name = "linkLabelWebsite";
            linkLabelWebsite.Size = new Size(107, 25);
            linkLabelWebsite.TabIndex = 3;
            linkLabelWebsite.TabStop = true;
            linkLabelWebsite.Text = "زيارة موقعنا";
            linkLabelWebsite.LinkClicked += linkLabelWebsite_LinkClicked;
            // 
            // buttonCheckUpdate
            // 
            buttonCheckUpdate.BackColor = Color.DarkSlateBlue;
            buttonCheckUpdate.FlatStyle = FlatStyle.Flat;
            buttonCheckUpdate.Location = new Point(271, 281);
            buttonCheckUpdate.Name = "buttonCheckUpdate";
            buttonCheckUpdate.Size = new Size(159, 28);
            buttonCheckUpdate.TabIndex = 4;
            buttonCheckUpdate.Text = "التحقق من وجود تحديثات";
            buttonCheckUpdate.UseVisualStyleBackColor = false;
            buttonCheckUpdate.Click += buttonCheckUpdate_Click;
            // 
            // AboutBox1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(592, 438);
            Controls.Add(buttonCheckUpdate);
            Controls.Add(linkLabelWebsite);
            Controls.Add(okButton);
            Controls.Add(pictureBox1);
            Controls.Add(tableLayoutPanel1);
            Name = "AboutBox1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AboutBox1";
            Load += AboutBox1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private RichTextBox textBoxDescription;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Button okButton;
        private LinkLabel linkLabelWebsite;
        private Button buttonCheckUpdate;
        private Label labelCompanyName;
        private Label labelCopyright;
        private Label labelVersion;
        private Label labelProductName;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}