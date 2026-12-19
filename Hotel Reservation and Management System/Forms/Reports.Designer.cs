namespace Hotel_Reservation_and_Management_System
{
    partial class Reports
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTitle = new Label();
            btnBack = new Button();
            pnlBody = new Panel();
            tlpMain = new TableLayoutPanel();
            pnlFilterContainer = new Panel();
            pnlFilterScroll = new Panel();
            pnlFilterFields = new TableLayoutPanel();
            lblReportType = new Label();
            cmbReportType = new ComboBox();
            lblDateFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblDateTo = new Label();
            dtpTo = new DateTimePicker();
            lblRoomType = new Label();
            cmbRoomType = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            tlpButtons = new TableLayoutPanel();
            btnGenerate = new Button();
            btnExport = new Button();
            btnPrint = new Button();
            lblFilterTitle = new Label();
            pnlGridContainer = new Panel();
            dgvReport = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colRefNo = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colGuestOrRoom = new DataGridViewTextBoxColumn();
            colDetails = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlSearchBar = new Panel();
            txtSearch = new TextBox();
            lblSearchIcon = new Label();
            lblGridTitle = new Label();
            tlpKpiCards = new TableLayoutPanel();
            pnlCardRevenue = new Panel();
            lblCardRevenueValue = new Label();
            lblCardRevenueTitle = new Label();
            pnlCardRevenueAccent = new Panel();
            pnlCardBookings = new Panel();
            lblCardBookingsValue = new Label();
            lblCardBookingsTitle = new Label();
            pnlCardBookingsAccent = new Panel();
            pnlCardOccupancy = new Panel();
            lblCardOccupancyValue = new Label();
            lblCardOccupancyTitle = new Label();
            pnlCardOccupancyAccent = new Panel();
            pnlCardAvailable = new Panel();
            lblCardAvailableValue = new Label();
            lblCardAvailableTitle = new Label();
            pnlCardAvailableAccent = new Panel();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlFilterContainer.SuspendLayout();
            pnlFilterScroll.SuspendLayout();
            pnlFilterFields.SuspendLayout();
            tlpButtons.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            pnlSearchBar.SuspendLayout();
            tlpKpiCards.SuspendLayout();
            pnlCardRevenue.SuspendLayout();
            pnlCardBookings.SuspendLayout();
            pnlCardOccupancy.SuspendLayout();
            pnlCardAvailable.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(31, 58, 95);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(36, 22, 36, 22);
            pnlHeader.Size = new Size(1800, 105);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(36, 22);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(354, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reports & Analytics";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(31, 58, 95);
            btnBack.Cursor = Cursors.Hand;
            btnBack.Dock = DockStyle.Right;
            btnBack.FlatAppearance.BorderColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(1606, 22);
            btnBack.Margin = new Padding(4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(158, 61);
            btnBack.TabIndex = 1;
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(240, 243, 247);
            pnlBody.Controls.Add(tlpMain);
            pnlBody.Controls.Add(tlpKpiCards);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 105);
            pnlBody.Margin = new Padding(4);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(36, 30, 36, 30);
            pnlBody.Size = new Size(1800, 945);
            pnlBody.TabIndex = 0;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpMain.Controls.Add(pnlFilterContainer, 0, 0);
            tlpMain.Controls.Add(pnlGridContainer, 1, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(36, 198);
            tlpMain.Margin = new Padding(4);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1728, 717);
            tlpMain.TabIndex = 0;
            // 
            // pnlFilterContainer
            // 
            pnlFilterContainer.BackColor = Color.White;
            pnlFilterContainer.Controls.Add(pnlFilterScroll);
            pnlFilterContainer.Controls.Add(tlpButtons);
            pnlFilterContainer.Controls.Add(lblFilterTitle);
            pnlFilterContainer.Dock = DockStyle.Fill;
            pnlFilterContainer.Location = new Point(0, 0);
            pnlFilterContainer.Margin = new Padding(0, 0, 15, 0);
            pnlFilterContainer.Name = "pnlFilterContainer";
            pnlFilterContainer.Padding = new Padding(36, 27, 36, 27);
            pnlFilterContainer.Size = new Size(676, 717);
            pnlFilterContainer.TabIndex = 0;
            // 
            // pnlFilterScroll
            // 
            pnlFilterScroll.AutoScroll = true;
            pnlFilterScroll.Controls.Add(pnlFilterFields);
            pnlFilterScroll.Dock = DockStyle.Fill;
            pnlFilterScroll.Location = new Point(36, 90);
            pnlFilterScroll.Margin = new Padding(4);
            pnlFilterScroll.Name = "pnlFilterScroll";
            pnlFilterScroll.Padding = new Padding(0, 6, 6, 6);
            pnlFilterScroll.Size = new Size(604, 516);
            pnlFilterScroll.TabIndex = 0;
            // 
            // pnlFilterFields
            // 
            pnlFilterFields.AutoSize = true;
            pnlFilterFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFilterFields.ColumnCount = 1;
            pnlFilterFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlFilterFields.Controls.Add(lblReportType, 0, 0);
            pnlFilterFields.Controls.Add(cmbReportType, 0, 1);
            pnlFilterFields.Controls.Add(lblDateFrom, 0, 2);
            pnlFilterFields.Controls.Add(dtpFrom, 0, 3);
            pnlFilterFields.Controls.Add(lblDateTo, 0, 4);
            pnlFilterFields.Controls.Add(dtpTo, 0, 5);
            pnlFilterFields.Controls.Add(lblRoomType, 0, 6);
            pnlFilterFields.Controls.Add(cmbRoomType, 0, 7);
            pnlFilterFields.Controls.Add(lblStatus, 0, 8);
            pnlFilterFields.Controls.Add(cmbStatus, 0, 9);
            pnlFilterFields.Dock = DockStyle.Top;
            pnlFilterFields.Location = new Point(0, 6);
            pnlFilterFields.Margin = new Padding(4);
            pnlFilterFields.Name = "pnlFilterFields";
            pnlFilterFields.RowCount = 10;
            pnlFilterFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            pnlFilterFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 57F));
            pnlFilterFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            pnlFilterFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 57F));
            pnlFilterFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            pnlFilterFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 57F));
            pnlFilterFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            pnlFilterFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 57F));
            pnlFilterFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            pnlFilterFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 57F));
            pnlFilterFields.Size = new Size(598, 480);
            pnlFilterFields.TabIndex = 0;
            // 
            // lblReportType
            // 
            lblReportType.Dock = DockStyle.Fill;
            lblReportType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblReportType.ForeColor = Color.FromArgb(80, 80, 80);
            lblReportType.Location = new Point(4, 0);
            lblReportType.Margin = new Padding(4, 0, 4, 0);
            lblReportType.Name = "lblReportType";
            lblReportType.Size = new Size(590, 39);
            lblReportType.TabIndex = 0;
            lblReportType.Text = "Report Type";
            lblReportType.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbReportType
            // 
            cmbReportType.Dock = DockStyle.Fill;
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.Font = new Font("Segoe UI", 10.5F);
            cmbReportType.FormattingEnabled = true;
            cmbReportType.Items.AddRange(new object[] { "Revenue Summary", "Occupancy Report", "Check-In / Check-Out Log", "Room Utilization", "Guest Activity" });
            cmbReportType.Location = new Point(4, 43);
            cmbReportType.Margin = new Padding(4);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(590, 38);
            cmbReportType.TabIndex = 1;
            // 
            // lblDateFrom
            // 
            lblDateFrom.Dock = DockStyle.Fill;
            lblDateFrom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDateFrom.ForeColor = Color.FromArgb(80, 80, 80);
            lblDateFrom.Location = new Point(4, 96);
            lblDateFrom.Margin = new Padding(4, 0, 4, 0);
            lblDateFrom.Name = "lblDateFrom";
            lblDateFrom.Size = new Size(590, 39);
            lblDateFrom.TabIndex = 2;
            lblDateFrom.Text = "Date From";
            lblDateFrom.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpFrom
            // 
            dtpFrom.Dock = DockStyle.Fill;
            dtpFrom.Font = new Font("Segoe UI", 10.5F);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(4, 139);
            dtpFrom.Margin = new Padding(4);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(590, 35);
            dtpFrom.TabIndex = 3;
            // 
            // lblDateTo
            // 
            lblDateTo.Dock = DockStyle.Fill;
            lblDateTo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDateTo.ForeColor = Color.FromArgb(80, 80, 80);
            lblDateTo.Location = new Point(4, 192);
            lblDateTo.Margin = new Padding(4, 0, 4, 0);
            lblDateTo.Name = "lblDateTo";
            lblDateTo.Size = new Size(590, 39);
            lblDateTo.TabIndex = 4;
            lblDateTo.Text = "Date To";
            lblDateTo.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpTo
            // 
            dtpTo.Dock = DockStyle.Fill;
            dtpTo.Font = new Font("Segoe UI", 10.5F);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(4, 235);
            dtpTo.Margin = new Padding(4);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(590, 35);
            dtpTo.TabIndex = 5;
            // 
            // lblRoomType
            // 
            lblRoomType.Dock = DockStyle.Fill;
            lblRoomType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomType.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomType.Location = new Point(4, 288);
            lblRoomType.Margin = new Padding(4, 0, 4, 0);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(590, 39);
            lblRoomType.TabIndex = 6;
            lblRoomType.Text = "Room Type";
            lblRoomType.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbRoomType
            // 
            cmbRoomType.Dock = DockStyle.Fill;
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.Font = new Font("Segoe UI", 10.5F);
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Items.AddRange(new object[] { "All Room Types", "Single", "Double", "Suite", "Deluxe", "Family", "Penthouse" });
            cmbRoomType.Location = new Point(4, 331);
            cmbRoomType.Margin = new Padding(4);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(590, 38);
            cmbRoomType.TabIndex = 7;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(80, 80, 80);
            lblStatus.Location = new Point(4, 384);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(590, 39);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status Filter";
            lblStatus.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbStatus
            // 
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10.5F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "All Statuses", "Confirmed", "Checked-In", "Checked-Out", "Paid", "Cancelled" });
            cmbStatus.Location = new Point(4, 427);
            cmbStatus.Margin = new Padding(4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(590, 38);
            cmbStatus.TabIndex = 9;
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 3;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpButtons.Controls.Add(btnGenerate, 0, 0);
            tlpButtons.Controls.Add(btnExport, 1, 0);
            tlpButtons.Controls.Add(btnPrint, 2, 0);
            tlpButtons.Dock = DockStyle.Bottom;
            tlpButtons.Location = new Point(36, 606);
            tlpButtons.Margin = new Padding(4);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.Padding = new Padding(0, 18, 0, 0);
            tlpButtons.RowCount = 1;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpButtons.Size = new Size(604, 84);
            tlpButtons.TabIndex = 1;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(42, 157, 143);
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.Dock = DockStyle.Fill;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(0, 18);
            btnGenerate.Margin = new Padding(0, 0, 12, 0);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(205, 66);
            btnGenerate.TabIndex = 0;
            btnGenerate.Text = "📊  Generate";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(31, 58, 95);
            btnExport.Cursor = Cursors.Hand;
            btnExport.Dock = DockStyle.Fill;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(217, 18);
            btnExport.Margin = new Padding(0, 0, 12, 0);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(181, 66);
            btnExport.TabIndex = 1;
            btnExport.Text = "📤  Export";
            btnExport.UseVisualStyleBackColor = false;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.White;
            btnPrint.Cursor = Cursors.Hand;
            btnPrint.Dock = DockStyle.Fill;
            btnPrint.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPrint.ForeColor = Color.FromArgb(31, 58, 95);
            btnPrint.Location = new Point(410, 18);
            btnPrint.Margin = new Padding(0);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(194, 66);
            btnPrint.TabIndex = 2;
            btnPrint.Text = "🖨  Print";
            btnPrint.UseVisualStyleBackColor = false;
            // 
            // lblFilterTitle
            // 
            lblFilterTitle.Dock = DockStyle.Top;
            lblFilterTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFilterTitle.ForeColor = Color.FromArgb(31, 58, 95);
            lblFilterTitle.Location = new Point(36, 27);
            lblFilterTitle.Margin = new Padding(4, 0, 4, 0);
            lblFilterTitle.Name = "lblFilterTitle";
            lblFilterTitle.Size = new Size(604, 63);
            lblFilterTitle.TabIndex = 2;
            lblFilterTitle.Text = "Report Parameters";
            lblFilterTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblFilterTitle.UseMnemonic = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvReport);
            pnlGridContainer.Controls.Add(pnlSearchBar);
            pnlGridContainer.Controls.Add(lblGridTitle);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(706, 0);
            pnlGridContainer.Margin = new Padding(15, 0, 0, 0);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(36, 27, 36, 27);
            pnlGridContainer.Size = new Size(1022, 717);
            pnlGridContainer.TabIndex = 1;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.BorderStyle = BorderStyle.None;
            dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dgvReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvReport.ColumnHeadersHeight = 42;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReport.Columns.AddRange(new DataGridViewColumn[] { colDate, colRefNo, colCategory, colGuestOrRoom, colDetails, colAmount, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvReport.DefaultCellStyle = dataGridViewCellStyle3;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.GridColor = Color.FromArgb(230, 230, 230);
            dgvReport.Location = new Point(36, 156);
            dgvReport.Margin = new Padding(4);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.RowHeadersWidth = 62;
            dgvReport.RowTemplate.Height = 36;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(950, 534);
            dgvReport.TabIndex = 0;
            // 
            // colDate
            // 
            colDate.FillWeight = 75F;
            colDate.HeaderText = "Date";
            colDate.MinimumWidth = 8;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colRefNo
            // 
            colRefNo.FillWeight = 65F;
            colRefNo.HeaderText = "Ref #";
            colRefNo.MinimumWidth = 8;
            colRefNo.Name = "colRefNo";
            colRefNo.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 85F;
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 8;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colGuestOrRoom
            // 
            colGuestOrRoom.FillWeight = 110F;
            colGuestOrRoom.HeaderText = "Guest / Room";
            colGuestOrRoom.MinimumWidth = 8;
            colGuestOrRoom.Name = "colGuestOrRoom";
            colGuestOrRoom.ReadOnly = true;
            // 
            // colDetails
            // 
            colDetails.FillWeight = 140F;
            colDetails.HeaderText = "Details";
            colDetails.MinimumWidth = 8;
            colDetails.Name = "colDetails";
            colDetails.ReadOnly = true;
            // 
            // colAmount
            // 
            colAmount.FillWeight = 75F;
            colAmount.HeaderText = "Amount";
            colAmount.MinimumWidth = 8;
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 75F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Controls.Add(lblSearchIcon);
            pnlSearchBar.Dock = DockStyle.Top;
            pnlSearchBar.Location = new Point(36, 90);
            pnlSearchBar.Margin = new Padding(4);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Padding = new Padding(0, 6, 0, 15);
            pnlSearchBar.Size = new Size(950, 66);
            pnlSearchBar.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(48, 6);
            txtSearch.Margin = new Padding(4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Filter report records...";
            txtSearch.Size = new Size(902, 35);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearchIcon
            // 
            lblSearchIcon.Dock = DockStyle.Left;
            lblSearchIcon.Font = new Font("Segoe UI", 12F);
            lblSearchIcon.Location = new Point(0, 6);
            lblSearchIcon.Margin = new Padding(4, 0, 4, 0);
            lblSearchIcon.Name = "lblSearchIcon";
            lblSearchIcon.Size = new Size(48, 45);
            lblSearchIcon.TabIndex = 1;
            lblSearchIcon.Text = "🔍";
            lblSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGridTitle
            // 
            lblGridTitle.Dock = DockStyle.Top;
            lblGridTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGridTitle.ForeColor = Color.FromArgb(31, 58, 95);
            lblGridTitle.Location = new Point(36, 27);
            lblGridTitle.Margin = new Padding(4, 0, 4, 0);
            lblGridTitle.Name = "lblGridTitle";
            lblGridTitle.Size = new Size(950, 63);
            lblGridTitle.TabIndex = 2;
            lblGridTitle.Text = "Report Data";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // tlpKpiCards
            // 
            tlpKpiCards.ColumnCount = 4;
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.Controls.Add(pnlCardRevenue, 0, 0);
            tlpKpiCards.Controls.Add(pnlCardBookings, 1, 0);
            tlpKpiCards.Controls.Add(pnlCardOccupancy, 2, 0);
            tlpKpiCards.Controls.Add(pnlCardAvailable, 3, 0);
            tlpKpiCards.Dock = DockStyle.Top;
            tlpKpiCards.Location = new Point(36, 30);
            tlpKpiCards.Margin = new Padding(4);
            tlpKpiCards.Name = "tlpKpiCards";
            tlpKpiCards.Padding = new Padding(0, 0, 0, 27);
            tlpKpiCards.RowCount = 1;
            tlpKpiCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpiCards.Size = new Size(1728, 168);
            tlpKpiCards.TabIndex = 1;
            // 
            // pnlCardRevenue
            // 
            pnlCardRevenue.BackColor = Color.White;
            pnlCardRevenue.Controls.Add(lblCardRevenueValue);
            pnlCardRevenue.Controls.Add(lblCardRevenueTitle);
            pnlCardRevenue.Controls.Add(pnlCardRevenueAccent);
            pnlCardRevenue.Dock = DockStyle.Fill;
            pnlCardRevenue.Location = new Point(0, 0);
            pnlCardRevenue.Margin = new Padding(0, 0, 12, 0);
            pnlCardRevenue.Name = "pnlCardRevenue";
            pnlCardRevenue.Size = new Size(420, 141);
            pnlCardRevenue.TabIndex = 0;
            // 
            // lblCardRevenueValue
            // 
            lblCardRevenueValue.AutoSize = true;
            lblCardRevenueValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCardRevenueValue.ForeColor = Color.FromArgb(31, 58, 95);
            lblCardRevenueValue.Location = new Point(27, 60);
            lblCardRevenueValue.Margin = new Padding(4, 0, 4, 0);
            lblCardRevenueValue.Name = "lblCardRevenueValue";
            lblCardRevenueValue.Size = new Size(126, 54);
            lblCardRevenueValue.TabIndex = 0;
            lblCardRevenueValue.Text = "$0.00";
            // 
            // lblCardRevenueTitle
            // 
            lblCardRevenueTitle.AutoSize = true;
            lblCardRevenueTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCardRevenueTitle.ForeColor = Color.Gray;
            lblCardRevenueTitle.Location = new Point(30, 24);
            lblCardRevenueTitle.Margin = new Padding(4, 0, 4, 0);
            lblCardRevenueTitle.Name = "lblCardRevenueTitle";
            lblCardRevenueTitle.Size = new Size(153, 25);
            lblCardRevenueTitle.TabIndex = 1;
            lblCardRevenueTitle.Text = "TOTAL REVENUE";
            // 
            // pnlCardRevenueAccent
            // 
            pnlCardRevenueAccent.BackColor = Color.FromArgb(42, 157, 143);
            pnlCardRevenueAccent.Dock = DockStyle.Left;
            pnlCardRevenueAccent.Location = new Point(0, 0);
            pnlCardRevenueAccent.Margin = new Padding(4);
            pnlCardRevenueAccent.Name = "pnlCardRevenueAccent";
            pnlCardRevenueAccent.Size = new Size(9, 141);
            pnlCardRevenueAccent.TabIndex = 2;
            // 
            // pnlCardBookings
            // 
            pnlCardBookings.BackColor = Color.White;
            pnlCardBookings.Controls.Add(lblCardBookingsValue);
            pnlCardBookings.Controls.Add(lblCardBookingsTitle);
            pnlCardBookings.Controls.Add(pnlCardBookingsAccent);
            pnlCardBookings.Dock = DockStyle.Fill;
            pnlCardBookings.Location = new Point(441, 0);
            pnlCardBookings.Margin = new Padding(9, 0, 9, 0);
            pnlCardBookings.Name = "pnlCardBookings";
            pnlCardBookings.Size = new Size(414, 141);
            pnlCardBookings.TabIndex = 1;
            // 
            // lblCardBookingsValue
            // 
            lblCardBookingsValue.AutoSize = true;
            lblCardBookingsValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCardBookingsValue.ForeColor = Color.FromArgb(31, 58, 95);
            lblCardBookingsValue.Location = new Point(27, 60);
            lblCardBookingsValue.Margin = new Padding(4, 0, 4, 0);
            lblCardBookingsValue.Name = "lblCardBookingsValue";
            lblCardBookingsValue.Size = new Size(46, 54);
            lblCardBookingsValue.TabIndex = 0;
            lblCardBookingsValue.Text = "0";
            // 
            // lblCardBookingsTitle
            // 
            lblCardBookingsTitle.AutoSize = true;
            lblCardBookingsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCardBookingsTitle.ForeColor = Color.Gray;
            lblCardBookingsTitle.Location = new Point(30, 24);
            lblCardBookingsTitle.Margin = new Padding(4, 0, 4, 0);
            lblCardBookingsTitle.Name = "lblCardBookingsTitle";
            lblCardBookingsTitle.Size = new Size(167, 25);
            lblCardBookingsTitle.TabIndex = 1;
            lblCardBookingsTitle.Text = "TOTAL BOOKINGS";
            // 
            // pnlCardBookingsAccent
            // 
            pnlCardBookingsAccent.BackColor = Color.FromArgb(31, 58, 95);
            pnlCardBookingsAccent.Dock = DockStyle.Left;
            pnlCardBookingsAccent.Location = new Point(0, 0);
            pnlCardBookingsAccent.Margin = new Padding(4);
            pnlCardBookingsAccent.Name = "pnlCardBookingsAccent";
            pnlCardBookingsAccent.Size = new Size(9, 141);
            pnlCardBookingsAccent.TabIndex = 2;
            // 
            // pnlCardOccupancy
            // 
            pnlCardOccupancy.BackColor = Color.White;
            pnlCardOccupancy.Controls.Add(lblCardOccupancyValue);
            pnlCardOccupancy.Controls.Add(lblCardOccupancyTitle);
            pnlCardOccupancy.Controls.Add(pnlCardOccupancyAccent);
            pnlCardOccupancy.Dock = DockStyle.Fill;
            pnlCardOccupancy.Location = new Point(873, 0);
            pnlCardOccupancy.Margin = new Padding(9, 0, 9, 0);
            pnlCardOccupancy.Name = "pnlCardOccupancy";
            pnlCardOccupancy.Size = new Size(414, 141);
            pnlCardOccupancy.TabIndex = 2;
            // 
            // lblCardOccupancyValue
            // 
            lblCardOccupancyValue.AutoSize = true;
            lblCardOccupancyValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCardOccupancyValue.ForeColor = Color.FromArgb(31, 58, 95);
            lblCardOccupancyValue.Location = new Point(27, 60);
            lblCardOccupancyValue.Margin = new Padding(4, 0, 4, 0);
            lblCardOccupancyValue.Name = "lblCardOccupancyValue";
            lblCardOccupancyValue.Size = new Size(81, 54);
            lblCardOccupancyValue.TabIndex = 0;
            lblCardOccupancyValue.Text = "0%";
            // 
            // lblCardOccupancyTitle
            // 
            lblCardOccupancyTitle.AutoSize = true;
            lblCardOccupancyTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCardOccupancyTitle.ForeColor = Color.Gray;
            lblCardOccupancyTitle.Location = new Point(30, 24);
            lblCardOccupancyTitle.Margin = new Padding(4, 0, 4, 0);
            lblCardOccupancyTitle.Name = "lblCardOccupancyTitle";
            lblCardOccupancyTitle.Size = new Size(169, 25);
            lblCardOccupancyTitle.TabIndex = 1;
            lblCardOccupancyTitle.Text = "OCCUPANCY RATE";
            // 
            // pnlCardOccupancyAccent
            // 
            pnlCardOccupancyAccent.BackColor = Color.FromArgb(233, 196, 106);
            pnlCardOccupancyAccent.Dock = DockStyle.Left;
            pnlCardOccupancyAccent.Location = new Point(0, 0);
            pnlCardOccupancyAccent.Margin = new Padding(4);
            pnlCardOccupancyAccent.Name = "pnlCardOccupancyAccent";
            pnlCardOccupancyAccent.Size = new Size(9, 141);
            pnlCardOccupancyAccent.TabIndex = 2;
            // 
            // pnlCardAvailable
            // 
            pnlCardAvailable.BackColor = Color.White;
            pnlCardAvailable.Controls.Add(lblCardAvailableValue);
            pnlCardAvailable.Controls.Add(lblCardAvailableTitle);
            pnlCardAvailable.Controls.Add(pnlCardAvailableAccent);
            pnlCardAvailable.Dock = DockStyle.Fill;
            pnlCardAvailable.Location = new Point(1308, 0);
            pnlCardAvailable.Margin = new Padding(12, 0, 0, 0);
            pnlCardAvailable.Name = "pnlCardAvailable";
            pnlCardAvailable.Size = new Size(420, 141);
            pnlCardAvailable.TabIndex = 3;
            // 
            // lblCardAvailableValue
            // 
            lblCardAvailableValue.AutoSize = true;
            lblCardAvailableValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCardAvailableValue.ForeColor = Color.FromArgb(31, 58, 95);
            lblCardAvailableValue.Location = new Point(27, 60);
            lblCardAvailableValue.Margin = new Padding(4, 0, 4, 0);
            lblCardAvailableValue.Name = "lblCardAvailableValue";
            lblCardAvailableValue.Size = new Size(46, 54);
            lblCardAvailableValue.TabIndex = 0;
            lblCardAvailableValue.Text = "0";
            // 
            // lblCardAvailableTitle
            // 
            lblCardAvailableTitle.AutoSize = true;
            lblCardAvailableTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCardAvailableTitle.ForeColor = Color.Gray;
            lblCardAvailableTitle.Location = new Point(30, 24);
            lblCardAvailableTitle.Margin = new Padding(4, 0, 4, 0);
            lblCardAvailableTitle.Name = "lblCardAvailableTitle";
            lblCardAvailableTitle.Size = new Size(179, 25);
            lblCardAvailableTitle.TabIndex = 1;
            lblCardAvailableTitle.Text = "AVAILABLE ROOMS";
            // 
            // pnlCardAvailableAccent
            // 
            pnlCardAvailableAccent.BackColor = Color.FromArgb(42, 157, 143);
            pnlCardAvailableAccent.Dock = DockStyle.Left;
            pnlCardAvailableAccent.Location = new Point(0, 0);
            pnlCardAvailableAccent.Margin = new Padding(4);
            pnlCardAvailableAccent.Name = "pnlCardAvailableAccent";
            pnlCardAvailableAccent.Size = new Size(9, 141);
            pnlCardAvailableAccent.TabIndex = 2;
            // 
            // Reports
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1800, 1050);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(4);
            Name = "Reports";
            Text = "Reports & Analytics — StaySync";
            Load += Reports_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            pnlFilterContainer.ResumeLayout(false);
            pnlFilterScroll.ResumeLayout(false);
            pnlFilterScroll.PerformLayout();
            pnlFilterFields.ResumeLayout(false);
            tlpButtons.ResumeLayout(false);
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            tlpKpiCards.ResumeLayout(false);
            pnlCardRevenue.ResumeLayout(false);
            pnlCardRevenue.PerformLayout();
            pnlCardBookings.ResumeLayout(false);
            pnlCardBookings.PerformLayout();
            pnlCardOccupancy.ResumeLayout(false);
            pnlCardOccupancy.PerformLayout();
            pnlCardAvailable.ResumeLayout(false);
            pnlCardAvailable.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnBack;
        private Panel pnlBody;

        private TableLayoutPanel tlpKpiCards;
        private Panel pnlCardRevenue;
        private Panel pnlCardRevenueAccent;
        private Label lblCardRevenueTitle;
        private Label lblCardRevenueValue;
        private Panel pnlCardBookings;
        private Panel pnlCardBookingsAccent;
        private Label lblCardBookingsTitle;
        private Label lblCardBookingsValue;
        private Panel pnlCardOccupancy;
        private Panel pnlCardOccupancyAccent;
        private Label lblCardOccupancyTitle;
        private Label lblCardOccupancyValue;
        private Panel pnlCardAvailable;
        private Panel pnlCardAvailableAccent;
        private Label lblCardAvailableTitle;
        private Label lblCardAvailableValue;

        private TableLayoutPanel tlpMain;
        private Panel pnlFilterContainer;
        private Label lblFilterTitle;
        private Panel pnlFilterScroll;
        private TableLayoutPanel pnlFilterFields;
        private Label lblReportType;
        private ComboBox cmbReportType;
        private Label lblDateFrom;
        private DateTimePicker dtpFrom;
        private Label lblDateTo;
        private DateTimePicker dtpTo;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private TableLayoutPanel tlpButtons;
        private Button btnGenerate;
        private Button btnExport;
        private Button btnPrint;

        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private Label lblSearchIcon;
        private TextBox txtSearch;
        private DataGridView dgvReport;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colRefNo;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colGuestOrRoom;
        private DataGridViewTextBoxColumn colDetails;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colStatus;
    }
}
