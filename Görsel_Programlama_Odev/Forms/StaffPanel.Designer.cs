namespace Görsel_Programlama_Odev.Forms
{
    partial class StaffPanel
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
            tabRequests = new TabPage();
            panelRequests = new TableLayoutPanel();
            filterPanel = new FlowLayoutPanel();
            lblFilter = new Label();
            cmbStatusFilter = new ComboBox();
            btnRefresh = new Button();
            lblRequestCount = new Label();
            dgvRequests = new DataGridView();
            actionPanel = new FlowLayoutPanel();
            btnApprove = new Button();
            btnDeliver = new Button();
            btnReturn = new Button();
            tabDailySummary = new TabPage();
            panelSummary = new TableLayoutPanel();
            summaryCardsPanel = new FlowLayoutPanel();
            cardDelivered = new Panel();
            lblDeliveredToday = new Label();
            cardReturned = new Panel();
            lblReturnedToday = new Label();
            cardOverdue = new Panel();
            lblOverdue = new Label();
            lblOverdueTitle = new Label();
            dgvOverdue = new DataGridView();
            mainTableLayout.SuspendLayout();
            sidePanel.SuspendLayout();
            tabControl.SuspendLayout();
            tabRequests.SuspendLayout();
            panelRequests.SuspendLayout();
            filterPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            actionPanel.SuspendLayout();
            tabDailySummary.SuspendLayout();
            panelSummary.SuspendLayout();
            summaryCardsPanel.SuspendLayout();
            cardDelivered.SuspendLayout();
            cardReturned.SuspendLayout();
            cardOverdue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOverdue).BeginInit();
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
            sidePanel.BackColor = Color.FromArgb(44, 62, 80);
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
            lblUserName.Size = new Size(62, 19);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "Personel";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(10, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(159, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Kütüphane\r\nPersonel Paneli";
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabRequests);
            tabControl.Controls.Add(tabDailySummary);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(206, 3);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(791, 594);
            tabControl.TabIndex = 1;
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 
            // tabRequests
            // 
            tabRequests.Controls.Add(panelRequests);
            tabRequests.Location = new Point(4, 29);
            tabRequests.Name = "tabRequests";
            tabRequests.Padding = new Padding(10);
            tabRequests.Size = new Size(783, 561);
            tabRequests.TabIndex = 0;
            tabRequests.Text = "Ödünç Talepleri";
            tabRequests.UseVisualStyleBackColor = true;
            // 
            // panelRequests
            // 
            panelRequests.ColumnCount = 1;
            panelRequests.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelRequests.Controls.Add(filterPanel, 0, 0);
            panelRequests.Controls.Add(dgvRequests, 0, 1);
            panelRequests.Controls.Add(actionPanel, 0, 2);
            panelRequests.Dock = DockStyle.Fill;
            panelRequests.Location = new Point(10, 10);
            panelRequests.Name = "panelRequests";
            panelRequests.RowCount = 3;
            panelRequests.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelRequests.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelRequests.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelRequests.Size = new Size(763, 541);
            panelRequests.TabIndex = 0;
            // 
            // filterPanel
            // 
            filterPanel.Controls.Add(lblFilter);
            filterPanel.Controls.Add(cmbStatusFilter);
            filterPanel.Controls.Add(btnRefresh);
            filterPanel.Controls.Add(lblRequestCount);
            filterPanel.Dock = DockStyle.Fill;
            filterPanel.Location = new Point(3, 3);
            filterPanel.Name = "filterPanel";
            filterPanel.Size = new Size(757, 44);
            filterPanel.TabIndex = 0;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(3, 14);
            lblFilter.Margin = new Padding(3, 14, 3, 0);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(51, 20);
            lblFilter.TabIndex = 0;
            lblFilter.Text = "Durum:";
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Location = new Point(60, 10);
            cmbStatusFilter.Margin = new Padding(3, 10, 3, 3);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(150, 28);
            cmbStatusFilter.TabIndex = 1;
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(41, 128, 185);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(216, 6);
            btnRefresh.Margin = new Padding(3, 6, 3, 3);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 35);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblRequestCount
            // 
            lblRequestCount.AutoSize = true;
            lblRequestCount.Location = new Point(302, 14);
            lblRequestCount.Margin = new Padding(3, 14, 3, 0);
            lblRequestCount.Name = "lblRequestCount";
            lblRequestCount.Size = new Size(97, 20);
            lblRequestCount.TabIndex = 3;
            lblRequestCount.Text = "Toplam: 0 talep";
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.Location = new Point(3, 53);
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersWidth = 51;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(757, 435);
            dgvRequests.TabIndex = 1;
            // 
            // actionPanel
            // 
            actionPanel.Controls.Add(btnApprove);
            actionPanel.Controls.Add(btnDeliver);
            actionPanel.Controls.Add(btnReturn);
            actionPanel.Dock = DockStyle.Fill;
            actionPanel.Location = new Point(3, 494);
            actionPanel.Name = "actionPanel";
            actionPanel.Size = new Size(757, 44);
            actionPanel.TabIndex = 2;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.FromArgb(52, 152, 219);
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.ForeColor = Color.White;
            btnApprove.Location = new Point(3, 6);
            btnApprove.Margin = new Padding(3, 6, 3, 3);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(100, 35);
            btnApprove.TabIndex = 0;
            btnApprove.Text = "Onayla";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnDeliver
            // 
            btnDeliver.BackColor = Color.FromArgb(46, 204, 113);
            btnDeliver.FlatStyle = FlatStyle.Flat;
            btnDeliver.ForeColor = Color.White;
            btnDeliver.Location = new Point(109, 6);
            btnDeliver.Margin = new Padding(3, 6, 3, 3);
            btnDeliver.Name = "btnDeliver";
            btnDeliver.Size = new Size(100, 35);
            btnDeliver.TabIndex = 1;
            btnDeliver.Text = "Teslim Et";
            btnDeliver.UseVisualStyleBackColor = false;
            btnDeliver.Click += btnDeliver_Click;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.FromArgb(155, 89, 182);
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.ForeColor = Color.White;
            btnReturn.Location = new Point(215, 6);
            btnReturn.Margin = new Padding(3, 6, 3, 3);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(100, 35);
            btnReturn.TabIndex = 2;
            btnReturn.Text = "Ýade Al";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // tabDailySummary
            // 
            tabDailySummary.Controls.Add(panelSummary);
            tabDailySummary.Location = new Point(4, 29);
            tabDailySummary.Name = "tabDailySummary";
            tabDailySummary.Padding = new Padding(10);
            tabDailySummary.Size = new Size(783, 561);
            tabDailySummary.TabIndex = 1;
            tabDailySummary.Text = "Günlük Özet";
            tabDailySummary.UseVisualStyleBackColor = true;
            // 
            // panelSummary
            // 
            panelSummary.ColumnCount = 1;
            panelSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelSummary.Controls.Add(summaryCardsPanel, 0, 0);
            panelSummary.Controls.Add(lblOverdueTitle, 0, 1);
            panelSummary.Controls.Add(dgvOverdue, 0, 2);
            panelSummary.Dock = DockStyle.Fill;
            panelSummary.Location = new Point(10, 10);
            panelSummary.Name = "panelSummary";
            panelSummary.RowCount = 3;
            panelSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            panelSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panelSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelSummary.Size = new Size(763, 541);
            panelSummary.TabIndex = 0;
            // 
            // summaryCardsPanel
            // 
            summaryCardsPanel.Controls.Add(cardDelivered);
            summaryCardsPanel.Controls.Add(cardReturned);
            summaryCardsPanel.Controls.Add(cardOverdue);
            summaryCardsPanel.Dock = DockStyle.Fill;
            summaryCardsPanel.Location = new Point(3, 3);
            summaryCardsPanel.Name = "summaryCardsPanel";
            summaryCardsPanel.Size = new Size(757, 94);
            summaryCardsPanel.TabIndex = 0;
            // 
            // cardDelivered
            // 
            cardDelivered.BackColor = Color.FromArgb(46, 204, 113);
            cardDelivered.Controls.Add(lblDeliveredToday);
            cardDelivered.Location = new Point(3, 3);
            cardDelivered.Name = "cardDelivered";
            cardDelivered.Size = new Size(200, 80);
            cardDelivered.TabIndex = 0;
            // 
            // lblDeliveredToday
            // 
            lblDeliveredToday.Dock = DockStyle.Fill;
            lblDeliveredToday.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDeliveredToday.ForeColor = Color.White;
            lblDeliveredToday.Location = new Point(0, 0);
            lblDeliveredToday.Name = "lblDeliveredToday";
            lblDeliveredToday.Size = new Size(200, 80);
            lblDeliveredToday.TabIndex = 0;
            lblDeliveredToday.Text = "Bugün Verilen: 0";
            lblDeliveredToday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardReturned
            // 
            cardReturned.BackColor = Color.FromArgb(52, 152, 219);
            cardReturned.Controls.Add(lblReturnedToday);
            cardReturned.Location = new Point(209, 3);
            cardReturned.Name = "cardReturned";
            cardReturned.Size = new Size(200, 80);
            cardReturned.TabIndex = 1;
            // 
            // lblReturnedToday
            // 
            lblReturnedToday.Dock = DockStyle.Fill;
            lblReturnedToday.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReturnedToday.ForeColor = Color.White;
            lblReturnedToday.Location = new Point(0, 0);
            lblReturnedToday.Name = "lblReturnedToday";
            lblReturnedToday.Size = new Size(200, 80);
            lblReturnedToday.TabIndex = 0;
            lblReturnedToday.Text = "Bugün Ýade: 0";
            lblReturnedToday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardOverdue
            // 
            cardOverdue.BackColor = Color.FromArgb(231, 76, 60);
            cardOverdue.Controls.Add(lblOverdue);
            cardOverdue.Location = new Point(415, 3);
            cardOverdue.Name = "cardOverdue";
            cardOverdue.Size = new Size(200, 80);
            cardOverdue.TabIndex = 2;
            // 
            // lblOverdue
            // 
            lblOverdue.Dock = DockStyle.Fill;
            lblOverdue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblOverdue.ForeColor = Color.White;
            lblOverdue.Location = new Point(0, 0);
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Size = new Size(200, 80);
            lblOverdue.TabIndex = 0;
            lblOverdue.Text = "Geciken: 0";
            lblOverdue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblOverdueTitle
            // 
            lblOverdueTitle.AutoSize = true;
            lblOverdueTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblOverdueTitle.Location = new Point(3, 110);
            lblOverdueTitle.Margin = new Padding(3, 10, 3, 0);
            lblOverdueTitle.Name = "lblOverdueTitle";
            lblOverdueTitle.Size = new Size(150, 21);
            lblOverdueTitle.TabIndex = 1;
            lblOverdueTitle.Text = "Geciken Kitaplar";
            // 
            // dgvOverdue
            // 
            dgvOverdue.AllowUserToAddRows = false;
            dgvOverdue.AllowUserToDeleteRows = false;
            dgvOverdue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOverdue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOverdue.Dock = DockStyle.Fill;
            dgvOverdue.Location = new Point(3, 143);
            dgvOverdue.Name = "dgvOverdue";
            dgvOverdue.ReadOnly = true;
            dgvOverdue.RowHeadersWidth = 51;
            dgvOverdue.Size = new Size(757, 395);
            dgvOverdue.TabIndex = 2;
            // 
            // StaffPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(mainTableLayout);
            MinimumSize = new Size(900, 500);
            Name = "StaffPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personel Paneli - Kütüphane Yönetim Sistemi";
            mainTableLayout.ResumeLayout(false);
            sidePanel.ResumeLayout(false);
            sidePanel.PerformLayout();
            tabControl.ResumeLayout(false);
            tabRequests.ResumeLayout(false);
            panelRequests.ResumeLayout(false);
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            actionPanel.ResumeLayout(false);
            tabDailySummary.ResumeLayout(false);
            panelSummary.ResumeLayout(false);
            panelSummary.PerformLayout();
            summaryCardsPanel.ResumeLayout(false);
            cardDelivered.ResumeLayout(false);
            cardReturned.ResumeLayout(false);
            cardOverdue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOverdue).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainTableLayout;
        private Panel sidePanel;
        private Label lblTitle;
        private Label lblUserName;
        private Button btnLogout;
        private TabControl tabControl;
        private TabPage tabRequests;
        private TabPage tabDailySummary;
        private TableLayoutPanel panelRequests;
        private FlowLayoutPanel filterPanel;
        private Label lblFilter;
        private ComboBox cmbStatusFilter;
        private Button btnRefresh;
        private Label lblRequestCount;
        private DataGridView dgvRequests;
        private FlowLayoutPanel actionPanel;
        private Button btnApprove;
        private Button btnDeliver;
        private Button btnReturn;
        private TableLayoutPanel panelSummary;
        private FlowLayoutPanel summaryCardsPanel;
        private Panel cardDelivered;
        private Label lblDeliveredToday;
        private Panel cardReturned;
        private Label lblReturnedToday;
        private Panel cardOverdue;
        private Label lblOverdue;
        private Label lblOverdueTitle;
        private DataGridView dgvOverdue;
    }
}
