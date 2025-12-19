namespace Görsel_Programlama_Odev.Forms
{
    partial class StudentPanel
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
            mainTableLayout = new TableLayoutPanel();
            sidePanel = new Panel();
            btnLogout = new Button();
            lblUserName = new Label();
            lblTitle = new Label();
            tabControl = new TabControl();
            tabBooks = new TabPage();
            panelBooks = new TableLayoutPanel();
            filterPanel = new FlowLayoutPanel();
            txtSearch = new TextBox();
            cmbCategory = new ComboBox();
            txtYear = new TextBox();
            btnSearch = new Button();
            btnClearFilter = new Button();
            dgvBooks = new DataGridView();
            bookActionPanel = new FlowLayoutPanel();
            btnViewDetails = new Button();
            btnBorrowRequest = new Button();
            tabMyBorrows = new TabPage();
            panelBorrows = new TableLayoutPanel();
            dgvMyBorrows = new DataGridView();
            borrowActionPanel = new FlowLayoutPanel();
            btnRefreshBorrows = new Button();
            mainTableLayout.SuspendLayout();
            sidePanel.SuspendLayout();
            tabControl.SuspendLayout();
            tabBooks.SuspendLayout();
            panelBooks.SuspendLayout();
            filterPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            bookActionPanel.SuspendLayout();
            tabMyBorrows.SuspendLayout();
            panelBorrows.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyBorrows).BeginInit();
            borrowActionPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainTableLayout
            // 
            mainTableLayout.ColumnCount = 2;
            mainTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            mainTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainTableLayout.Controls.Add(sidePanel, 0, 0);
            mainTableLayout.Controls.Add(tabControl, 1, 0);
            mainTableLayout.Dock = DockStyle.Fill;
            mainTableLayout.Location = new Point(0, 0);
            mainTableLayout.Name = "mainTableLayout";
            mainTableLayout.RowCount = 1;
            mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTableLayout.Size = new Size(1000, 600);
            mainTableLayout.TabIndex = 0;
            // 
            // sidePanel
            // 
            sidePanel.BackColor = Color.FromArgb(52, 73, 94);
            sidePanel.Controls.Add(btnLogout);
            sidePanel.Controls.Add(lblUserName);
            sidePanel.Controls.Add(lblTitle);
            sidePanel.Dock = DockStyle.Fill;
            sidePanel.Location = new Point(3, 3);
            sidePanel.Name = "sidePanel";
            sidePanel.Padding = new Padding(10);
            sidePanel.Size = new Size(194, 594);
            sidePanel.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(231, 76, 60);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(10, 544);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(174, 40);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Çýkýþ Yap";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 10F);
            lblUserName.ForeColor = Color.LightGray;
            lblUserName.Location = new Point(10, 80);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(65, 19);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "Öðrenci";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(10, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(154, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Kütüphane\r\nÖðrenci Paneli";
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabBooks);
            tabControl.Controls.Add(tabMyBorrows);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(206, 3);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(791, 594);
            tabControl.TabIndex = 1;
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 
            // tabBooks
            // 
            tabBooks.Controls.Add(panelBooks);
            tabBooks.Location = new Point(4, 29);
            tabBooks.Name = "tabBooks";
            tabBooks.Padding = new Padding(10);
            tabBooks.Size = new Size(783, 561);
            tabBooks.TabIndex = 0;
            tabBooks.Text = "Kitap Ara";
            tabBooks.UseVisualStyleBackColor = true;
            // 
            // panelBooks
            // 
            panelBooks.ColumnCount = 1;
            panelBooks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelBooks.Controls.Add(filterPanel, 0, 0);
            panelBooks.Controls.Add(dgvBooks, 0, 1);
            panelBooks.Controls.Add(bookActionPanel, 0, 2);
            panelBooks.Dock = DockStyle.Fill;
            panelBooks.Location = new Point(10, 10);
            panelBooks.Name = "panelBooks";
            panelBooks.RowCount = 3;
            panelBooks.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelBooks.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelBooks.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelBooks.Size = new Size(763, 541);
            panelBooks.TabIndex = 0;
            // 
            // filterPanel
            // 
            filterPanel.Controls.Add(txtSearch);
            filterPanel.Controls.Add(cmbCategory);
            filterPanel.Controls.Add(txtYear);
            filterPanel.Controls.Add(btnSearch);
            filterPanel.Controls.Add(btnClearFilter);
            filterPanel.Dock = DockStyle.Fill;
            filterPanel.Location = new Point(3, 3);
            filterPanel.Name = "filterPanel";
            filterPanel.Size = new Size(757, 44);
            filterPanel.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(3, 10);
            txtSearch.Margin = new Padding(3, 10, 3, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Kitap veya yazar ara...";
            txtSearch.Size = new Size(200, 27);
            txtSearch.TabIndex = 0;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(209, 10);
            cmbCategory.Margin = new Padding(3, 10, 3, 3);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(150, 28);
            cmbCategory.TabIndex = 1;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(365, 10);
            txtYear.Margin = new Padding(3, 10, 3, 3);
            txtYear.Name = "txtYear";
            txtYear.PlaceholderText = "Yayýn Yýlý";
            txtYear.Size = new Size(80, 27);
            txtYear.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(41, 128, 185);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(451, 6);
            btnSearch.Margin = new Padding(3, 6, 3, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 35);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Ara";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClearFilter
            // 
            btnClearFilter.BackColor = Color.FromArgb(149, 165, 166);
            btnClearFilter.FlatStyle = FlatStyle.Flat;
            btnClearFilter.ForeColor = Color.White;
            btnClearFilter.Location = new Point(537, 6);
            btnClearFilter.Margin = new Padding(3, 6, 3, 3);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(80, 35);
            btnClearFilter.TabIndex = 4;
            btnClearFilter.Text = "Temizle";
            btnClearFilter.UseVisualStyleBackColor = false;
            btnClearFilter.Click += btnClearFilter_Click;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Dock = DockStyle.Fill;
            dgvBooks.Location = new Point(3, 53);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(757, 435);
            dgvBooks.TabIndex = 1;
            // 
            // bookActionPanel
            // 
            bookActionPanel.Controls.Add(btnViewDetails);
            bookActionPanel.Controls.Add(btnBorrowRequest);
            bookActionPanel.Dock = DockStyle.Fill;
            bookActionPanel.FlowDirection = FlowDirection.RightToLeft;
            bookActionPanel.Location = new Point(3, 494);
            bookActionPanel.Name = "bookActionPanel";
            bookActionPanel.Size = new Size(757, 44);
            bookActionPanel.TabIndex = 2;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.FromArgb(52, 152, 219);
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.ForeColor = Color.White;
            btnViewDetails.Location = new Point(644, 6);
            btnViewDetails.Margin = new Padding(3, 6, 3, 3);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(110, 35);
            btnViewDetails.TabIndex = 0;
            btnViewDetails.Text = "Detay Görüntüle";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // btnBorrowRequest
            // 
            btnBorrowRequest.BackColor = Color.FromArgb(46, 204, 113);
            btnBorrowRequest.FlatStyle = FlatStyle.Flat;
            btnBorrowRequest.ForeColor = Color.White;
            btnBorrowRequest.Location = new Point(518, 6);
            btnBorrowRequest.Margin = new Padding(3, 6, 3, 3);
            btnBorrowRequest.Name = "btnBorrowRequest";
            btnBorrowRequest.Size = new Size(120, 35);
            btnBorrowRequest.TabIndex = 1;
            btnBorrowRequest.Text = "Ödünç Talep Et";
            btnBorrowRequest.UseVisualStyleBackColor = false;
            btnBorrowRequest.Click += btnBorrowRequest_Click;
            // 
            // tabMyBorrows
            // 
            tabMyBorrows.Controls.Add(panelBorrows);
            tabMyBorrows.Location = new Point(4, 29);
            tabMyBorrows.Name = "tabMyBorrows";
            tabMyBorrows.Padding = new Padding(10);
            tabMyBorrows.Size = new Size(783, 561);
            tabMyBorrows.TabIndex = 1;
            tabMyBorrows.Text = "Ödünç Taleplerim";
            tabMyBorrows.UseVisualStyleBackColor = true;
            // 
            // panelBorrows
            // 
            panelBorrows.ColumnCount = 1;
            panelBorrows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelBorrows.Controls.Add(dgvMyBorrows, 0, 0);
            panelBorrows.Controls.Add(borrowActionPanel, 0, 1);
            panelBorrows.Dock = DockStyle.Fill;
            panelBorrows.Location = new Point(10, 10);
            panelBorrows.Name = "panelBorrows";
            panelBorrows.RowCount = 2;
            panelBorrows.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelBorrows.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelBorrows.Size = new Size(763, 541);
            panelBorrows.TabIndex = 0;
            // 
            // dgvMyBorrows
            // 
            dgvMyBorrows.AllowUserToAddRows = false;
            dgvMyBorrows.AllowUserToDeleteRows = false;
            dgvMyBorrows.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyBorrows.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyBorrows.Dock = DockStyle.Fill;
            dgvMyBorrows.Location = new Point(3, 3);
            dgvMyBorrows.MultiSelect = false;
            dgvMyBorrows.Name = "dgvMyBorrows";
            dgvMyBorrows.ReadOnly = true;
            dgvMyBorrows.RowHeadersWidth = 51;
            dgvMyBorrows.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyBorrows.Size = new Size(757, 485);
            dgvMyBorrows.TabIndex = 0;
            // 
            // borrowActionPanel
            // 
            borrowActionPanel.Controls.Add(btnRefreshBorrows);
            borrowActionPanel.Dock = DockStyle.Fill;
            borrowActionPanel.FlowDirection = FlowDirection.RightToLeft;
            borrowActionPanel.Location = new Point(3, 494);
            borrowActionPanel.Name = "borrowActionPanel";
            borrowActionPanel.Size = new Size(757, 44);
            borrowActionPanel.TabIndex = 1;
            // 
            // btnRefreshBorrows
            // 
            btnRefreshBorrows.BackColor = Color.FromArgb(41, 128, 185);
            btnRefreshBorrows.FlatStyle = FlatStyle.Flat;
            btnRefreshBorrows.ForeColor = Color.White;
            btnRefreshBorrows.Location = new Point(674, 6);
            btnRefreshBorrows.Margin = new Padding(3, 6, 3, 3);
            btnRefreshBorrows.Name = "btnRefreshBorrows";
            btnRefreshBorrows.Size = new Size(80, 35);
            btnRefreshBorrows.TabIndex = 0;
            btnRefreshBorrows.Text = "Yenile";
            btnRefreshBorrows.UseVisualStyleBackColor = false;
            btnRefreshBorrows.Click += btnRefreshBorrows_Click;
            // 
            // StudentPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(mainTableLayout);
            MinimumSize = new Size(900, 500);
            Name = "StudentPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Öðrenci Paneli - Kütüphane Yönetim Sistemi";
            mainTableLayout.ResumeLayout(false);
            sidePanel.ResumeLayout(false);
            sidePanel.PerformLayout();
            tabControl.ResumeLayout(false);
            tabBooks.ResumeLayout(false);
            panelBooks.ResumeLayout(false);
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            bookActionPanel.ResumeLayout(false);
            tabMyBorrows.ResumeLayout(false);
            panelBorrows.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMyBorrows).EndInit();
            borrowActionPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainTableLayout;
        private Panel sidePanel;
        private Label lblTitle;
        private Label lblUserName;
        private Button btnLogout;
        private TabControl tabControl;
        private TabPage tabBooks;
        private TabPage tabMyBorrows;
        private TableLayoutPanel panelBooks;
        private FlowLayoutPanel filterPanel;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private TextBox txtYear;
        private Button btnSearch;
        private Button btnClearFilter;
        private DataGridView dgvBooks;
        private FlowLayoutPanel bookActionPanel;
        private Button btnViewDetails;
        private Button btnBorrowRequest;
        private TableLayoutPanel panelBorrows;
        private DataGridView dgvMyBorrows;
        private FlowLayoutPanel borrowActionPanel;
        private Button btnRefreshBorrows;
    }
}
