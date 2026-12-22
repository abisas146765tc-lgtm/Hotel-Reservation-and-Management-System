namespace Hotel_Reservation_and_Management_System
{
    partial class CheckOut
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
            lblReservationId = new Label();
            txtReservationId = new TextBox();
            lblGuestName = new Label();
            txtGuestName = new TextBox();
            lblRoomNumber = new Label();
            txtRoomNumber = new TextBox();
            lblCheckInDate = new Label();
            txtCheckInDate = new TextBox();
            lblCheckOutDate = new Label();
            dtpCheckOutDate = new DateTimePicker();
            lblRoomCharges = new Label();
            txtRoomCharges = new TextBox();
            lblExtraCharges = new Label();
            txtExtraCharges = new TextBox();
            lblTotalDue = new Label();
            txtTotalDue = new TextBox();
            lblRoomCondition = new Label();
            cmbRoomCondition = new ComboBox();
            tlpButtons = new TableLayoutPanel();
            btnCheckOut = new Button();
            btnBilling = new Button();
            btnClear = new Button();
            lblFormTitle = new Label();
            pnlGridContainer = new Panel();
            dgvCheckedIn = new DataGridView();
            colResId = new DataGridViewTextBoxColumn();
            colGuestName = new DataGridViewTextBoxColumn();
            colRoomNumber = new DataGridViewTextBoxColumn();
            colRoomType = new DataGridViewTextBoxColumn();
            colCheckInDate = new DataGridViewTextBoxColumn();
            colExpectedCheckOut = new DataGridViewTextBoxColumn();
            colBalance = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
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
            tlpButtons.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCheckedIn).BeginInit();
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
            lblTitle.Size = new Size(303, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Guest Check-Out";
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
            tlpMain.Controls.Add(pnlFormContainer, 0, 0);
            tlpMain.Controls.Add(pnlGridContainer, 1, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(36, 30);
            tlpMain.Margin = new Padding(4);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1728, 885);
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
            pnlFormContainer.Margin = new Padding(0, 0, 15, 0);
            pnlFormContainer.Name = "pnlFormContainer";
            pnlFormContainer.Padding = new Padding(36, 27, 36, 27);
            pnlFormContainer.Size = new Size(676, 885);
            pnlFormContainer.TabIndex = 0;
            // 
            // pnlFormScroll
            // 
            pnlFormScroll.AutoScroll = true;
            pnlFormScroll.Controls.Add(pnlFormFields);
            pnlFormScroll.Dock = DockStyle.Fill;
            pnlFormScroll.Location = new Point(36, 90);
            pnlFormScroll.Margin = new Padding(4);
            pnlFormScroll.Name = "pnlFormScroll";
            pnlFormScroll.Padding = new Padding(0, 6, 6, 6);
            pnlFormScroll.Size = new Size(604, 684);
            pnlFormScroll.TabIndex = 0;
            // 
            // pnlFormFields
            // 
            pnlFormFields.AutoSize = true;
            pnlFormFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFormFields.ColumnCount = 1;
            pnlFormFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlFormFields.Controls.Add(lblReservationId, 0, 0);
            pnlFormFields.Controls.Add(txtReservationId, 0, 1);
            pnlFormFields.Controls.Add(lblGuestName, 0, 2);
            pnlFormFields.Controls.Add(txtGuestName, 0, 3);
            pnlFormFields.Controls.Add(lblRoomNumber, 0, 4);
            pnlFormFields.Controls.Add(txtRoomNumber, 0, 5);
            pnlFormFields.Controls.Add(lblCheckInDate, 0, 6);
            pnlFormFields.Controls.Add(txtCheckInDate, 0, 7);
            pnlFormFields.Controls.Add(lblCheckOutDate, 0, 8);
            pnlFormFields.Controls.Add(dtpCheckOutDate, 0, 9);
            pnlFormFields.Controls.Add(lblRoomCharges, 0, 10);
            pnlFormFields.Controls.Add(txtRoomCharges, 0, 11);
            pnlFormFields.Controls.Add(lblExtraCharges, 0, 12);
            pnlFormFields.Controls.Add(txtExtraCharges, 0, 13);
            pnlFormFields.Controls.Add(lblTotalDue, 0, 14);
            pnlFormFields.Controls.Add(txtTotalDue, 0, 15);
            pnlFormFields.Controls.Add(lblRoomCondition, 0, 16);
            pnlFormFields.Controls.Add(cmbRoomCondition, 0, 17);
            pnlFormFields.Dock = DockStyle.Top;
            pnlFormFields.Location = new Point(0, 6);
            pnlFormFields.Margin = new Padding(4);
            pnlFormFields.Name = "pnlFormFields";
            pnlFormFields.RowCount = 18;
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            pnlFormFields.Size = new Size(572, 810);
            pnlFormFields.TabIndex = 0;
            // 
            // lblReservationId
            // 
            lblReservationId.Dock = DockStyle.Fill;
            lblReservationId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblReservationId.ForeColor = Color.FromArgb(80, 80, 80);
            lblReservationId.Location = new Point(4, 0);
            lblReservationId.Margin = new Padding(4, 0, 4, 0);
            lblReservationId.Name = "lblReservationId";
            lblReservationId.Size = new Size(564, 36);
            lblReservationId.TabIndex = 0;
            lblReservationId.Text = "Reservation ID";
            lblReservationId.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtReservationId
            // 
            txtReservationId.BackColor = Color.FromArgb(245, 245, 245);
            txtReservationId.Dock = DockStyle.Fill;
            txtReservationId.Font = new Font("Segoe UI", 10.5F);
            txtReservationId.Location = new Point(4, 40);
            txtReservationId.Margin = new Padding(4);
            txtReservationId.Name = "txtReservationId";
            txtReservationId.PlaceholderText = "Select a checked-in guest";
            txtReservationId.ReadOnly = true;
            txtReservationId.Size = new Size(564, 35);
            txtReservationId.TabIndex = 1;
            // 
            // lblGuestName
            // 
            lblGuestName.Dock = DockStyle.Fill;
            lblGuestName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuestName.ForeColor = Color.FromArgb(80, 80, 80);
            lblGuestName.Location = new Point(4, 90);
            lblGuestName.Margin = new Padding(4, 0, 4, 0);
            lblGuestName.Name = "lblGuestName";
            lblGuestName.Size = new Size(564, 36);
            lblGuestName.TabIndex = 2;
            lblGuestName.Text = "Guest Name";
            lblGuestName.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtGuestName
            // 
            txtGuestName.BackColor = Color.FromArgb(245, 245, 245);
            txtGuestName.Dock = DockStyle.Fill;
            txtGuestName.Font = new Font("Segoe UI", 10.5F);
            txtGuestName.Location = new Point(4, 130);
            txtGuestName.Margin = new Padding(4);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.ReadOnly = true;
            txtGuestName.Size = new Size(564, 35);
            txtGuestName.TabIndex = 3;
            // 
            // lblRoomNumber
            // 
            lblRoomNumber.Dock = DockStyle.Fill;
            lblRoomNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomNumber.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomNumber.Location = new Point(4, 180);
            lblRoomNumber.Margin = new Padding(4, 0, 4, 0);
            lblRoomNumber.Name = "lblRoomNumber";
            lblRoomNumber.Size = new Size(564, 36);
            lblRoomNumber.TabIndex = 4;
            lblRoomNumber.Text = "Room Number";
            lblRoomNumber.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtRoomNumber
            // 
            txtRoomNumber.BackColor = Color.FromArgb(245, 245, 245);
            txtRoomNumber.Dock = DockStyle.Fill;
            txtRoomNumber.Font = new Font("Segoe UI", 10.5F);
            txtRoomNumber.Location = new Point(4, 220);
            txtRoomNumber.Margin = new Padding(4);
            txtRoomNumber.Name = "txtRoomNumber";
            txtRoomNumber.ReadOnly = true;
            txtRoomNumber.Size = new Size(564, 35);
            txtRoomNumber.TabIndex = 5;
            // 
            // lblCheckInDate
            // 
            lblCheckInDate.Dock = DockStyle.Fill;
            lblCheckInDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckInDate.ForeColor = Color.FromArgb(80, 80, 80);
            lblCheckInDate.Location = new Point(4, 270);
            lblCheckInDate.Margin = new Padding(4, 0, 4, 0);
            lblCheckInDate.Name = "lblCheckInDate";
            lblCheckInDate.Size = new Size(564, 36);
            lblCheckInDate.TabIndex = 6;
            lblCheckInDate.Text = "Check-In Date";
            lblCheckInDate.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtCheckInDate
            // 
            txtCheckInDate.BackColor = Color.FromArgb(245, 245, 245);
            txtCheckInDate.Dock = DockStyle.Fill;
            txtCheckInDate.Font = new Font("Segoe UI", 10.5F);
            txtCheckInDate.Location = new Point(4, 310);
            txtCheckInDate.Margin = new Padding(4);
            txtCheckInDate.Name = "txtCheckInDate";
            txtCheckInDate.ReadOnly = true;
            txtCheckInDate.Size = new Size(564, 35);
            txtCheckInDate.TabIndex = 7;
            // 
            // lblCheckOutDate
            // 
            lblCheckOutDate.Dock = DockStyle.Fill;
            lblCheckOutDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckOutDate.ForeColor = Color.FromArgb(80, 80, 80);
            lblCheckOutDate.Location = new Point(4, 360);
            lblCheckOutDate.Margin = new Padding(4, 0, 4, 0);
            lblCheckOutDate.Name = "lblCheckOutDate";
            lblCheckOutDate.Size = new Size(564, 36);
            lblCheckOutDate.TabIndex = 8;
            lblCheckOutDate.Text = "Actual Check-Out Date & Time";
            lblCheckOutDate.TextAlign = ContentAlignment.BottomLeft;
            lblCheckOutDate.UseMnemonic = false;
            // 
            // dtpCheckOutDate
            // 
            dtpCheckOutDate.CustomFormat = "MM/dd/yyyy hh:mm tt";
            dtpCheckOutDate.Dock = DockStyle.Fill;
            dtpCheckOutDate.Font = new Font("Segoe UI", 10.5F);
            dtpCheckOutDate.Format = DateTimePickerFormat.Custom;
            dtpCheckOutDate.Location = new Point(4, 400);
            dtpCheckOutDate.Margin = new Padding(4);
            dtpCheckOutDate.Name = "dtpCheckOutDate";
            dtpCheckOutDate.Size = new Size(564, 35);
            dtpCheckOutDate.TabIndex = 9;
            // 
            // lblRoomCharges
            // 
            lblRoomCharges.Dock = DockStyle.Fill;
            lblRoomCharges.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomCharges.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomCharges.Location = new Point(4, 450);
            lblRoomCharges.Margin = new Padding(4, 0, 4, 0);
            lblRoomCharges.Name = "lblRoomCharges";
            lblRoomCharges.Size = new Size(564, 36);
            lblRoomCharges.TabIndex = 10;
            lblRoomCharges.Text = "Room Charges (₱)";
            lblRoomCharges.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtRoomCharges
            // 
            txtRoomCharges.BackColor = Color.FromArgb(245, 245, 245);
            txtRoomCharges.Dock = DockStyle.Fill;
            txtRoomCharges.Font = new Font("Segoe UI", 10.5F);
            txtRoomCharges.Location = new Point(4, 490);
            txtRoomCharges.Margin = new Padding(4);
            txtRoomCharges.Name = "txtRoomCharges";
            txtRoomCharges.ReadOnly = true;
            txtRoomCharges.Size = new Size(564, 35);
            txtRoomCharges.TabIndex = 11;
            // 
            // lblExtraCharges
            // 
            lblExtraCharges.Dock = DockStyle.Fill;
            lblExtraCharges.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblExtraCharges.ForeColor = Color.FromArgb(80, 80, 80);
            lblExtraCharges.Location = new Point(4, 540);
            lblExtraCharges.Margin = new Padding(4, 0, 4, 0);
            lblExtraCharges.Name = "lblExtraCharges";
            lblExtraCharges.Size = new Size(564, 36);
            lblExtraCharges.TabIndex = 12;
            lblExtraCharges.Text = "Extra Charges / Damages (₱)";
            lblExtraCharges.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtExtraCharges
            // 
            txtExtraCharges.Dock = DockStyle.Fill;
            txtExtraCharges.Font = new Font("Segoe UI", 10.5F);
            txtExtraCharges.Location = new Point(4, 580);
            txtExtraCharges.Margin = new Padding(4);
            txtExtraCharges.Name = "txtExtraCharges";
            txtExtraCharges.PlaceholderText = "e.g. 0.00";
            txtExtraCharges.Size = new Size(564, 35);
            txtExtraCharges.TabIndex = 13;
            // 
            // lblTotalDue
            // 
            lblTotalDue.Dock = DockStyle.Fill;
            lblTotalDue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotalDue.ForeColor = Color.FromArgb(31, 58, 95);
            lblTotalDue.Location = new Point(4, 630);
            lblTotalDue.Margin = new Padding(4, 0, 4, 0);
            lblTotalDue.Name = "lblTotalDue";
            lblTotalDue.Size = new Size(564, 36);
            lblTotalDue.TabIndex = 14;
            lblTotalDue.Text = "Total Amount Due (₱)";
            lblTotalDue.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtTotalDue
            // 
            txtTotalDue.BackColor = Color.FromArgb(238, 245, 244);
            txtTotalDue.Dock = DockStyle.Fill;
            txtTotalDue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            txtTotalDue.ForeColor = Color.FromArgb(31, 58, 95);
            txtTotalDue.Location = new Point(4, 670);
            txtTotalDue.Margin = new Padding(4);
            txtTotalDue.Name = "txtTotalDue";
            txtTotalDue.ReadOnly = true;
            txtTotalDue.Size = new Size(564, 35);
            txtTotalDue.TabIndex = 15;
            // 
            // lblRoomCondition
            // 
            lblRoomCondition.Dock = DockStyle.Fill;
            lblRoomCondition.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomCondition.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomCondition.Location = new Point(4, 720);
            lblRoomCondition.Margin = new Padding(4, 0, 4, 0);
            lblRoomCondition.Name = "lblRoomCondition";
            lblRoomCondition.Size = new Size(564, 36);
            lblRoomCondition.TabIndex = 16;
            lblRoomCondition.Text = "Room Inspection Status";
            lblRoomCondition.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbRoomCondition
            // 
            cmbRoomCondition.Dock = DockStyle.Fill;
            cmbRoomCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomCondition.Font = new Font("Segoe UI", 10.5F);
            cmbRoomCondition.FormattingEnabled = true;
            cmbRoomCondition.Items.AddRange(new object[] { "Good / Clean", "Needs Housekeeping", "Maintenance Required" });
            cmbRoomCondition.Location = new Point(4, 760);
            cmbRoomCondition.Margin = new Padding(4);
            cmbRoomCondition.Name = "cmbRoomCondition";
            cmbRoomCondition.Size = new Size(564, 38);
            cmbRoomCondition.TabIndex = 17;
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 3;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpButtons.Controls.Add(btnCheckOut, 0, 0);
            tlpButtons.Controls.Add(btnBilling, 1, 0);
            tlpButtons.Controls.Add(btnClear, 2, 0);
            tlpButtons.Dock = DockStyle.Bottom;
            tlpButtons.Location = new Point(36, 774);
            tlpButtons.Margin = new Padding(4);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.Padding = new Padding(0, 18, 0, 0);
            tlpButtons.RowCount = 1;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpButtons.Size = new Size(604, 84);
            tlpButtons.TabIndex = 1;
            // 
            // btnCheckOut
            // 
            btnCheckOut.BackColor = Color.FromArgb(42, 157, 143);
            btnCheckOut.Cursor = Cursors.Hand;
            btnCheckOut.Dock = DockStyle.Fill;
            btnCheckOut.FlatAppearance.BorderSize = 0;
            btnCheckOut.FlatStyle = FlatStyle.Flat;
            btnCheckOut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckOut.ForeColor = Color.White;
            btnCheckOut.Location = new Point(0, 18);
            btnCheckOut.Margin = new Padding(0, 0, 12, 0);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(217, 66);
            btnCheckOut.TabIndex = 0;
            btnCheckOut.Text = "✔  Check-Out";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // btnBilling
            // 
            btnBilling.BackColor = Color.FromArgb(31, 58, 95);
            btnBilling.Cursor = Cursors.Hand;
            btnBilling.Dock = DockStyle.Fill;
            btnBilling.FlatAppearance.BorderSize = 0;
            btnBilling.FlatStyle = FlatStyle.Flat;
            btnBilling.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBilling.ForeColor = Color.White;
            btnBilling.Location = new Point(229, 18);
            btnBilling.Margin = new Padding(0, 0, 12, 0);
            btnBilling.Name = "btnBilling";
            btnBilling.Size = new Size(181, 66);
            btnBilling.TabIndex = 1;
            btnBilling.Text = "\U0001f9fe  Billing";
            btnBilling.UseVisualStyleBackColor = false;
            btnBilling.Click += btnBilling_Click;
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
            btnClear.Location = new Point(422, 18);
            btnClear.Margin = new Padding(0);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(182, 66);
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
            lblFormTitle.Location = new Point(36, 27);
            lblFormTitle.Margin = new Padding(4, 0, 4, 0);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(604, 63);
            lblFormTitle.TabIndex = 2;
            lblFormTitle.Text = "Check-Out Summary";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblFormTitle.UseMnemonic = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvCheckedIn);
            pnlGridContainer.Controls.Add(pnlSearchBar);
            pnlGridContainer.Controls.Add(lblGridTitle);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(706, 0);
            pnlGridContainer.Margin = new Padding(15, 0, 0, 0);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(36, 27, 36, 27);
            pnlGridContainer.Size = new Size(1022, 885);
            pnlGridContainer.TabIndex = 1;
            // 
            // dgvCheckedIn
            // 
            dgvCheckedIn.AllowUserToAddRows = false;
            dgvCheckedIn.AllowUserToDeleteRows = false;
            dgvCheckedIn.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvCheckedIn.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCheckedIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvCheckedIn.ScrollBars = ScrollBars.Both;
            dgvCheckedIn.BackgroundColor = Color.White;
            dgvCheckedIn.BorderStyle = BorderStyle.None;
            dgvCheckedIn.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCheckedIn.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCheckedIn.ColumnHeadersHeight = 42;
            dgvCheckedIn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCheckedIn.Columns.AddRange(new DataGridViewColumn[] { colResId, colGuestName, colRoomNumber, colRoomType, colCheckInDate, colExpectedCheckOut, colBalance, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCheckedIn.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCheckedIn.Dock = DockStyle.Fill;
            dgvCheckedIn.EnableHeadersVisualStyles = false;
            dgvCheckedIn.GridColor = Color.FromArgb(230, 230, 230);
            dgvCheckedIn.Location = new Point(36, 156);
            dgvCheckedIn.Margin = new Padding(4);
            dgvCheckedIn.MultiSelect = false;
            dgvCheckedIn.Name = "dgvCheckedIn";
            dgvCheckedIn.ReadOnly = true;
            dgvCheckedIn.RowHeadersVisible = false;
            dgvCheckedIn.RowHeadersWidth = 62;
            dgvCheckedIn.RowTemplate.Height = 36;
            dgvCheckedIn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCheckedIn.Size = new Size(950, 702);
            dgvCheckedIn.TabIndex = 0;
            dgvCheckedIn.CellClick += dgvCheckedIn_CellClick;
            // 
            // colResId
            // 
            colResId.FillWeight = 60F;
            colResId.HeaderText = "Res #";
            colResId.MinimumWidth = 8;
            colResId.Name = "colResId";
            colResId.ReadOnly = true;
            // 
            // colGuestName
            // 
            colGuestName.FillWeight = 110F;
            colGuestName.HeaderText = "Guest Name";
            colGuestName.MinimumWidth = 8;
            colGuestName.Name = "colGuestName";
            colGuestName.ReadOnly = true;
            // 
            // colRoomNumber
            // 
            colRoomNumber.FillWeight = 60F;
            colRoomNumber.HeaderText = "Room #";
            colRoomNumber.MinimumWidth = 8;
            colRoomNumber.Name = "colRoomNumber";
            colRoomNumber.ReadOnly = true;
            // 
            // colRoomType
            // 
            colRoomType.FillWeight = 75F;
            colRoomType.HeaderText = "Type";
            colRoomType.MinimumWidth = 8;
            colRoomType.Name = "colRoomType";
            colRoomType.ReadOnly = true;
            // 
            // colCheckInDate
            // 
            colCheckInDate.FillWeight = 85F;
            colCheckInDate.HeaderText = "Checked-In";
            colCheckInDate.MinimumWidth = 8;
            colCheckInDate.Name = "colCheckInDate";
            colCheckInDate.ReadOnly = true;
            // 
            // colExpectedCheckOut
            // 
            colExpectedCheckOut.FillWeight = 85F;
            colExpectedCheckOut.HeaderText = "Check-Out";
            colExpectedCheckOut.MinimumWidth = 8;
            colExpectedCheckOut.Name = "colExpectedCheckOut";
            colExpectedCheckOut.ReadOnly = true;
            // 
            // colBalance
            // 
            colBalance.FillWeight = 75F;
            colBalance.HeaderText = "Balance";
            colBalance.MinimumWidth = 8;
            colBalance.Name = "colBalance";
            colBalance.ReadOnly = true;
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
            txtSearch.PlaceholderText = "Search checked-in guests by reservation #, name, or room #...";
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
            lblGridTitle.Text = "Currently Checked-In Guests";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // CheckOut
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1800, 1050);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(4);
            Name = "CheckOut";
            Text = "Guest Check-Out — StaySync";
            Load += CheckOut_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            pnlFormContainer.ResumeLayout(false);
            pnlFormScroll.ResumeLayout(false);
            pnlFormScroll.PerformLayout();
            pnlFormFields.ResumeLayout(false);
            pnlFormFields.PerformLayout();
            tlpButtons.ResumeLayout(false);
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCheckedIn).EndInit();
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
        private Label lblReservationId;
        private TextBox txtReservationId;
        private Label lblGuestName;
        private TextBox txtGuestName;
        private Label lblRoomNumber;
        private TextBox txtRoomNumber;
        private Label lblCheckInDate;
        private TextBox txtCheckInDate;
        private Label lblCheckOutDate;
        private DateTimePicker dtpCheckOutDate;
        private Label lblRoomCharges;
        private TextBox txtRoomCharges;
        private Label lblExtraCharges;
        private TextBox txtExtraCharges;
        private Label lblTotalDue;
        private TextBox txtTotalDue;
        private Label lblRoomCondition;
        private ComboBox cmbRoomCondition;
        private TableLayoutPanel tlpButtons;
        private Button btnCheckOut;
        private Button btnBilling;
        private Button btnClear;

        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private Label lblSearchIcon;
        private TextBox txtSearch;
        private DataGridView dgvCheckedIn;
        private DataGridViewTextBoxColumn colResId;
        private DataGridViewTextBoxColumn colGuestName;
        private DataGridViewTextBoxColumn colRoomNumber;
        private DataGridViewTextBoxColumn colRoomType;
        private DataGridViewTextBoxColumn colCheckInDate;
        private DataGridViewTextBoxColumn colExpectedCheckOut;
        private DataGridViewTextBoxColumn colBalance;
        private DataGridViewTextBoxColumn colStatus;
    }
}
