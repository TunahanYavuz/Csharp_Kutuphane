namespace Görsel_Programlama_Odev.Forms
{
    partial class AdminPanel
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
            dgvBooks = new DataGridView();
            bookActionPanel = new FlowLayoutPanel();
            btnAddBook = new Button();
            btnEditBook = new Button();
            btnDeleteBook = new Button();
            btnRefreshBooks = new Button();
            tabUsers = new TabPage();
            panelUsers = new TableLayoutPanel();
            userFilterPanel = new FlowLayoutPanel();
            lblRoleFilter = new Label();
            cmbRoleFilter = new ComboBox();
            btnRefreshUsers = new Button();
            dgvUsers = new DataGridView();
            userActionPanel = new FlowLayoutPanel();
            btnAddStaff = new Button();
            btnChangeRole = new Button();
            btnDeleteUser = new Button();
            tabReports = new TabPage();
            panelReports = new TableLayoutPanel();
            reportFilterPanel = new FlowLayoutPanel();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblEndDate = new Label();
            dtpEndDate = new DateTimePicker();
            btnLoadStatistics = new Button();
            btnRefreshReports = new Button();
            lblStatSummary = new Label();
            splitContainer = new SplitContainer();
            dgvMostBorrowed = new DataGridView();
            lblMostBorrowed = new Label();
            dgvStatistics = new DataGridView();
            lblStatistics = new Label();
            mainTableLayout.SuspendLayout();
            sidePanel.SuspendLayout();
            tabControl.SuspendLayout();
            tabBooks.SuspendLayout();
            panelBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            bookActionPanel.SuspendLayout();
            tabUsers.SuspendLayout();
            panelUsers.SuspendLayout();
            userFilterPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            userActionPanel.SuspendLayout();
            tabReports.SuspendLayout();
            panelReports.SuspendLayout();
            reportFilterPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMostBorrowed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStatistics).BeginInit();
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
            mainTableLayout.Size = new Size(1100, 650);
            mainTableLayout.TabIndex = 0;
            // 
            // sidePanel
            // 
            sidePanel.BackColor = Color.FromArgb(44, 62, 80);
            sidePanel.Controls.Add(btnLogout);
            sidePanel.Controls.Add(lblUserName);
            sidePanel.Controls.Add(lblTitle);
            sidePanel.Dock = DockStyle.Fill;
            sidePanel.Location = new Point(3, 3);
            sidePanel.Name = "sidePanel";
            sidePanel.Padding = new Padding(10);
            sidePanel.Size = new Size(194, 644);
            sidePanel.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(231, 76, 60);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(10, 594);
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
            lblUserName.Size = new Size(69, 23);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "Yönetici";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(10, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(181, 64);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Kütüphane\r\nYönetici Paneli";
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabBooks);
            tabControl.Controls.Add(tabUsers);
            tabControl.Controls.Add(tabReports);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(203, 3);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(894, 644);
            tabControl.TabIndex = 1;
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 
            // tabBooks
            // 
            tabBooks.Controls.Add(panelBooks);
            tabBooks.Location = new Point(4, 29);
            tabBooks.Name = "tabBooks";
            tabBooks.Padding = new Padding(10);
            tabBooks.Size = new Size(886, 611);
            tabBooks.TabIndex = 0;
            tabBooks.Text = "Kitap Yönetimi";
            tabBooks.UseVisualStyleBackColor = true;
            // 
            // panelBooks
            // 
            panelBooks.ColumnCount = 1;
            panelBooks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelBooks.Controls.Add(dgvBooks, 0, 0);
            panelBooks.Controls.Add(bookActionPanel, 0, 1);
            panelBooks.Dock = DockStyle.Fill;
            panelBooks.Location = new Point(10, 10);
            panelBooks.Name = "panelBooks";
            panelBooks.RowCount = 2;
            panelBooks.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelBooks.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelBooks.Size = new Size(866, 591);
            panelBooks.TabIndex = 0;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Dock = DockStyle.Fill;
            dgvBooks.Location = new Point(3, 3);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(860, 535);
            dgvBooks.TabIndex = 0;
            // 
            // bookActionPanel
            // 
            bookActionPanel.Controls.Add(btnAddBook);
            bookActionPanel.Controls.Add(btnEditBook);
            bookActionPanel.Controls.Add(btnDeleteBook);
            bookActionPanel.Controls.Add(btnRefreshBooks);
            bookActionPanel.Dock = DockStyle.Fill;
            bookActionPanel.Location = new Point(3, 544);
            bookActionPanel.Name = "bookActionPanel";
            bookActionPanel.Size = new Size(860, 44);
            bookActionPanel.TabIndex = 1;
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.FromArgb(46, 204, 113);
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.ForeColor = Color.White;
            btnAddBook.Location = new Point(3, 6);
            btnAddBook.Margin = new Padding(3, 6, 3, 3);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(100, 35);
            btnAddBook.TabIndex = 0;
            btnAddBook.Text = "Kitap Ekle";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnEditBook
            // 
            btnEditBook.BackColor = Color.FromArgb(52, 152, 219);
            btnEditBook.FlatStyle = FlatStyle.Flat;
            btnEditBook.ForeColor = Color.White;
            btnEditBook.Location = new Point(109, 6);
            btnEditBook.Margin = new Padding(3, 6, 3, 3);
            btnEditBook.Name = "btnEditBook";
            btnEditBook.Size = new Size(100, 35);
            btnEditBook.TabIndex = 1;
            btnEditBook.Text = "Düzenle";
            btnEditBook.UseVisualStyleBackColor = false;
            btnEditBook.Click += btnEditBook_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.BackColor = Color.FromArgb(231, 76, 60);
            btnDeleteBook.FlatStyle = FlatStyle.Flat;
            btnDeleteBook.ForeColor = Color.White;
            btnDeleteBook.Location = new Point(215, 6);
            btnDeleteBook.Margin = new Padding(3, 6, 3, 3);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(100, 35);
            btnDeleteBook.TabIndex = 2;
            btnDeleteBook.Text = "Sil";
            btnDeleteBook.UseVisualStyleBackColor = false;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnRefreshBooks
            // 
            btnRefreshBooks.BackColor = Color.FromArgb(149, 165, 166);
            btnRefreshBooks.FlatStyle = FlatStyle.Flat;
            btnRefreshBooks.ForeColor = Color.White;
            btnRefreshBooks.Location = new Point(321, 6);
            btnRefreshBooks.Margin = new Padding(3, 6, 3, 3);
            btnRefreshBooks.Name = "btnRefreshBooks";
            btnRefreshBooks.Size = new Size(80, 35);
            btnRefreshBooks.TabIndex = 3;
            btnRefreshBooks.Text = "Yenile";
            btnRefreshBooks.UseVisualStyleBackColor = false;
            btnRefreshBooks.Click += btnRefreshBooks_Click;
            // 
            // tabUsers
            // 
            tabUsers.Controls.Add(panelUsers);
            tabUsers.Location = new Point(4, 29);
            tabUsers.Name = "tabUsers";
            tabUsers.Padding = new Padding(10);
            tabUsers.Size = new Size(886, 611);
            tabUsers.TabIndex = 1;
            tabUsers.Text = "Kullanýcý Yönetimi";
            tabUsers.UseVisualStyleBackColor = true;
            // 
            // panelUsers
            // 
            panelUsers.ColumnCount = 1;
            panelUsers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelUsers.Controls.Add(userFilterPanel, 0, 0);
            panelUsers.Controls.Add(dgvUsers, 0, 1);
            panelUsers.Controls.Add(userActionPanel, 0, 2);
            panelUsers.Dock = DockStyle.Fill;
            panelUsers.Location = new Point(10, 10);
            panelUsers.Name = "panelUsers";
            panelUsers.RowCount = 3;
            panelUsers.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelUsers.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelUsers.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelUsers.Size = new Size(866, 591);
            panelUsers.TabIndex = 0;
            // 
            // userFilterPanel
            // 
            userFilterPanel.Controls.Add(lblRoleFilter);
            userFilterPanel.Controls.Add(cmbRoleFilter);
            userFilterPanel.Controls.Add(btnRefreshUsers);
            userFilterPanel.Dock = DockStyle.Fill;
            userFilterPanel.Location = new Point(3, 3);
            userFilterPanel.Name = "userFilterPanel";
            userFilterPanel.Size = new Size(860, 44);
            userFilterPanel.TabIndex = 0;
            // 
            // lblRoleFilter
            // 
            lblRoleFilter.AutoSize = true;
            lblRoleFilter.Location = new Point(3, 14);
            lblRoleFilter.Margin = new Padding(3, 14, 3, 0);
            lblRoleFilter.Name = "lblRoleFilter";
            lblRoleFilter.Size = new Size(34, 20);
            lblRoleFilter.TabIndex = 0;
            lblRoleFilter.Text = "Rol:";
            // 
            // cmbRoleFilter
            // 
            cmbRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoleFilter.FormattingEnabled = true;
            cmbRoleFilter.Location = new Point(43, 10);
            cmbRoleFilter.Margin = new Padding(3, 10, 3, 3);
            cmbRoleFilter.Name = "cmbRoleFilter";
            cmbRoleFilter.Size = new Size(150, 28);
            cmbRoleFilter.TabIndex = 1;
            cmbRoleFilter.SelectedIndexChanged += cmbRoleFilter_SelectedIndexChanged;
            // 
            // btnRefreshUsers
            // 
            btnRefreshUsers.BackColor = Color.FromArgb(41, 128, 185);
            btnRefreshUsers.FlatStyle = FlatStyle.Flat;
            btnRefreshUsers.ForeColor = Color.White;
            btnRefreshUsers.Location = new Point(199, 6);
            btnRefreshUsers.Margin = new Padding(3, 6, 3, 3);
            btnRefreshUsers.Name = "btnRefreshUsers";
            btnRefreshUsers.Size = new Size(80, 35);
            btnRefreshUsers.TabIndex = 2;
            btnRefreshUsers.Text = "Yenile";
            btnRefreshUsers.UseVisualStyleBackColor = false;
            btnRefreshUsers.Click += btnRefreshUsers_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(3, 53);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(860, 485);
            dgvUsers.TabIndex = 1;
            // 
            // userActionPanel
            // 
            userActionPanel.Controls.Add(btnAddStaff);
            userActionPanel.Controls.Add(btnChangeRole);
            userActionPanel.Controls.Add(btnDeleteUser);
            userActionPanel.Dock = DockStyle.Fill;
            userActionPanel.Location = new Point(3, 544);
            userActionPanel.Name = "userActionPanel";
            userActionPanel.Size = new Size(860, 44);
            userActionPanel.TabIndex = 2;
            // 
            // btnAddStaff
            // 
            btnAddStaff.BackColor = Color.FromArgb(46, 204, 113);
            btnAddStaff.FlatStyle = FlatStyle.Flat;
            btnAddStaff.ForeColor = Color.White;
            btnAddStaff.Location = new Point(3, 6);
            btnAddStaff.Margin = new Padding(3, 6, 3, 3);
            btnAddStaff.Name = "btnAddStaff";
            btnAddStaff.Size = new Size(120, 35);
            btnAddStaff.TabIndex = 0;
            btnAddStaff.Text = "Personel Ekle";
            btnAddStaff.UseVisualStyleBackColor = false;
            btnAddStaff.Click += btnAddStaff_Click;
            // 
            // btnChangeRole
            // 
            btnChangeRole.BackColor = Color.FromArgb(52, 152, 219);
            btnChangeRole.FlatStyle = FlatStyle.Flat;
            btnChangeRole.ForeColor = Color.White;
            btnChangeRole.Location = new Point(129, 6);
            btnChangeRole.Margin = new Padding(3, 6, 3, 3);
            btnChangeRole.Name = "btnChangeRole";
            btnChangeRole.Size = new Size(100, 35);
            btnChangeRole.TabIndex = 1;
            btnChangeRole.Text = "Rol Deðiþtir";
            btnChangeRole.UseVisualStyleBackColor = false;
            btnChangeRole.Click += btnChangeRole_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.BackColor = Color.FromArgb(231, 76, 60);
            btnDeleteUser.FlatStyle = FlatStyle.Flat;
            btnDeleteUser.ForeColor = Color.White;
            btnDeleteUser.Location = new Point(235, 6);
            btnDeleteUser.Margin = new Padding(3, 6, 3, 3);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(100, 35);
            btnDeleteUser.TabIndex = 2;
            btnDeleteUser.Text = "Sil";
            btnDeleteUser.UseVisualStyleBackColor = false;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // tabReports
            // 
            tabReports.Controls.Add(panelReports);
            tabReports.Location = new Point(4, 29);
            tabReports.Name = "tabReports";
            tabReports.Padding = new Padding(10);
            tabReports.Size = new Size(886, 611);
            tabReports.TabIndex = 2;
            tabReports.Text = "Raporlar";
            tabReports.UseVisualStyleBackColor = true;
            // 
            // panelReports
            // 
            panelReports.ColumnCount = 1;
            panelReports.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelReports.Controls.Add(reportFilterPanel, 0, 0);
            panelReports.Controls.Add(splitContainer, 0, 1);
            panelReports.Dock = DockStyle.Fill;
            panelReports.Location = new Point(10, 10);
            panelReports.Name = "panelReports";
            panelReports.RowCount = 2;
            panelReports.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelReports.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelReports.Size = new Size(866, 591);
            panelReports.TabIndex = 0;
            // 
            // reportFilterPanel
            // 
            reportFilterPanel.Controls.Add(lblStartDate);
            reportFilterPanel.Controls.Add(dtpStartDate);
            reportFilterPanel.Controls.Add(lblEndDate);
            reportFilterPanel.Controls.Add(dtpEndDate);
            reportFilterPanel.Controls.Add(btnLoadStatistics);
            reportFilterPanel.Controls.Add(btnRefreshReports);
            reportFilterPanel.Controls.Add(lblStatSummary);
            reportFilterPanel.Dock = DockStyle.Fill;
            reportFilterPanel.Location = new Point(3, 3);
            reportFilterPanel.Name = "reportFilterPanel";
            reportFilterPanel.Size = new Size(860, 44);
            reportFilterPanel.TabIndex = 0;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(3, 14);
            lblStartDate.Margin = new Padding(3, 14, 3, 0);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(75, 20);
            lblStartDate.TabIndex = 0;
            lblStartDate.Text = "Baþlangýç:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(84, 10);
            dtpStartDate.Margin = new Padding(3, 10, 3, 3);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(110, 27);
            dtpStartDate.TabIndex = 1;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(200, 14);
            lblEndDate.Margin = new Padding(3, 14, 3, 0);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(40, 20);
            lblEndDate.TabIndex = 2;
            lblEndDate.Text = "Bitiþ:";
            // 
            // dtpEndDate
            // 
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(246, 10);
            dtpEndDate.Margin = new Padding(3, 10, 3, 3);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(110, 27);
            dtpEndDate.TabIndex = 3;
            // 
            // btnLoadStatistics
            // 
            btnLoadStatistics.BackColor = Color.FromArgb(41, 128, 185);
            btnLoadStatistics.FlatStyle = FlatStyle.Flat;
            btnLoadStatistics.ForeColor = Color.White;
            btnLoadStatistics.Location = new Point(362, 6);
            btnLoadStatistics.Margin = new Padding(3, 6, 3, 3);
            btnLoadStatistics.Name = "btnLoadStatistics";
            btnLoadStatistics.Size = new Size(100, 35);
            btnLoadStatistics.TabIndex = 4;
            btnLoadStatistics.Text = "Ýstatistik Yükle";
            btnLoadStatistics.UseVisualStyleBackColor = false;
            btnLoadStatistics.Click += btnLoadStatistics_Click;
            // 
            // btnRefreshReports
            // 
            btnRefreshReports.BackColor = Color.FromArgb(149, 165, 166);
            btnRefreshReports.FlatStyle = FlatStyle.Flat;
            btnRefreshReports.ForeColor = Color.White;
            btnRefreshReports.Location = new Point(468, 6);
            btnRefreshReports.Margin = new Padding(3, 6, 3, 3);
            btnRefreshReports.Name = "btnRefreshReports";
            btnRefreshReports.Size = new Size(80, 35);
            btnRefreshReports.TabIndex = 5;
            btnRefreshReports.Text = "Yenile";
            btnRefreshReports.UseVisualStyleBackColor = false;
            btnRefreshReports.Click += btnRefreshReports_Click;
            // 
            // lblStatSummary
            // 
            lblStatSummary.AutoSize = true;
            lblStatSummary.Location = new Point(554, 14);
            lblStatSummary.Margin = new Padding(3, 14, 3, 0);
            lblStatSummary.Name = "lblStatSummary";
            lblStatSummary.Size = new Size(0, 20);
            lblStatSummary.TabIndex = 6;
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(3, 53);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(dgvMostBorrowed);
            splitContainer.Panel1.Controls.Add(lblMostBorrowed);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(dgvStatistics);
            splitContainer.Panel2.Controls.Add(lblStatistics);
            splitContainer.Size = new Size(860, 535);
            splitContainer.SplitterDistance = 421;
            splitContainer.TabIndex = 1;
            // 
            // dgvMostBorrowed
            // 
            dgvMostBorrowed.AllowUserToAddRows = false;
            dgvMostBorrowed.AllowUserToDeleteRows = false;
            dgvMostBorrowed.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMostBorrowed.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMostBorrowed.Dock = DockStyle.Fill;
            dgvMostBorrowed.Location = new Point(0, 35);
            dgvMostBorrowed.Name = "dgvMostBorrowed";
            dgvMostBorrowed.ReadOnly = true;
            dgvMostBorrowed.RowHeadersWidth = 51;
            dgvMostBorrowed.Size = new Size(421, 500);
            dgvMostBorrowed.TabIndex = 1;
            // 
            // lblMostBorrowed
            // 
            lblMostBorrowed.AutoSize = true;
            lblMostBorrowed.Dock = DockStyle.Top;
            lblMostBorrowed.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMostBorrowed.Location = new Point(0, 0);
            lblMostBorrowed.Name = "lblMostBorrowed";
            lblMostBorrowed.Padding = new Padding(0, 5, 0, 5);
            lblMostBorrowed.Size = new Size(274, 35);
            lblMostBorrowed.TabIndex = 0;
            lblMostBorrowed.Text = "En Çok Ödünç Alýnan Kitaplar";
            // 
            // dgvStatistics
            // 
            dgvStatistics.AllowUserToAddRows = false;
            dgvStatistics.AllowUserToDeleteRows = false;
            dgvStatistics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStatistics.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStatistics.Dock = DockStyle.Fill;
            dgvStatistics.Location = new Point(0, 35);
            dgvStatistics.Name = "dgvStatistics";
            dgvStatistics.ReadOnly = true;
            dgvStatistics.RowHeadersWidth = 51;
            dgvStatistics.Size = new Size(435, 500);
            dgvStatistics.TabIndex = 1;
            // 
            // lblStatistics
            // 
            lblStatistics.AutoSize = true;
            lblStatistics.Dock = DockStyle.Top;
            lblStatistics.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStatistics.Location = new Point(0, 0);
            lblStatistics.Name = "lblStatistics";
            lblStatistics.Padding = new Padding(0, 5, 0, 5);
            lblStatistics.Size = new Size(178, 35);
            lblStatistics.TabIndex = 0;
            lblStatistics.Text = "Ödünç Ýstatistikleri";
            // 
            // AdminPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 650);
            Controls.Add(mainTableLayout);
            MinimumSize = new Size(1000, 600);
            Name = "AdminPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yönetici Paneli - Kütüphane Yönetim Sistemi";
            Load += AdminPanel_Load;
            mainTableLayout.ResumeLayout(false);
            sidePanel.ResumeLayout(false);
            sidePanel.PerformLayout();
            tabControl.ResumeLayout(false);
            tabBooks.ResumeLayout(false);
            panelBooks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            bookActionPanel.ResumeLayout(false);
            tabUsers.ResumeLayout(false);
            panelUsers.ResumeLayout(false);
            userFilterPanel.ResumeLayout(false);
            userFilterPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            userActionPanel.ResumeLayout(false);
            tabReports.ResumeLayout(false);
            panelReports.ResumeLayout(false);
            reportFilterPanel.ResumeLayout(false);
            reportFilterPanel.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel1.PerformLayout();
            splitContainer.Panel2.ResumeLayout(false);
            splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMostBorrowed).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStatistics).EndInit();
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
        private TabPage tabUsers;
        private TabPage tabReports;
        private TableLayoutPanel panelBooks;
        private DataGridView dgvBooks;
        private FlowLayoutPanel bookActionPanel;
        private Button btnAddBook;
        private Button btnEditBook;
        private Button btnDeleteBook;
        private Button btnRefreshBooks;
        private TableLayoutPanel panelUsers;
        private FlowLayoutPanel userFilterPanel;
        private Label lblRoleFilter;
        private ComboBox cmbRoleFilter;
        private Button btnRefreshUsers;
        private DataGridView dgvUsers;
        private FlowLayoutPanel userActionPanel;
        private Button btnAddStaff;
        private Button btnChangeRole;
        private Button btnDeleteUser;
        private TableLayoutPanel panelReports;
        private FlowLayoutPanel reportFilterPanel;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Button btnLoadStatistics;
        private Button btnRefreshReports;
        private Label lblStatSummary;
        private SplitContainer splitContainer;
        private Label lblMostBorrowed;
        private DataGridView dgvMostBorrowed;
        private Label lblStatistics;
        private DataGridView dgvStatistics;
    }
}
