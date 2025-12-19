namespace Görsel_Programlama_Odev.Forms
{
    partial class AddUserForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            mainPanel = new TableLayoutPanel();
            headerPanel = new Panel();
            lblTitle = new Label();
            formPanel = new TableLayoutPanel();
            lblName = new Label();
            txtName = new TextBox();
            lblSurname = new Label();
            txtSurname = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            buttonPanel = new FlowLayoutPanel();
            btnSave = new Button();
            btnCancel = new Button();
            mainPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            formPanel.SuspendLayout();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.ColumnCount = 1;
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainPanel.Controls.Add(headerPanel, 0, 0);
            mainPanel.Controls.Add(formPanel, 0, 1);
            mainPanel.Controls.Add(buttonPanel, 0, 2);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(20);
            mainPanel.RowCount = 3;
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            mainPanel.Size = new Size(450, 380);
            mainPanel.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(46, 204, 113);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(23, 23);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(404, 44);
            headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(404, 44);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Yeni Personel Ekle";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // formPanel
            // 
            formPanel.ColumnCount = 2;
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formPanel.Controls.Add(lblName, 0, 0);
            formPanel.Controls.Add(txtName, 1, 0);
            formPanel.Controls.Add(lblSurname, 0, 1);
            formPanel.Controls.Add(txtSurname, 1, 1);
            formPanel.Controls.Add(lblEmail, 0, 2);
            formPanel.Controls.Add(txtEmail, 1, 2);
            formPanel.Controls.Add(lblPhone, 0, 3);
            formPanel.Controls.Add(txtPhone, 1, 3);
            formPanel.Controls.Add(lblPassword, 0, 4);
            formPanel.Controls.Add(txtPassword, 1, 4);
            formPanel.Controls.Add(lblRole, 0, 5);
            formPanel.Controls.Add(cmbRole, 1, 5);
            formPanel.Dock = DockStyle.Fill;
            formPanel.Location = new Point(23, 73);
            formPanel.Name = "formPanel";
            formPanel.RowCount = 6;
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.Size = new Size(404, 234);
            formPanel.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(3, 10);
            lblName.Margin = new Padding(3, 10, 3, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(31, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Ad:";
            // 
            // txtName
            // 
            txtName.Dock = DockStyle.Fill;
            txtName.Location = new Point(103, 6);
            txtName.Margin = new Padding(3, 6, 3, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(298, 27);
            txtName.TabIndex = 1;
            // 
            // lblSurname
            // 
            lblSurname.AutoSize = true;
            lblSurname.Location = new Point(3, 50);
            lblSurname.Margin = new Padding(3, 10, 3, 0);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(53, 20);
            lblSurname.TabIndex = 2;
            lblSurname.Text = "Soyad:";
            // 
            // txtSurname
            // 
            txtSurname.Dock = DockStyle.Fill;
            txtSurname.Location = new Point(103, 46);
            txtSurname.Margin = new Padding(3, 6, 3, 3);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(298, 27);
            txtSurname.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(3, 90);
            lblEmail.Margin = new Padding(3, 10, 3, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(63, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "E-posta:";
            // 
            // txtEmail
            // 
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Location = new Point(103, 86);
            txtEmail.Margin = new Padding(3, 6, 3, 3);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(298, 27);
            txtEmail.TabIndex = 5;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(3, 130);
            lblPhone.Margin = new Padding(3, 10, 3, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(61, 20);
            lblPhone.TabIndex = 6;
            lblPhone.Text = "Telefon:";
            // 
            // txtPhone
            // 
            txtPhone.Dock = DockStyle.Fill;
            txtPhone.Location = new Point(103, 126);
            txtPhone.Margin = new Padding(3, 6, 3, 3);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(298, 27);
            txtPhone.TabIndex = 7;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(3, 170);
            lblPassword.Margin = new Padding(3, 10, 3, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(42, 20);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Þifre:";
            // 
            // txtPassword
            // 
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Location = new Point(103, 166);
            txtPassword.Margin = new Padding(3, 6, 3, 3);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(298, 27);
            txtPassword.TabIndex = 9;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(3, 210);
            lblRole.Margin = new Padding(3, 10, 3, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(34, 20);
            lblRole.TabIndex = 10;
            lblRole.Text = "Rol:";
            // 
            // cmbRole
            // 
            cmbRole.Dock = DockStyle.Fill;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(103, 206);
            cmbRole.Margin = new Padding(3, 6, 3, 3);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(298, 28);
            cmbRole.TabIndex = 11;
            // 
            // buttonPanel
            // 
            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonPanel.Location = new Point(23, 313);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new Size(404, 44);
            buttonPanel.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(321, 6);
            btnSave.Margin = new Padding(3, 6, 3, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 35);
            btnSave.TabIndex = 0;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(235, 6);
            btnCancel.Margin = new Padding(3, 6, 3, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Ýptal";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AddUserForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 380);
            Controls.Add(mainPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddUserForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Personel Ekle";
            mainPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            formPanel.ResumeLayout(false);
            formPanel.PerformLayout();
            buttonPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainPanel;
        private Panel headerPanel;
        private Label lblTitle;
        private TableLayoutPanel formPanel;
        private Label lblName;
        private TextBox txtName;
        private Label lblSurname;
        private TextBox txtSurname;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblRole;
        private ComboBox cmbRole;
        private FlowLayoutPanel buttonPanel;
        private Button btnSave;
        private Button btnCancel;
    }
}
