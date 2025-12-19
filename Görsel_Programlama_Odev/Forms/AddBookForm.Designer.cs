namespace Görsel_Programlama_Odev.Forms
{
    partial class AddBookForm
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
            lblBookTitle = new Label();
            txtTitle = new TextBox();
            lblAuthor = new Label();
            cmbAuthor = new ComboBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblYear = new Label();
            txtYear = new TextBox();
            lblStock = new Label();
            txtStock = new TextBox();
            lblShelf = new Label();
            txtShelf = new TextBox();
            lblISBN = new Label();
            txtISBN = new TextBox();
            lblSummary = new Label();
            txtSummary = new TextBox();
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
            mainPanel.Size = new Size(500, 550);
            mainPanel.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(46, 204, 113);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(23, 23);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(454, 44);
            headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(454, 44);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Yeni Kitap Ekle";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // formPanel
            // 
            formPanel.ColumnCount = 2;
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formPanel.Controls.Add(lblBookTitle, 0, 0);
            formPanel.Controls.Add(txtTitle, 1, 0);
            formPanel.Controls.Add(lblAuthor, 0, 1);
            formPanel.Controls.Add(cmbAuthor, 1, 1);
            formPanel.Controls.Add(lblCategory, 0, 2);
            formPanel.Controls.Add(cmbCategory, 1, 2);
            formPanel.Controls.Add(lblYear, 0, 3);
            formPanel.Controls.Add(txtYear, 1, 3);
            formPanel.Controls.Add(lblStock, 0, 4);
            formPanel.Controls.Add(txtStock, 1, 4);
            formPanel.Controls.Add(lblShelf, 0, 5);
            formPanel.Controls.Add(txtShelf, 1, 5);
            formPanel.Controls.Add(lblISBN, 0, 6);
            formPanel.Controls.Add(txtISBN, 1, 6);
            formPanel.Controls.Add(lblSummary, 0, 7);
            formPanel.Controls.Add(txtSummary, 1, 7);
            formPanel.Dock = DockStyle.Fill;
            formPanel.Location = new Point(23, 73);
            formPanel.Name = "formPanel";
            formPanel.RowCount = 8;
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            formPanel.Size = new Size(454, 404);
            formPanel.TabIndex = 1;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Location = new Point(3, 10);
            lblBookTitle.Margin = new Padding(3, 10, 3, 0);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(74, 20);
            lblBookTitle.TabIndex = 0;
            lblBookTitle.Text = "Kitap Adý:";
            // 
            // txtTitle
            // 
            txtTitle.Dock = DockStyle.Fill;
            txtTitle.Location = new Point(123, 6);
            txtTitle.Margin = new Padding(3, 6, 3, 3);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(328, 27);
            txtTitle.TabIndex = 1;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(3, 50);
            lblAuthor.Margin = new Padding(3, 10, 3, 0);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(47, 20);
            lblAuthor.TabIndex = 2;
            lblAuthor.Text = "Yazar:";
            // 
            // cmbAuthor
            // 
            cmbAuthor.Dock = DockStyle.Fill;
            cmbAuthor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAuthor.FormattingEnabled = true;
            cmbAuthor.Location = new Point(123, 46);
            cmbAuthor.Margin = new Padding(3, 6, 3, 3);
            cmbAuthor.Name = "cmbAuthor";
            cmbAuthor.Size = new Size(328, 28);
            cmbAuthor.TabIndex = 3;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(3, 90);
            lblCategory.Margin = new Padding(3, 10, 3, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(69, 20);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Kategori:";
            // 
            // cmbCategory
            // 
            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(123, 86);
            cmbCategory.Margin = new Padding(3, 6, 3, 3);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(328, 28);
            cmbCategory.TabIndex = 5;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(3, 130);
            lblYear.Margin = new Padding(3, 10, 3, 0);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(70, 20);
            lblYear.TabIndex = 6;
            lblYear.Text = "Yayýn Yýlý:";
            // 
            // txtYear
            // 
            txtYear.Location = new Point(123, 126);
            txtYear.Margin = new Padding(3, 6, 3, 3);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(100, 27);
            txtYear.TabIndex = 7;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(3, 170);
            lblStock.Margin = new Padding(3, 10, 3, 0);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(41, 20);
            lblStock.TabIndex = 8;
            lblStock.Text = "Stok:";
            // 
            // txtStock
            // 
            txtStock.Location = new Point(123, 166);
            txtStock.Margin = new Padding(3, 6, 3, 3);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(100, 27);
            txtStock.TabIndex = 9;
            // 
            // lblShelf
            // 
            lblShelf.AutoSize = true;
            lblShelf.Location = new Point(3, 210);
            lblShelf.Margin = new Padding(3, 10, 3, 0);
            lblShelf.Name = "lblShelf";
            lblShelf.Size = new Size(93, 20);
            lblShelf.TabIndex = 10;
            lblShelf.Text = "Raf Konumu:";
            // 
            // txtShelf
            // 
            txtShelf.Dock = DockStyle.Fill;
            txtShelf.Location = new Point(123, 206);
            txtShelf.Margin = new Padding(3, 6, 3, 3);
            txtShelf.Name = "txtShelf";
            txtShelf.Size = new Size(328, 27);
            txtShelf.TabIndex = 11;
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Location = new Point(3, 250);
            lblISBN.Margin = new Padding(3, 10, 3, 0);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(44, 20);
            lblISBN.TabIndex = 12;
            lblISBN.Text = "ISBN:";
            // 
            // txtISBN
            // 
            txtISBN.Dock = DockStyle.Fill;
            txtISBN.Location = new Point(123, 246);
            txtISBN.Margin = new Padding(3, 6, 3, 3);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(328, 27);
            txtISBN.TabIndex = 13;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(3, 290);
            lblSummary.Margin = new Padding(3, 10, 3, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(43, 20);
            lblSummary.TabIndex = 14;
            lblSummary.Text = "Özet:";
            // 
            // txtSummary
            // 
            txtSummary.Dock = DockStyle.Fill;
            txtSummary.Location = new Point(123, 286);
            txtSummary.Margin = new Padding(3, 6, 3, 3);
            txtSummary.Multiline = true;
            txtSummary.Name = "txtSummary";
            txtSummary.ScrollBars = ScrollBars.Vertical;
            txtSummary.Size = new Size(328, 115);
            txtSummary.TabIndex = 15;
            // 
            // buttonPanel
            // 
            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonPanel.Location = new Point(23, 483);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new Size(454, 44);
            buttonPanel.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(371, 6);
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
            btnCancel.Location = new Point(285, 6);
            btnCancel.Margin = new Padding(3, 6, 3, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Ýptal";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AddBookForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 550);
            Controls.Add(mainPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddBookForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kitap Ekle";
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
        private Label lblBookTitle;
        private TextBox txtTitle;
        private Label lblAuthor;
        private ComboBox cmbAuthor;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblYear;
        private TextBox txtYear;
        private Label lblStock;
        private TextBox txtStock;
        private Label lblShelf;
        private TextBox txtShelf;
        private Label lblISBN;
        private TextBox txtISBN;
        private Label lblSummary;
        private TextBox txtSummary;
        private FlowLayoutPanel buttonPanel;
        private Button btnSave;
        private Button btnCancel;
    }
}
