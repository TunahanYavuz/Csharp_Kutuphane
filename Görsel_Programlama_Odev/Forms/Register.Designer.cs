namespace Görsel_Programlama_Odev
{
    partial class Register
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
            components = new System.ComponentModel.Container();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            label1 = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            registerButton = new Button();
            email = new TextBox();
            name = new TextBox();
            surname = new TextBox();
            studentNumber = new TextBox();
            password = new TextBox();
            phone = new TextBox();
            ımageList1 = new ImageList(components);
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19.5503445F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60.89932F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19.5503445F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 0);
            tableLayoutPanel1.Location = new Point(-1, 1);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(803, 452);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 7);
            tableLayoutPanel2.Controls.Add(email, 0, 3);
            tableLayoutPanel2.Controls.Add(name, 0, 1);
            tableLayoutPanel2.Controls.Add(surname, 0, 2);
            tableLayoutPanel2.Controls.Add(studentNumber, 0, 4);
            tableLayoutPanel2.Controls.Add(password, 0, 6);
            tableLayoutPanel2.Controls.Add(phone, 0, 5);
            tableLayoutPanel2.Location = new Point(159, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 9;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 29.48207F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20.71713F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 17.9282875F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 13.9442234F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 17.9282875F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 114F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(483, 449);
            tableLayoutPanel2.TabIndex = 0;
            tableLayoutPanel2.Paint += tableLayoutPanel2_Paint;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(170, 24);
            label1.Name = "label1";
            label1.Size = new Size(142, 20);
            label1.TabIndex = 3;
            label1.Text = "Kütüphane Kırklareli";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(registerButton, 1, 0);
            tableLayoutPanel3.Location = new Point(3, 315);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(477, 36);
            tableLayoutPanel3.TabIndex = 0;
            tableLayoutPanel3.Paint += tableLayoutPanel3_Paint;
            // 
            // registerButton
            // 
            registerButton.Anchor = AnchorStyles.None;
            registerButton.Location = new Point(191, 3);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(94, 29);
            registerButton.TabIndex = 1;
            registerButton.Text = "Kayıt Ol";
            registerButton.UseVisualStyleBackColor = true;
            registerButton.Click += registerButton_Click;
            // 
            // email
            // 
            email.Anchor = AnchorStyles.None;
            email.Location = new Point(137, 160);
            email.Name = "email";
            email.PlaceholderText = "e-posta adresiniz...";
            email.Size = new Size(208, 27);
            email.TabIndex = 1;
            // 
            // name
            // 
            name.Anchor = AnchorStyles.None;
            name.Location = new Point(138, 78);
            name.Name = "name";
            name.PlaceholderText = "Adınız...";
            name.Size = new Size(207, 27);
            name.TabIndex = 4;
            // 
            // surname
            // 
            surname.Anchor = AnchorStyles.None;
            surname.Location = new Point(138, 123);
            surname.Name = "surname";
            surname.PlaceholderText = "Soyadınız...";
            surname.Size = new Size(207, 27);
            surname.TabIndex = 5;
            // 
            // studentNumber
            // 
            studentNumber.Anchor = AnchorStyles.None;
            studentNumber.Location = new Point(138, 196);
            studentNumber.Name = "studentNumber";
            studentNumber.PlaceholderText = "Okul Numaranız...";
            studentNumber.Size = new Size(207, 27);
            studentNumber.TabIndex = 6;
            // 
            // password
            // 
            password.Anchor = AnchorStyles.None;
            password.Location = new Point(138, 281);
            password.Name = "password";
            password.PlaceholderText = "Şifreniz...";
            password.Size = new Size(207, 27);
            password.TabIndex = 2;
            // 
            // phone
            // 
            phone.Anchor = AnchorStyles.None;
            phone.Location = new Point(138, 240);
            phone.Name = "phone";
            phone.PlaceholderText = "Telefon Numaranız...";
            phone.Size = new Size(207, 27);
            phone.TabIndex = 7;
            // 
            // ımageList1
            // 
            ımageList1.ColorDepth = ColorDepth.Depth32Bit;
            ımageList1.ImageSize = new Size(16, 16);
            ımageList1.TransparentColor = Color.Transparent;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImage = Properties.Resources._20241121_151222;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(804, 454);
            Controls.Add(tableLayoutPanel1);
            Name = "Register";
            Text = "Form1";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private TextBox email;
        private TextBox password;
        private Button registerButton;
        private Label label1;
        private ImageList ımageList1;
        private TextBox name;
        private TextBox surname;
        private TextBox studentNumber;
        private TextBox phone;
    }
}
