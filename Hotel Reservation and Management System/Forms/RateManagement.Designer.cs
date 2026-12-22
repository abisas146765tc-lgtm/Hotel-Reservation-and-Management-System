namespace Hotel_Reservation_and_Management_System
{
    partial class RateManagement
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
            pnlFormContainer = new Panel();
            pnlFormScroll = new Panel();
            pnlFormFields = new TableLayoutPanel();
            lblRateId = new Label();
            txtRateId = new TextBox();
            lblRoomType = new Label();
            cmbRoomType = new ComboBox();
            lblSeason = new Label();
            cmbSeason = new ComboBox();
            lblBaseRate = new Label();
            txtBaseRate = new TextBox();
            lblWeekendSurcharge = new Label();
            nudWeekendSurcharge = new NumericUpDown();
            lblEffectiveFrom = new Label();
            dtpEffectiveFrom = new DateTimePicker();
            lblEffectiveTo = new Label();
            dtpEffectiveTo = new DateTimePicker();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            tlpButtons = new TableLayoutPanel();
            btnSave = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblFormTitle = new Label();
            pnlGridContainer = new Panel();
            dgvRates = new DataGridView();
            colRateId = new DataGridViewTextBoxColumn();
            colRoomType = new DataGridViewTextBoxColumn();
            colSeason = new DataGridViewTextBoxColumn();
            colBaseRate = new DataGridViewTextBoxColumn();
            colWeekend = new DataGridViewTextBoxColumn();
            colEffectiveFrom = new DataGridViewTextBoxColumn();
            colEffectiveTo = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            pnlSearchBar = new Panel();
            txtSearch = new TextBox();
            lblSearchIcon = new Label();
            lblGridTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlFormContainer.SuspendLayout();
            pnlFormScroll.SuspendLayout();
            pnlFormFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudWeekendSurcharge).BeginInit();
            tlpButtons.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRates).BeginInit();
            pnlSearchBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(31, 58, 95);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(24, 15, 24, 15);
            pnlHeader.Size = new Size(1200, 70);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(223, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Rate Management";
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
            btnBack.Location = new Point(1071, 15);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(105, 40);
            btnBack.TabIndex = 1;
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(240, 243, 247);
            pnlBody.Controls.Add(tlpMain);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 70);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(24, 20, 24, 20);
            pnlBody.Size = new Size(1200, 650);
            pnlBody.TabIndex = 0;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpMain.Controls.Add(pnlFormContainer, 0, 0);
            tlpMain.Controls.Add(pnlGridContainer, 1, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(24, 20);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1152, 610);
            tlpMain.TabIndex = 0;
            // 
            // pnlFormContainer
            // 
            pnlFormContainer.BackColor = Color.White;
            pnlFormContainer.Controls.Add(pnlFormScroll);
            pnlFormContainer.Controls.Add(tlpButtons);
            pnlFormContainer.Controls.Add(lblFormTitle);
            pnlFormContainer.Dock = DockStyle.Fill;
            pnlFormContainer.Location = new Point(0, 0);
            pnlFormContainer.Margin = new Padding(0, 0, 10, 0);
            pnlFormContainer.Name = "pnlFormContainer";
            pnlFormContainer.Padding = new Padding(24, 18, 24, 18);
            pnlFormContainer.Size = new Size(450, 610);
            pnlFormContainer.TabIndex = 0;
            // 
            // pnlFormScroll
            // 
            pnlFormScroll.AutoScroll = true;
            pnlFormScroll.Controls.Add(pnlFormFields);
            pnlFormScroll.Dock = DockStyle.Fill;
            pnlFormScroll.Location = new Point(24, 60);
            pnlFormScroll.Name = "pnlFormScroll";
            pnlFormScroll.Padding = new Padding(0, 4, 4, 4);
            pnlFormScroll.Size = new Size(402, 476);
            pnlFormScroll.TabIndex = 0;
            // 
            // pnlFormFields
            // 
            pnlFormFields.AutoSize = true;
            pnlFormFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFormFields.ColumnCount = 1;
            pnlFormFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlFormFields.Controls.Add(lblRateId, 0, 0);
            pnlFormFields.Controls.Add(txtRateId, 0, 1);
            pnlFormFields.Controls.Add(lblRoomType, 0, 2);
            pnlFormFields.Controls.Add(cmbRoomType, 0, 3);
            pnlFormFields.Controls.Add(lblSeason, 0, 4);
            pnlFormFields.Controls.Add(cmbSeason, 0, 5);
            pnlFormFields.Controls.Add(lblBaseRate, 0, 6);
            pnlFormFields.Controls.Add(txtBaseRate, 0, 7);
            pnlFormFields.Controls.Add(lblWeekendSurcharge, 0, 8);
            pnlFormFields.Controls.Add(nudWeekendSurcharge, 0, 9);
            pnlFormFields.Controls.Add(lblEffectiveFrom, 0, 10);
            pnlFormFields.Controls.Add(dtpEffectiveFrom, 0, 11);
            pnlFormFields.Controls.Add(lblEffectiveTo, 0, 12);
            pnlFormFields.Controls.Add(dtpEffectiveTo, 0, 13);
            pnlFormFields.Controls.Add(lblStatus, 0, 14);
            pnlFormFields.Controls.Add(cmbStatus, 0, 15);
            pnlFormFields.Controls.Add(lblDescription, 0, 16);
            pnlFormFields.Controls.Add(txtDescription, 0, 17);
            pnlFormFields.Dock = DockStyle.Top;
            pnlFormFields.Location = new Point(0, 4);
            pnlFormFields.Name = "pnlFormFields";
            pnlFormFields.RowCount = 18;
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            pnlFormFields.Size = new Size(381, 574);
            pnlFormFields.TabIndex = 0;
            // 
            // lblRateId
            // 
            lblRateId.Dock = DockStyle.Fill;
            lblRateId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRateId.ForeColor = Color.FromArgb(80, 80, 80);
            lblRateId.Location = new Point(3, 0);
            lblRateId.Name = "lblRateId";
            lblRateId.Size = new Size(375, 24);
            lblRateId.TabIndex = 0;
            lblRateId.Text = "Rate ID";
            lblRateId.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtRateId
            // 
            txtRateId.BackColor = Color.FromArgb(245, 245, 245);
            txtRateId.Dock = DockStyle.Fill;
            txtRateId.Font = new Font("Segoe UI", 10.5F);
            txtRateId.Location = new Point(3, 27);
            txtRateId.Name = "txtRateId";
            txtRateId.PlaceholderText = "Auto-generated";
            txtRateId.ReadOnly = true;
            txtRateId.Size = new Size(375, 26);
            txtRateId.TabIndex = 1;
            // 
            // lblRoomType
            // 
            lblRoomType.Dock = DockStyle.Fill;
            lblRoomType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomType.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomType.Location = new Point(3, 60);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(375, 24);
            lblRoomType.TabIndex = 2;
            lblRoomType.Text = "Room Type";
            lblRoomType.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbRoomType
            // 
            cmbRoomType.Dock = DockStyle.Fill;
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.Font = new Font("Segoe UI", 10.5F);
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Items.AddRange(new object[] { "Standard Single", "Standard Double", "Deluxe King", "Family Suite", "Presidential Suite" });
            cmbRoomType.Location = new Point(3, 87);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(375, 27);
            cmbRoomType.TabIndex = 3;
            // 
            // lblSeason
            // 
            lblSeason.Dock = DockStyle.Fill;
            lblSeason.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSeason.ForeColor = Color.FromArgb(80, 80, 80);
            lblSeason.Location = new Point(3, 120);
            lblSeason.Name = "lblSeason";
            lblSeason.Size = new Size(375, 24);
            lblSeason.TabIndex = 4;
            lblSeason.Text = "Rate Tier / Season";
            lblSeason.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbSeason
            // 
            cmbSeason.Dock = DockStyle.Fill;
            cmbSeason.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSeason.Font = new Font("Segoe UI", 10.5F);
            cmbSeason.FormattingEnabled = true;
            cmbSeason.Items.AddRange(new object[] { "Regular", "Peak / Holiday", "Off-Peak", "Weekend", "Corporate" });
            cmbSeason.Location = new Point(3, 147);
            cmbSeason.Name = "cmbSeason";
            cmbSeason.Size = new Size(375, 27);
            cmbSeason.TabIndex = 5;
            // 
            // lblBaseRate
            // 
            lblBaseRate.Dock = DockStyle.Fill;
            lblBaseRate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBaseRate.ForeColor = Color.FromArgb(80, 80, 80);
            lblBaseRate.Location = new Point(3, 180);
            lblBaseRate.Name = "lblBaseRate";
            lblBaseRate.Size = new Size(375, 24);
            lblBaseRate.TabIndex = 6;
            lblBaseRate.Text = "Base Nightly Rate (₱)";
            lblBaseRate.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtBaseRate
            // 
            txtBaseRate.Dock = DockStyle.Fill;
            txtBaseRate.Font = new Font("Segoe UI", 10.5F);
            txtBaseRate.Location = new Point(3, 207);
            txtBaseRate.Name = "txtBaseRate";
            txtBaseRate.PlaceholderText = "e.g. 1500.00";
            txtBaseRate.Size = new Size(375, 26);
            txtBaseRate.TabIndex = 7;
            // 
            // lblWeekendSurcharge
            // 
            lblWeekendSurcharge.Dock = DockStyle.Fill;
            lblWeekendSurcharge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblWeekendSurcharge.ForeColor = Color.FromArgb(80, 80, 80);
            lblWeekendSurcharge.Location = new Point(3, 240);
            lblWeekendSurcharge.Name = "lblWeekendSurcharge";
            lblWeekendSurcharge.Size = new Size(375, 24);
            lblWeekendSurcharge.TabIndex = 8;
            lblWeekendSurcharge.Text = "Weekend Surcharge (%)";
            lblWeekendSurcharge.TextAlign = ContentAlignment.BottomLeft;
            // 
            // nudWeekendSurcharge
            // 
            nudWeekendSurcharge.Dock = DockStyle.Fill;
            nudWeekendSurcharge.Font = new Font("Segoe UI", 10.5F);
            nudWeekendSurcharge.Location = new Point(3, 267);
            nudWeekendSurcharge.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudWeekendSurcharge.Name = "nudWeekendSurcharge";
            nudWeekendSurcharge.Size = new Size(375, 26);
            nudWeekendSurcharge.TabIndex = 9;
            // 
            // lblEffectiveFrom
            // 
            lblEffectiveFrom.Dock = DockStyle.Fill;
            lblEffectiveFrom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEffectiveFrom.ForeColor = Color.FromArgb(80, 80, 80);
            lblEffectiveFrom.Location = new Point(3, 300);
            lblEffectiveFrom.Name = "lblEffectiveFrom";
            lblEffectiveFrom.Size = new Size(375, 24);
            lblEffectiveFrom.TabIndex = 10;
            lblEffectiveFrom.Text = "Effective From";
            lblEffectiveFrom.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpEffectiveFrom
            // 
            dtpEffectiveFrom.Dock = DockStyle.Fill;
            dtpEffectiveFrom.Font = new Font("Segoe UI", 10.5F);
            dtpEffectiveFrom.Format = DateTimePickerFormat.Short;
            dtpEffectiveFrom.Location = new Point(3, 327);
            dtpEffectiveFrom.Name = "dtpEffectiveFrom";
            dtpEffectiveFrom.Size = new Size(375, 26);
            dtpEffectiveFrom.TabIndex = 11;
            // 
            // lblEffectiveTo
            // 
            lblEffectiveTo.Dock = DockStyle.Fill;
            lblEffectiveTo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEffectiveTo.ForeColor = Color.FromArgb(80, 80, 80);
            lblEffectiveTo.Location = new Point(3, 360);
            lblEffectiveTo.Name = "lblEffectiveTo";
            lblEffectiveTo.Size = new Size(375, 24);
            lblEffectiveTo.TabIndex = 12;
            lblEffectiveTo.Text = "Effective To";
            lblEffectiveTo.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpEffectiveTo
            // 
            dtpEffectiveTo.Dock = DockStyle.Fill;
            dtpEffectiveTo.Font = new Font("Segoe UI", 10.5F);
            dtpEffectiveTo.Format = DateTimePickerFormat.Short;
            dtpEffectiveTo.Location = new Point(3, 387);
            dtpEffectiveTo.Name = "dtpEffectiveTo";
            dtpEffectiveTo.Size = new Size(375, 26);
            dtpEffectiveTo.TabIndex = 13;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(80, 80, 80);
            lblStatus.Location = new Point(3, 420);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(375, 24);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbStatus
            // 
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10.5F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.Location = new Point(3, 447);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(375, 27);
            cmbStatus.TabIndex = 15;
            // 
            // lblDescription
            // 
            lblDescription.Dock = DockStyle.Fill;
            lblDescription.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(80, 80, 80);
            lblDescription.Location = new Point(3, 480);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(375, 24);
            lblDescription.TabIndex = 16;
            lblDescription.Text = "Description / Inclusions";
            lblDescription.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtDescription
            // 
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Font = new Font("Segoe UI", 10.5F);
            txtDescription.Location = new Point(3, 507);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Breakfast included, free cancellation...";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(375, 64);
            txtDescription.TabIndex = 17;
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 3;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpButtons.Controls.Add(btnSave, 0, 0);
            tlpButtons.Controls.Add(btnDelete, 1, 0);
            tlpButtons.Controls.Add(btnClear, 2, 0);
            tlpButtons.Dock = DockStyle.Bottom;
            tlpButtons.Location = new Point(24, 536);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.Padding = new Padding(0, 12, 0, 0);
            tlpButtons.RowCount = 1;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpButtons.Size = new Size(402, 56);
            tlpButtons.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(42, 157, 143);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Dock = DockStyle.Fill;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(0, 12);
            btnSave.Margin = new Padding(0, 0, 8, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(136, 44);
            btnSave.TabIndex = 0;
            btnSave.Text = "➕  Save Rate";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(200, 60, 60);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(144, 12);
            btnDelete.Margin = new Padding(0, 0, 8, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 44);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "🗑  Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(31, 58, 95);
            btnClear.Location = new Point(272, 12);
            btnClear.Margin = new Padding(0);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 44);
            btnClear.TabIndex = 2;
            btnClear.Text = "✖  Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblFormTitle
            // 
            lblFormTitle.Dock = DockStyle.Top;
            lblFormTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(31, 58, 95);
            lblFormTitle.Location = new Point(24, 18);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(402, 42);
            lblFormTitle.TabIndex = 2;
            lblFormTitle.Text = "Room Rate Configuration";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblFormTitle.UseMnemonic = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvRates);
            pnlGridContainer.Controls.Add(pnlSearchBar);
            pnlGridContainer.Controls.Add(lblGridTitle);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(470, 0);
            pnlGridContainer.Margin = new Padding(10, 0, 0, 0);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(24, 18, 24, 18);
            pnlGridContainer.Size = new Size(682, 610);
            pnlGridContainer.TabIndex = 1;
            // 
            // dgvRates
            // 
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvRates.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvRates.ScrollBars = ScrollBars.Both;
            dgvRates.BackgroundColor = Color.White;
            dgvRates.BorderStyle = BorderStyle.None;
            dgvRates.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRates.ColumnHeadersHeight = 42;
            dgvRates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRates.Columns.AddRange(new DataGridViewColumn[] { colRateId, colRoomType, colSeason, colBaseRate, colWeekend, colEffectiveFrom, colEffectiveTo, colStatus, colDescription });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRates.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRates.Dock = DockStyle.Fill;
            dgvRates.EnableHeadersVisualStyles = false;
            dgvRates.GridColor = Color.FromArgb(230, 230, 230);
            dgvRates.Location = new Point(24, 104);
            dgvRates.MultiSelect = false;
            dgvRates.Name = "dgvRates";
            dgvRates.ReadOnly = true;
            dgvRates.RowHeadersVisible = false;
            dgvRates.RowTemplate.Height = 36;
            dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRates.Size = new Size(634, 488);
            dgvRates.TabIndex = 0;
            dgvRates.CellClick += dgvRates_CellClick;
            // 
            // colRateId
            // 
            colRateId.FillWeight = 45F;
            colRateId.HeaderText = "ID";
            colRateId.Name = "colRateId";
            colRateId.ReadOnly = true;
            // 
            // colRoomType
            // 
            colRoomType.FillWeight = 90F;
            colRoomType.HeaderText = "Room Type";
            colRoomType.Name = "colRoomType";
            colRoomType.ReadOnly = true;
            // 
            // colSeason
            // 
            colSeason.HeaderText = "Season";
            colSeason.Name = "colSeason";
            colSeason.ReadOnly = true;
            // 
            // colBaseRate
            // 
            colBaseRate.FillWeight = 80F;
            colBaseRate.HeaderText = "Base Rate (₱)";
            colBaseRate.Name = "colBaseRate";
            colBaseRate.ReadOnly = true;
            // 
            // colWeekend
            // 
            colWeekend.HeaderText = "Weekend";
            colWeekend.Name = "colWeekend";
            colWeekend.ReadOnly = true;
            // 
            // colEffectiveFrom
            // 
            colEffectiveFrom.HeaderText = "Effective From";
            colEffectiveFrom.Name = "colEffectiveFrom";
            colEffectiveFrom.ReadOnly = true;
            // 
            // colEffectiveTo
            // 
            colEffectiveTo.HeaderText = "Effective To";
            colEffectiveTo.Name = "colEffectiveTo";
            colEffectiveTo.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colDescription
            // 
            colDescription.FillWeight = 75F;
            colDescription.HeaderText = "Description";
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Controls.Add(lblSearchIcon);
            pnlSearchBar.Dock = DockStyle.Top;
            pnlSearchBar.Location = new Point(24, 60);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Padding = new Padding(0, 4, 0, 10);
            pnlSearchBar.Size = new Size(634, 44);
            pnlSearchBar.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(32, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search rates by room type, tier, or status...";
            txtSearch.Size = new Size(602, 26);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearchIcon
            // 
            lblSearchIcon.Dock = DockStyle.Left;
            lblSearchIcon.Font = new Font("Segoe UI", 12F);
            lblSearchIcon.Location = new Point(0, 4);
            lblSearchIcon.Name = "lblSearchIcon";
            lblSearchIcon.Size = new Size(32, 30);
            lblSearchIcon.TabIndex = 1;
            lblSearchIcon.Text = "🔍";
            lblSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGridTitle
            // 
            lblGridTitle.Dock = DockStyle.Top;
            lblGridTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGridTitle.ForeColor = Color.FromArgb(31, 58, 95);
            lblGridTitle.Location = new Point(24, 18);
            lblGridTitle.Name = "lblGridTitle";
            lblGridTitle.Size = new Size(634, 42);
            lblGridTitle.TabIndex = 2;
            lblGridTitle.Text = "Configured Room Rates";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // RateManagement
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1200, 720);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "RateManagement";
            Text = "Rate Management — StaySync";
            Load += RateManagement_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            pnlFormContainer.ResumeLayout(false);
            pnlFormScroll.ResumeLayout(false);
            pnlFormScroll.PerformLayout();
            pnlFormFields.ResumeLayout(false);
            pnlFormFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudWeekendSurcharge).EndInit();
            tlpButtons.ResumeLayout(false);
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRates).EndInit();
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnBack;
        private Panel pnlBody;
        private TableLayoutPanel tlpMain;

        private Panel pnlFormContainer;
        private Label lblFormTitle;
        private Panel pnlFormScroll;
        private TableLayoutPanel pnlFormFields;
        private Label lblRateId;
        private TextBox txtRateId;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label lblSeason;
        private ComboBox cmbSeason;
        private Label lblBaseRate;
        private TextBox txtBaseRate;
        private Label lblWeekendSurcharge;
        private NumericUpDown nudWeekendSurcharge;
        private Label lblEffectiveFrom;
        private DateTimePicker dtpEffectiveFrom;
        private Label lblEffectiveTo;
        private DateTimePicker dtpEffectiveTo;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblDescription;
        private TextBox txtDescription;
        private TableLayoutPanel tlpButtons;
        private Button btnSave;
        private Button btnDelete;
        private Button btnClear;

        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private Label lblSearchIcon;
        private TextBox txtSearch;
        private DataGridView dgvRates;
        private DataGridViewTextBoxColumn colRateId;
        private DataGridViewTextBoxColumn colRoomType;
        private DataGridViewTextBoxColumn colSeason;
        private DataGridViewTextBoxColumn colBaseRate;
        private DataGridViewTextBoxColumn colWeekend;
        private DataGridViewTextBoxColumn colEffectiveFrom;
        private DataGridViewTextBoxColumn colEffectiveTo;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colDescription;
    }
}
