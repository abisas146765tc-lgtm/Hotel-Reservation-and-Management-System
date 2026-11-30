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
            lblTitle.Size = new Size(368, 32);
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
            pnlFormFields.Location = new Point(0, 4);
            pnlFormFields.Name = "pnlFormFields";
            pnlFormFields.RowCount = 16;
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
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            pnlFormFields.Size = new Size(381, 520);
            pnlFormFields.TabIndex = 0;
            // 
            // lblReservationId
            // 
            lblReservationId.Dock = DockStyle.Fill;
            lblReservationId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblReservationId.ForeColor = Color.FromArgb(80, 80, 80);
            lblReservationId.Location = new Point(3, 0);
            lblReservationId.Name = "lblReservationId";
            lblReservationId.Size = new Size(375, 24);
            lblReservationId.TabIndex = 0;
            lblReservationId.Text = "Reservation ID";
            lblReservationId.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtReservationId
            // 
            txtReservationId.BackColor = Color.FromArgb(245, 245, 245);
            txtReservationId.Dock = DockStyle.Fill;
            txtReservationId.Font = new Font("Segoe UI", 10.5F);
            txtReservationId.Location = new Point(3, 27);
            txtReservationId.Name = "txtReservationId";
            txtReservationId.PlaceholderText = "Select a reservation from the list";
            txtReservationId.ReadOnly = true;
            txtReservationId.Size = new Size(375, 26);
            txtReservationId.TabIndex = 1;
            // 
            // lblGuestName
            // 
            lblGuestName.Dock = DockStyle.Fill;
            lblGuestName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuestName.ForeColor = Color.FromArgb(80, 80, 80);
            lblGuestName.Location = new Point(3, 60);
            lblGuestName.Name = "lblGuestName";
            lblGuestName.Size = new Size(375, 24);
            lblGuestName.TabIndex = 2;
            lblGuestName.Text = "Guest Name";
            lblGuestName.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtGuestName
            // 
            txtGuestName.Dock = DockStyle.Fill;
            txtGuestName.Font = new Font("Segoe UI", 10.5F);
            txtGuestName.Location = new Point(3, 87);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.PlaceholderText = "Guest full name";
            txtGuestName.Size = new Size(375, 26);
            txtGuestName.TabIndex = 3;
            // 
            // lblRoomNumber
            // 
            lblRoomNumber.Dock = DockStyle.Fill;
            lblRoomNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomNumber.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomNumber.Location = new Point(3, 120);
            lblRoomNumber.Name = "lblRoomNumber";
            lblRoomNumber.Size = new Size(375, 24);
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
            cmbRoomNumber.Location = new Point(3, 147);
            cmbRoomNumber.Name = "cmbRoomNumber";
            cmbRoomNumber.Size = new Size(375, 27);
            cmbRoomNumber.TabIndex = 5;
            // 
            // lblCheckIn
            // 
            lblCheckIn.Dock = DockStyle.Fill;
            lblCheckIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckIn.ForeColor = Color.FromArgb(80, 80, 80);
            lblCheckIn.Location = new Point(3, 180);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(375, 24);
            lblCheckIn.TabIndex = 6;
            lblCheckIn.Text = "Check-In Date";
            lblCheckIn.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Dock = DockStyle.Fill;
            dtpCheckIn.Font = new Font("Segoe UI", 10.5F);
            dtpCheckIn.Format = DateTimePickerFormat.Short;
            dtpCheckIn.Location = new Point(3, 207);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(375, 26);
            dtpCheckIn.TabIndex = 7;
            // 
            // lblCheckOut
            // 
            lblCheckOut.Dock = DockStyle.Fill;
            lblCheckOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckOut.ForeColor = Color.FromArgb(80, 80, 80);
            lblCheckOut.Location = new Point(3, 240);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(375, 24);
            lblCheckOut.TabIndex = 8;
            lblCheckOut.Text = "Check-Out Date";
            lblCheckOut.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Dock = DockStyle.Fill;
            dtpCheckOut.Font = new Font("Segoe UI", 10.5F);
            dtpCheckOut.Format = DateTimePickerFormat.Short;
            dtpCheckOut.Location = new Point(3, 267);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(375, 26);
            dtpCheckOut.TabIndex = 9;
            // 
            // lblGuests
            // 
            lblGuests.Dock = DockStyle.Fill;
            lblGuests.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuests.ForeColor = Color.FromArgb(80, 80, 80);
            lblGuests.Location = new Point(3, 300);
            lblGuests.Name = "lblGuests";
            lblGuests.Size = new Size(375, 24);
            lblGuests.TabIndex = 10;
            lblGuests.Text = "Number of Guests";
            lblGuests.TextAlign = ContentAlignment.BottomLeft;
            // 
            // nudGuests
            // 
            nudGuests.Dock = DockStyle.Fill;
            nudGuests.Font = new Font("Segoe UI", 10.5F);
            nudGuests.Location = new Point(3, 327);
            nudGuests.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudGuests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudGuests.Name = "nudGuests";
            nudGuests.Size = new Size(375, 26);
            nudGuests.TabIndex = 11;
            nudGuests.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(80, 80, 80);
            lblStatus.Location = new Point(3, 360);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(375, 24);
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
            cmbStatus.Location = new Point(3, 387);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(375, 27);
            cmbStatus.TabIndex = 13;
            // 
            // lblNotes
            // 
            lblNotes.Dock = DockStyle.Fill;
            lblNotes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNotes.ForeColor = Color.FromArgb(80, 80, 80);
            lblNotes.Location = new Point(3, 420);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(375, 24);
            lblNotes.TabIndex = 14;
            lblNotes.Text = "Notes";
            lblNotes.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtNotes
            // 
            txtNotes.Dock = DockStyle.Fill;
            txtNotes.Font = new Font("Segoe UI", 10.5F);
            txtNotes.Location = new Point(3, 447);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.PlaceholderText = "Special requests or remarks...";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(375, 70);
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
            tlpButtons.Location = new Point(24, 536);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.Padding = new Padding(0, 12, 0, 0);
            tlpButtons.RowCount = 1;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpButtons.Size = new Size(402, 56);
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
            btnUpdate.Location = new Point(0, 12);
            btnUpdate.Margin = new Padding(0, 0, 8, 0);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(132, 44);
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
            btnCancelBooking.Location = new Point(140, 12);
            btnCancelBooking.Margin = new Padding(0, 0, 8, 0);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(132, 44);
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
            btnClear.Location = new Point(280, 12);
            btnClear.Margin = new Padding(0);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(122, 44);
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
            pnlGridContainer.Location = new Point(470, 0);
            pnlGridContainer.Margin = new Padding(10, 0, 0, 0);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(24, 18, 24, 18);
            pnlGridContainer.Size = new Size(682, 610);
            pnlGridContainer.TabIndex = 1;
            // 
            // dgvReservations
            // 
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AllowUserToDeleteRows = false;
            dgvReservations.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvReservations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservations.BackgroundColor = Color.White;
            dgvReservations.BorderStyle = BorderStyle.None;
            dgvReservations.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dgvReservations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvReservations.ColumnHeadersHeight = 42;
            dgvReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReservations.Columns.AddRange(new DataGridViewColumn[] { colResId, colGuestName, colRoomNumber, colRoomType, colCheckIn, colCheckOut, colGuests, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvReservations.DefaultCellStyle = dataGridViewCellStyle3;
            dgvReservations.Dock = DockStyle.Fill;
            dgvReservations.EnableHeadersVisualStyles = false;
            dgvReservations.GridColor = Color.FromArgb(230, 230, 230);
            dgvReservations.Location = new Point(24, 104);
            dgvReservations.MultiSelect = false;
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.RowTemplate.Height = 36;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.Size = new Size(634, 488);
            dgvReservations.TabIndex = 0;
            dgvReservations.CellClick += dgvReservations_CellClick;
            // 
            // colResId
            // 
            colResId.FillWeight = 60F;
            colResId.HeaderText = "Res #";
            colResId.Name = "colResId";
            colResId.ReadOnly = true;
            // 
            // colGuestName
            // 
            colGuestName.FillWeight = 115F;
            colGuestName.HeaderText = "Guest Name";
            colGuestName.Name = "colGuestName";
            colGuestName.ReadOnly = true;
            // 
            // colRoomNumber
            // 
            colRoomNumber.FillWeight = 65F;
            colRoomNumber.HeaderText = "Room #";
            colRoomNumber.Name = "colRoomNumber";
            colRoomNumber.ReadOnly = true;
            // 
            // colRoomType
            // 
            colRoomType.FillWeight = 80F;
            colRoomType.HeaderText = "Room Type";
            colRoomType.Name = "colRoomType";
            colRoomType.ReadOnly = true;
            // 
            // colCheckIn
            // 
            colCheckIn.FillWeight = 85F;
            colCheckIn.HeaderText = "Check-In";
            colCheckIn.Name = "colCheckIn";
            colCheckIn.ReadOnly = true;
            // 
            // colCheckOut
            // 
            colCheckOut.FillWeight = 85F;
            colCheckOut.HeaderText = "Check-Out";
            colCheckOut.Name = "colCheckOut";
            colCheckOut.ReadOnly = true;
            // 
            // colGuests
            // 
            colGuests.FillWeight = 55F;
            colGuests.HeaderText = "Guests";
            colGuests.Name = "colGuests";
            colGuests.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 80F;
            colStatus.HeaderText = "Status";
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
            txtSearch.PlaceholderText = "Search reservations by ID, guest name, or room #...";
            txtSearch.Size = new Size(442, 26);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // pnlFilterSpacer
            // 
            pnlFilterSpacer.Dock = DockStyle.Right;
            pnlFilterSpacer.Location = new Point(474, 4);
            pnlFilterSpacer.Name = "pnlFilterSpacer";
            pnlFilterSpacer.Size = new Size(10, 30);
            pnlFilterSpacer.TabIndex = 1;
            // 
            // cmbFilterStatus
            // 
            cmbFilterStatus.Dock = DockStyle.Right;
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterStatus.Font = new Font("Segoe UI", 10F);
            cmbFilterStatus.FormattingEnabled = true;
            cmbFilterStatus.Items.AddRange(new object[] { "All Statuses", "Confirmed", "Checked-In", "Checked-Out", "Cancelled" });
            cmbFilterStatus.Location = new Point(484, 4);
            cmbFilterStatus.Name = "cmbFilterStatus";
            cmbFilterStatus.Size = new Size(150, 25);
            cmbFilterStatus.TabIndex = 2;
            // 
            // lblSearchIcon
            // 
            lblSearchIcon.Dock = DockStyle.Left;
            lblSearchIcon.Font = new Font("Segoe UI", 12F);
            lblSearchIcon.Location = new Point(0, 4);
            lblSearchIcon.Name = "lblSearchIcon";
            lblSearchIcon.Size = new Size(32, 30);
            lblSearchIcon.TabIndex = 3;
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
            lblGridTitle.Text = "All Reservations";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // SearchReservation
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1200, 720);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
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
