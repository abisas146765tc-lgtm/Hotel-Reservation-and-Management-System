namespace Hotel_Reservation_and_Management_System
{
    partial class CheckIn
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
            cmbRoomNumber = new ComboBox();
            lblIdType = new Label();
            cmbIdType = new ComboBox();
            lblIdNumber = new Label();
            txtIdNumber = new TextBox();
            lblCheckInDate = new Label();
            dtpCheckInDate = new DateTimePicker();
            lblDeposit = new Label();
            txtDeposit = new TextBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            tlpButtons = new TableLayoutPanel();
            btnCheckIn = new Button();
            btnClear = new Button();
            lblFormTitle = new Label();
            pnlGridContainer = new Panel();
            dgvArrivals = new DataGridView();
            colResId = new DataGridViewTextBoxColumn();
            colGuestName = new DataGridViewTextBoxColumn();
            colContact = new DataGridViewTextBoxColumn();
            colRoomNumber = new DataGridViewTextBoxColumn();
            colRoomType = new DataGridViewTextBoxColumn();
            colExpectedCheckIn = new DataGridViewTextBoxColumn();
            colNights = new DataGridViewTextBoxColumn();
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
            ((System.ComponentModel.ISupportInitialize)dgvArrivals).BeginInit();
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
            lblTitle.Size = new Size(273, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Guest Check-In";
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
            pnlFormFields.Controls.Add(cmbRoomNumber, 0, 5);
            pnlFormFields.Controls.Add(lblIdType, 0, 6);
            pnlFormFields.Controls.Add(cmbIdType, 0, 7);
            pnlFormFields.Controls.Add(lblIdNumber, 0, 8);
            pnlFormFields.Controls.Add(txtIdNumber, 0, 9);
            pnlFormFields.Controls.Add(lblCheckInDate, 0, 10);
            pnlFormFields.Controls.Add(dtpCheckInDate, 0, 11);
            pnlFormFields.Controls.Add(lblDeposit, 0, 12);
            pnlFormFields.Controls.Add(txtDeposit, 0, 13);
            pnlFormFields.Controls.Add(lblNotes, 0, 14);
            pnlFormFields.Controls.Add(txtNotes, 0, 15);
            pnlFormFields.Dock = DockStyle.Top;
            pnlFormFields.Location = new Point(0, 6);
            pnlFormFields.Margin = new Padding(4);
            pnlFormFields.Name = "pnlFormFields";
            pnlFormFields.RowCount = 16;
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
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            pnlFormFields.Size = new Size(572, 786);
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
            txtReservationId.PlaceholderText = "Select an arrival from the list";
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
            lblRoomNumber.Text = "Assigned Room #";
            lblRoomNumber.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbRoomNumber
            // 
            cmbRoomNumber.Dock = DockStyle.Fill;
            cmbRoomNumber.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomNumber.Font = new Font("Segoe UI", 10.5F);
            cmbRoomNumber.FormattingEnabled = true;
            cmbRoomNumber.Location = new Point(4, 220);
            cmbRoomNumber.Margin = new Padding(4);
            cmbRoomNumber.Name = "cmbRoomNumber";
            cmbRoomNumber.Size = new Size(564, 38);
            cmbRoomNumber.TabIndex = 5;
            // 
            // lblIdType
            // 
            lblIdType.Dock = DockStyle.Fill;
            lblIdType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIdType.ForeColor = Color.FromArgb(80, 80, 80);
            lblIdType.Location = new Point(4, 270);
            lblIdType.Margin = new Padding(4, 0, 4, 0);
            lblIdType.Name = "lblIdType";
            lblIdType.Size = new Size(564, 36);
            lblIdType.TabIndex = 6;
            lblIdType.Text = "Valid ID Type";
            lblIdType.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbIdType
            // 
            cmbIdType.Dock = DockStyle.Fill;
            cmbIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdType.Font = new Font("Segoe UI", 10.5F);
            cmbIdType.FormattingEnabled = true;
            cmbIdType.Items.AddRange(new object[] { "National ID", "Passport", "Driver's License", "Company ID" });
            cmbIdType.Location = new Point(4, 310);
            cmbIdType.Margin = new Padding(4);
            cmbIdType.Name = "cmbIdType";
            cmbIdType.Size = new Size(564, 38);
            cmbIdType.TabIndex = 7;
            // 
            // lblIdNumber
            // 
            lblIdNumber.Dock = DockStyle.Fill;
            lblIdNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIdNumber.ForeColor = Color.FromArgb(80, 80, 80);
            lblIdNumber.Location = new Point(4, 360);
            lblIdNumber.Margin = new Padding(4, 0, 4, 0);
            lblIdNumber.Name = "lblIdNumber";
            lblIdNumber.Size = new Size(564, 36);
            lblIdNumber.TabIndex = 8;
            lblIdNumber.Text = "ID / Passport Number";
            lblIdNumber.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtIdNumber
            // 
            txtIdNumber.Dock = DockStyle.Fill;
            txtIdNumber.Font = new Font("Segoe UI", 10.5F);
            txtIdNumber.Location = new Point(4, 400);
            txtIdNumber.Margin = new Padding(4);
            txtIdNumber.Name = "txtIdNumber";
            txtIdNumber.PlaceholderText = "Enter ID number";
            txtIdNumber.Size = new Size(564, 35);
            txtIdNumber.TabIndex = 9;
            // 
            // lblCheckInDate
            // 
            lblCheckInDate.Dock = DockStyle.Fill;
            lblCheckInDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckInDate.ForeColor = Color.FromArgb(80, 80, 80);
            lblCheckInDate.Location = new Point(4, 450);
            lblCheckInDate.Margin = new Padding(4, 0, 4, 0);
            lblCheckInDate.Name = "lblCheckInDate";
            lblCheckInDate.Size = new Size(564, 36);
            lblCheckInDate.TabIndex = 10;
            lblCheckInDate.Text = "Actual Check-In Date & Time";
            lblCheckInDate.TextAlign = ContentAlignment.BottomLeft;
            lblCheckInDate.UseMnemonic = false;
            // 
            // dtpCheckInDate
            // 
            dtpCheckInDate.CustomFormat = "MM/dd/yyyy hh:mm tt";
            dtpCheckInDate.Dock = DockStyle.Fill;
            dtpCheckInDate.Font = new Font("Segoe UI", 10.5F);
            dtpCheckInDate.Format = DateTimePickerFormat.Custom;
            dtpCheckInDate.Location = new Point(4, 490);
            dtpCheckInDate.Margin = new Padding(4);
            dtpCheckInDate.Name = "dtpCheckInDate";
            dtpCheckInDate.Size = new Size(564, 35);
            dtpCheckInDate.TabIndex = 11;
            // 
            // lblDeposit
            // 
            lblDeposit.Dock = DockStyle.Fill;
            lblDeposit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDeposit.ForeColor = Color.FromArgb(80, 80, 80);
            lblDeposit.Location = new Point(4, 540);
            lblDeposit.Margin = new Padding(4, 0, 4, 0);
            lblDeposit.Name = "lblDeposit";
            lblDeposit.Size = new Size(564, 36);
            lblDeposit.TabIndex = 12;
            lblDeposit.Text = "Security Deposit (₱)";
            lblDeposit.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtDeposit
            // 
            txtDeposit.Dock = DockStyle.Fill;
            txtDeposit.Font = new Font("Segoe UI", 10.5F);
            txtDeposit.Location = new Point(4, 580);
            txtDeposit.Margin = new Padding(4);
            txtDeposit.Name = "txtDeposit";
            txtDeposit.PlaceholderText = "e.g. 50.00";
            txtDeposit.Size = new Size(564, 35);
            txtDeposit.TabIndex = 13;
            // 
            // lblNotes
            // 
            lblNotes.Dock = DockStyle.Fill;
            lblNotes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNotes.ForeColor = Color.FromArgb(80, 80, 80);
            lblNotes.Location = new Point(4, 630);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(564, 36);
            lblNotes.TabIndex = 14;
            lblNotes.Text = "Check-In Notes";
            lblNotes.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtNotes
            // 
            txtNotes.Dock = DockStyle.Fill;
            txtNotes.Font = new Font("Segoe UI", 10.5F);
            txtNotes.Location = new Point(4, 670);
            txtNotes.Margin = new Padding(4);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.PlaceholderText = "Keycard issued, vehicle plate, luggage count...";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(564, 112);
            txtNotes.TabIndex = 15;
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 2;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpButtons.Controls.Add(btnCheckIn, 0, 0);
            tlpButtons.Controls.Add(btnClear, 1, 0);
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
            // btnCheckIn
            // 
            btnCheckIn.BackColor = Color.FromArgb(42, 157, 143);
            btnCheckIn.Cursor = Cursors.Hand;
            btnCheckIn.Dock = DockStyle.Fill;
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.Location = new Point(0, 18);
            btnCheckIn.Margin = new Padding(0, 0, 15, 0);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(377, 66);
            btnCheckIn.TabIndex = 0;
            btnCheckIn.Text = "✔  Confirm Check-In";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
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
            btnClear.Location = new Point(392, 18);
            btnClear.Margin = new Padding(0);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(212, 66);
            btnClear.TabIndex = 1;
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
            lblFormTitle.Text = "Check-In Details";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblFormTitle.UseMnemonic = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvArrivals);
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
            // dgvArrivals
            // 
            dgvArrivals.AllowUserToAddRows = false;
            dgvArrivals.AllowUserToDeleteRows = false;
            dgvArrivals.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvArrivals.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvArrivals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvArrivals.ScrollBars = ScrollBars.Both;
            dgvArrivals.BackgroundColor = Color.White;
            dgvArrivals.BorderStyle = BorderStyle.None;
            dgvArrivals.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvArrivals.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvArrivals.ColumnHeadersHeight = 42;
            dgvArrivals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvArrivals.Columns.AddRange(new DataGridViewColumn[] { colResId, colGuestName, colContact, colRoomNumber, colRoomType, colExpectedCheckIn, colNights, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvArrivals.DefaultCellStyle = dataGridViewCellStyle3;
            dgvArrivals.Dock = DockStyle.Fill;
            dgvArrivals.EnableHeadersVisualStyles = false;
            dgvArrivals.GridColor = Color.FromArgb(230, 230, 230);
            dgvArrivals.Location = new Point(36, 156);
            dgvArrivals.Margin = new Padding(4);
            dgvArrivals.MultiSelect = false;
            dgvArrivals.Name = "dgvArrivals";
            dgvArrivals.ReadOnly = true;
            dgvArrivals.RowHeadersVisible = false;
            dgvArrivals.RowHeadersWidth = 62;
            dgvArrivals.RowTemplate.Height = 36;
            dgvArrivals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArrivals.Size = new Size(950, 702);
            dgvArrivals.TabIndex = 0;
            dgvArrivals.CellClick += dgvArrivals_CellClick;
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
            // colContact
            // 
            colContact.FillWeight = 90F;
            colContact.HeaderText = "Contact";
            colContact.MinimumWidth = 8;
            colContact.Name = "colContact";
            colContact.ReadOnly = true;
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
            // colExpectedCheckIn
            // 
            colExpectedCheckIn.FillWeight = 85F;
            colExpectedCheckIn.HeaderText = "Check-In";
            colExpectedCheckIn.MinimumWidth = 8;
            colExpectedCheckIn.Name = "colExpectedCheckIn";
            colExpectedCheckIn.ReadOnly = true;
            // 
            // colNights
            // 
            colNights.FillWeight = 55F;
            colNights.HeaderText = "Nights";
            colNights.MinimumWidth = 8;
            colNights.Name = "colNights";
            colNights.ReadOnly = true;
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
            txtSearch.PlaceholderText = "Search pending arrivals by reservation #, guest name, or room...";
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
            lblGridTitle.Text = "Pending Arrivals (Confirmed Reservations)";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // CheckIn
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1800, 1050);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(4);
            Name = "CheckIn";
            Text = "Guest Check-In — StaySync";
            Load += CheckIn_Load;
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
            ((System.ComponentModel.ISupportInitialize)dgvArrivals).EndInit();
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
        private ComboBox cmbRoomNumber;
        private Label lblIdType;
        private ComboBox cmbIdType;
        private Label lblIdNumber;
        private TextBox txtIdNumber;
        private Label lblCheckInDate;
        private DateTimePicker dtpCheckInDate;
        private Label lblDeposit;
        private TextBox txtDeposit;
        private Label lblNotes;
        private TextBox txtNotes;
        private TableLayoutPanel tlpButtons;
        private Button btnCheckIn;
        private Button btnClear;

        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private Label lblSearchIcon;
        private TextBox txtSearch;
        private DataGridView dgvArrivals;
        private DataGridViewTextBoxColumn colResId;
        private DataGridViewTextBoxColumn colGuestName;
        private DataGridViewTextBoxColumn colContact;
        private DataGridViewTextBoxColumn colRoomNumber;
        private DataGridViewTextBoxColumn colRoomType;
        private DataGridViewTextBoxColumn colExpectedCheckIn;
        private DataGridViewTextBoxColumn colNights;
        private DataGridViewTextBoxColumn colStatus;
    }
}
