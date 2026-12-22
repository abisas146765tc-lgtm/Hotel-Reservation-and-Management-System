namespace Hotel_Reservation_and_Management_System
{
    partial class SearchReservation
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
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
            lblCheckIn = new Label();
            dtpCheckIn = new DateTimePicker();
            lblCheckOut = new Label();
            dtpCheckOut = new DateTimePicker();
            lblGuests = new Label();
            nudGuests = new NumericUpDown();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            tlpButtons = new TableLayoutPanel();
            btnUpdate = new Button();
            btnCancelBooking = new Button();
            btnClear = new Button();
            lblFormTitle = new Label();
            pnlGridContainer = new Panel();
            dgvReservations = new DataGridView();
            colResId = new DataGridViewTextBoxColumn();
            colGuestName = new DataGridViewTextBoxColumn();
            colRoomNumber = new DataGridViewTextBoxColumn();
            colRoomType = new DataGridViewTextBoxColumn();
            colCheckIn = new DataGridViewTextBoxColumn();
            colCheckOut = new DataGridViewTextBoxColumn();
            colGuests = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlSearchBar = new Panel();
            txtSearch = new TextBox();
            pnlFilterSpacer = new Panel();
            cmbFilterStatus = new ComboBox();
            lblSearchIcon = new Label();
            lblGridTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlFormContainer.SuspendLayout();
            pnlFormScroll.SuspendLayout();
            pnlFormFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudGuests).BeginInit();
            tlpButtons.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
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
            lblTitle.Size = new Size(541, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Search & Manage Reservations";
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
            pnlFormFields.Controls.Add(lblCheckIn, 0, 6);
            pnlFormFields.Controls.Add(dtpCheckIn, 0, 7);
            pnlFormFields.Controls.Add(lblCheckOut, 0, 8);
            pnlFormFields.Controls.Add(dtpCheckOut, 0, 9);
            pnlFormFields.Controls.Add(lblGuests, 0, 10);
            pnlFormFields.Controls.Add(nudGuests, 0, 11);
            pnlFormFields.Controls.Add(lblStatus, 0, 12);
            pnlFormFields.Controls.Add(cmbStatus, 0, 13);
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
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 114F));
            pnlFormFields.Size = new Size(572, 780);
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
            txtReservationId.PlaceholderText = "Select a reservation from the list";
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
            txtGuestName.Dock = DockStyle.Fill;
            txtGuestName.Font = new Font("Segoe UI", 10.5F);
            txtGuestName.Location = new Point(4, 130);
            txtGuestName.Margin = new Padding(4);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.PlaceholderText = "Guest full name";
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
            // lblCheckIn
            // 
            lblCheckIn.Dock = DockStyle.Fill;
            lblCheckIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckIn.ForeColor = Color.FromArgb(80, 80, 80);
            lblCheckIn.Location = new Point(4, 270);
            lblCheckIn.Margin = new Padding(4, 0, 4, 0);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(564, 36);
            lblCheckIn.TabIndex = 6;
            lblCheckIn.Text = "Check-In Date";
            lblCheckIn.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Dock = DockStyle.Fill;
            dtpCheckIn.Font = new Font("Segoe UI", 10.5F);
            dtpCheckIn.Format = DateTimePickerFormat.Short;
            dtpCheckIn.Location = new Point(4, 310);
            dtpCheckIn.Margin = new Padding(4);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(564, 35);
            dtpCheckIn.TabIndex = 7;
            // 
            // lblCheckOut
            // 
            lblCheckOut.Dock = DockStyle.Fill;
            lblCheckOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckOut.ForeColor = Color.FromArgb(80, 80, 80);
            lblCheckOut.Location = new Point(4, 360);
            lblCheckOut.Margin = new Padding(4, 0, 4, 0);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(564, 36);
            lblCheckOut.TabIndex = 8;
            lblCheckOut.Text = "Check-Out Date";
            lblCheckOut.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Dock = DockStyle.Fill;
            dtpCheckOut.Font = new Font("Segoe UI", 10.5F);
            dtpCheckOut.Format = DateTimePickerFormat.Short;
            dtpCheckOut.Location = new Point(4, 400);
            dtpCheckOut.Margin = new Padding(4);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(564, 35);
            dtpCheckOut.TabIndex = 9;
            // 
            // lblGuests
            // 
            lblGuests.Dock = DockStyle.Fill;
            lblGuests.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuests.ForeColor = Color.FromArgb(80, 80, 80);
            lblGuests.Location = new Point(4, 450);
            lblGuests.Margin = new Padding(4, 0, 4, 0);
            lblGuests.Name = "lblGuests";
            lblGuests.Size = new Size(564, 36);
            lblGuests.TabIndex = 10;
            lblGuests.Text = "Number of Guests";
            lblGuests.TextAlign = ContentAlignment.BottomLeft;
            // 
            // nudGuests
            // 
            nudGuests.Dock = DockStyle.Fill;
            nudGuests.Font = new Font("Segoe UI", 10.5F);
            nudGuests.Location = new Point(4, 490);
            nudGuests.Margin = new Padding(4);
            nudGuests.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudGuests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudGuests.Name = "nudGuests";
            nudGuests.Size = new Size(564, 35);
            nudGuests.TabIndex = 11;
            nudGuests.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(80, 80, 80);
            lblStatus.Location = new Point(4, 540);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(564, 36);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Reservation Status";
            lblStatus.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbStatus
            // 
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10.5F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Confirmed", "Checked-In", "Checked-Out", "Cancelled" });
            cmbStatus.Location = new Point(4, 580);
            cmbStatus.Margin = new Padding(4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(564, 38);
            cmbStatus.TabIndex = 13;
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
            lblNotes.Text = "Notes";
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
            txtNotes.PlaceholderText = "Special requests or remarks...";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(564, 106);
            txtNotes.TabIndex = 15;
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 3;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpButtons.Controls.Add(btnUpdate, 0, 0);
            tlpButtons.Controls.Add(btnCancelBooking, 1, 0);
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
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(42, 157, 143);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(0, 18);
            btnUpdate.Margin = new Padding(0, 0, 12, 0);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(199, 66);
            btnUpdate.TabIndex = 0;
            btnUpdate.Text = "💾  Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.BackColor = Color.FromArgb(200, 60, 60);
            btnCancelBooking.Cursor = Cursors.Hand;
            btnCancelBooking.Dock = DockStyle.Fill;
            btnCancelBooking.FlatAppearance.BorderSize = 0;
            btnCancelBooking.FlatStyle = FlatStyle.Flat;
            btnCancelBooking.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelBooking.ForeColor = Color.White;
            btnCancelBooking.Location = new Point(211, 18);
            btnCancelBooking.Margin = new Padding(0, 0, 12, 0);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(199, 66);
            btnCancelBooking.TabIndex = 1;
            btnCancelBooking.Text = "🚫  Cancel";
            btnCancelBooking.UseVisualStyleBackColor = false;
            btnCancelBooking.Click += btnCancelBooking_Click;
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
            lblFormTitle.Text = "Reservation Details";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblFormTitle.UseMnemonic = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvReservations);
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
            // dgvReservations
            // 
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AllowUserToDeleteRows = false;
            dgvReservations.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(248, 250, 252);
            dgvReservations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvReservations.ScrollBars = ScrollBars.Both;
            dgvReservations.BackgroundColor = Color.White;
            dgvReservations.BorderStyle = BorderStyle.None;
            dgvReservations.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvReservations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvReservations.ColumnHeadersHeight = 42;
            dgvReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReservations.Columns.AddRange(new DataGridViewColumn[] { colResId, colGuestName, colRoomNumber, colRoomType, colCheckIn, colCheckOut, colGuests, colStatus });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle6.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvReservations.DefaultCellStyle = dataGridViewCellStyle6;
            dgvReservations.Dock = DockStyle.Fill;
            dgvReservations.EnableHeadersVisualStyles = false;
            dgvReservations.GridColor = Color.FromArgb(230, 230, 230);
            dgvReservations.Location = new Point(36, 156);
            dgvReservations.Margin = new Padding(4);
            dgvReservations.MultiSelect = false;
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.RowHeadersWidth = 62;
            dgvReservations.RowTemplate.Height = 36;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.Size = new Size(950, 702);
            dgvReservations.TabIndex = 0;
            dgvReservations.CellClick += dgvReservations_CellClick;
            dgvReservations.CellContentClick += dgvReservations_CellContentClick;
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
            colGuestName.FillWeight = 115F;
            colGuestName.HeaderText = "Guest Name";
            colGuestName.MinimumWidth = 8;
            colGuestName.Name = "colGuestName";
            colGuestName.ReadOnly = true;
            // 
            // colRoomNumber
            // 
            colRoomNumber.FillWeight = 65F;
            colRoomNumber.HeaderText = "Room #";
            colRoomNumber.MinimumWidth = 8;
            colRoomNumber.Name = "colRoomNumber";
            colRoomNumber.ReadOnly = true;
            // 
            // colRoomType
            // 
            colRoomType.FillWeight = 80F;
            colRoomType.HeaderText = "Room Type";
            colRoomType.MinimumWidth = 8;
            colRoomType.Name = "colRoomType";
            colRoomType.ReadOnly = true;
            // 
            // colCheckIn
            // 
            colCheckIn.FillWeight = 85F;
            colCheckIn.HeaderText = "Check-In";
            colCheckIn.MinimumWidth = 8;
            colCheckIn.Name = "colCheckIn";
            colCheckIn.ReadOnly = true;
            // 
            // colCheckOut
            // 
            colCheckOut.FillWeight = 85F;
            colCheckOut.HeaderText = "Check-Out";
            colCheckOut.MinimumWidth = 8;
            colCheckOut.Name = "colCheckOut";
            colCheckOut.ReadOnly = true;
            // 
            // colGuests
            // 
            colGuests.FillWeight = 55F;
            colGuests.HeaderText = "Guests";
            colGuests.MinimumWidth = 8;
            colGuests.Name = "colGuests";
            colGuests.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 80F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Controls.Add(pnlFilterSpacer);
            pnlSearchBar.Controls.Add(cmbFilterStatus);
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
            txtSearch.PlaceholderText = "Search reservations by ID, guest name, or room #...";
            txtSearch.Size = new Size(664, 35);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // pnlFilterSpacer
            // 
            pnlFilterSpacer.Dock = DockStyle.Right;
            pnlFilterSpacer.Location = new Point(712, 6);
            pnlFilterSpacer.Margin = new Padding(4);
            pnlFilterSpacer.Name = "pnlFilterSpacer";
            pnlFilterSpacer.Size = new Size(15, 45);
            pnlFilterSpacer.TabIndex = 1;
            // 
            // cmbFilterStatus
            // 
            cmbFilterStatus.Dock = DockStyle.Right;
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterStatus.Font = new Font("Segoe UI", 10F);
            cmbFilterStatus.FormattingEnabled = true;
            cmbFilterStatus.Items.AddRange(new object[] { "All Statuses", "Confirmed", "Checked-In", "Checked-Out", "Cancelled" });
            cmbFilterStatus.Location = new Point(727, 6);
            cmbFilterStatus.Margin = new Padding(4);
            cmbFilterStatus.Name = "cmbFilterStatus";
            cmbFilterStatus.Size = new Size(223, 36);
            cmbFilterStatus.TabIndex = 2;
            // 
            // lblSearchIcon
            // 
            lblSearchIcon.Dock = DockStyle.Left;
            lblSearchIcon.Font = new Font("Segoe UI", 12F);
            lblSearchIcon.Location = new Point(0, 6);
            lblSearchIcon.Margin = new Padding(4, 0, 4, 0);
            lblSearchIcon.Name = "lblSearchIcon";
            lblSearchIcon.Size = new Size(48, 45);
            lblSearchIcon.TabIndex = 3;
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
            lblGridTitle.Text = "All Reservations";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // SearchReservation
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1800, 1050);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(4);
            Name = "SearchReservation";
            Text = "Search & Manage Reservations — StaySync";
            Load += SearchReservation_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            pnlFormContainer.ResumeLayout(false);
            pnlFormScroll.ResumeLayout(false);
            pnlFormScroll.PerformLayout();
            pnlFormFields.ResumeLayout(false);
            pnlFormFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudGuests).EndInit();
            tlpButtons.ResumeLayout(false);
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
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
        private Label lblCheckIn;
        private DateTimePicker dtpCheckIn;
        private Label lblCheckOut;
        private DateTimePicker dtpCheckOut;
        private Label lblGuests;
        private NumericUpDown nudGuests;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblNotes;
        private TextBox txtNotes;
        private TableLayoutPanel tlpButtons;
        private Button btnUpdate;
        private Button btnCancelBooking;
        private Button btnClear;

        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private Label lblSearchIcon;
        private TextBox txtSearch;
        private Panel pnlFilterSpacer;
        private ComboBox cmbFilterStatus;
        private DataGridView dgvReservations;
        private DataGridViewTextBoxColumn colResId;
        private DataGridViewTextBoxColumn colGuestName;
        private DataGridViewTextBoxColumn colRoomNumber;
        private DataGridViewTextBoxColumn colRoomType;
        private DataGridViewTextBoxColumn colCheckIn;
        private DataGridViewTextBoxColumn colCheckOut;
        private DataGridViewTextBoxColumn colGuests;
        private DataGridViewTextBoxColumn colStatus;
    }
}
