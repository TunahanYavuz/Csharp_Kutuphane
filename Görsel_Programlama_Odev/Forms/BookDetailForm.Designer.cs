namespace Görsel_Programlama_Odev.Forms
{
    partial class BookDetailForm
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
            infoPanel = new TableLayoutPanel();
            lblAuthor = new Label();
            lblCategory = new Label();
            lblYear = new Label();
            lblStock = new Label();
            lblShelf = new Label();
            lblISBN = new Label();
            summaryPanel = new Panel();
            txtSummary = new TextBox();
            lblSummaryTitle = new Label();
            buttonPanel = new FlowLayoutPanel();
            btnClose = new Button();
            mainPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            infoPanel.SuspendLayout();
            summaryPanel.SuspendLayout();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.ColumnCount = 1;
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainPanel.Controls.Add(headerPanel, 0, 0);
            mainPanel.Controls.Add(infoPanel, 0, 1);
            mainPanel.Controls.Add(summaryPanel, 0, 2);
            mainPanel.Controls.Add(buttonPanel, 0, 3);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(20);
            mainPanel.RowCount = 4;
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            mainPanel.Size = new Size(500, 450);
            mainPanel.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(52, 73, 94);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(23, 23);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(454, 54);
            headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(10);
            lblTitle.Size = new Size(454, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Kitap Adý";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // infoPanel
            // 
            infoPanel.ColumnCount = 2;
            infoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            infoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            infoPanel.Controls.Add(lblAuthor, 0, 0);
            infoPanel.Controls.Add(lblCategory, 1, 0);
            infoPanel.Controls.Add(lblYear, 0, 1);
            infoPanel.Controls.Add(lblStock, 1, 1);
            infoPanel.Controls.Add(lblShelf, 0, 2);
            infoPanel.Controls.Add(lblISBN, 1, 2);
            infoPanel.Dock = DockStyle.Fill;
            infoPanel.Location = new Point(23, 83);
            infoPanel.Name = "infoPanel";
            infoPanel.RowCount = 3;
            infoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            infoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            infoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            infoPanel.Size = new Size(454, 144);
            infoPanel.TabIndex = 1;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 10F);
            lblAuthor.Location = new Point(3, 10);
            lblAuthor.Margin = new Padding(3, 10, 3, 0);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(47, 19);
            lblAuthor.TabIndex = 0;
            lblAuthor.Text = "Yazar:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.Location = new Point(230, 10);
            lblCategory.Margin = new Padding(3, 10, 3, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(66, 19);
            lblCategory.TabIndex = 1;
            lblCategory.Text = "Kategori:";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Segoe UI", 10F);
            lblYear.Location = new Point(3, 58);
            lblYear.Margin = new Padding(3, 10, 3, 0);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(68, 19);
            lblYear.TabIndex = 2;
            lblYear.Text = "Yayýn Yýlý:";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStock.Location = new Point(230, 58);
            lblStock.Margin = new Padding(3, 10, 3, 0);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(42, 19);
            lblStock.TabIndex = 3;
            lblStock.Text = "Stok:";
            // 
            // lblShelf
            // 
            lblShelf.AutoSize = true;
            lblShelf.Font = new Font("Segoe UI", 10F);
            lblShelf.Location = new Point(3, 106);
            lblShelf.Margin = new Padding(3, 10, 3, 0);
            lblShelf.Name = "lblShelf";
            lblShelf.Size = new Size(88, 19);
            lblShelf.TabIndex = 4;
            lblShelf.Text = "Raf Konumu:";
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Font = new Font("Segoe UI", 10F);
            lblISBN.Location = new Point(230, 106);
            lblISBN.Margin = new Padding(3, 10, 3, 0);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(43, 19);
            lblISBN.TabIndex = 5;
            lblISBN.Text = "ISBN:";
            // 
            // summaryPanel
            // 
            summaryPanel.Controls.Add(txtSummary);
            summaryPanel.Controls.Add(lblSummaryTitle);
            summaryPanel.Dock = DockStyle.Fill;
            summaryPanel.Location = new Point(23, 233);
            summaryPanel.Name = "summaryPanel";
            summaryPanel.Size = new Size(454, 144);
            summaryPanel.TabIndex = 2;
            // 
            // txtSummary
            // 
            txtSummary.Dock = DockStyle.Fill;
            txtSummary.Location = new Point(0, 25);
            txtSummary.Multiline = true;
            txtSummary.Name = "txtSummary";
            txtSummary.ReadOnly = true;
            txtSummary.ScrollBars = ScrollBars.Vertical;
            txtSummary.Size = new Size(454, 119);
            txtSummary.TabIndex = 1;
            // 
            // lblSummaryTitle
            // 
            lblSummaryTitle.AutoSize = true;
            lblSummaryTitle.Dock = DockStyle.Top;
            lblSummaryTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummaryTitle.Location = new Point(0, 0);
            lblSummaryTitle.Margin = new Padding(3, 0, 3, 5);
            lblSummaryTitle.Name = "lblSummaryTitle";
            lblSummaryTitle.Padding = new Padding(0, 0, 0, 6);
            lblSummaryTitle.Size = new Size(43, 25);
            lblSummaryTitle.TabIndex = 0;
            lblSummaryTitle.Text = "Özet";
            // 
            // buttonPanel
            // 
            buttonPanel.Controls.Add(btnClose);
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonPanel.Location = new Point(23, 383);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new Size(454, 44);
            buttonPanel.TabIndex = 3;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(52, 73, 94);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(371, 6);
            btnClose.Margin = new Padding(3, 6, 3, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(80, 35);
            btnClose.TabIndex = 0;
            btnClose.Text = "Kapat";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // BookDetailForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 450);
            Controls.Add(mainPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BookDetailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kitap Detayý";
            mainPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            infoPanel.ResumeLayout(false);
            infoPanel.PerformLayout();
            summaryPanel.ResumeLayout(false);
            summaryPanel.PerformLayout();
            buttonPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainPanel;
        private Panel headerPanel;
        private Label lblTitle;
        private TableLayoutPanel infoPanel;
        private Label lblAuthor;
        private Label lblCategory;
        private Label lblYear;
        private Label lblStock;
        private Label lblShelf;
        private Label lblISBN;
        private Panel summaryPanel;
        private Label lblSummaryTitle;
        private TextBox txtSummary;
        private FlowLayoutPanel buttonPanel;
        private Button btnClose;
    }
}
