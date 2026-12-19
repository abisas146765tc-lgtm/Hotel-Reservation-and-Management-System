namespace Hotel_Reservation_and_Management_System
{
    partial class NewReservation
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
            lblGuestName = new Label();
            txtGuestName = new TextBox();
            lblContact = new Label();
            txtContact = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblRoomType = new Label();
            cmbRoomType = new ComboBox();
            lblRoomNumber = new Label();
            cmbRoomNumber = new ComboBox();
            lblCheckIn = new Label();
            dtpCheckIn = new DateTimePicker();
            lblCheckOut = new Label();
            dtpCheckOut = new DateTimePicker();
            lblGuests = new Label();
            nudGuests = new NumericUpDown();
            lblNotes = new Label();
            txtNotes = new TextBox();
            tlpButtons = new TableLayoutPanel();
            btnCreate = new Button();
            btnClear = new Button();
            lblFormTitle = new Label();
            pnlGridContainer = new Panel();
            dgvRooms = new DataGridView();
            colRoomNumber = new DataGridViewTextBoxColumn();
            colRoomType = new DataGridViewTextBoxColumn();
            colCapacity = new DataGridViewTextBoxColumn();
            colRate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();
            pnlSearchBar = new Panel();
            txtSearch = new TextBox();
            pnlFilterSpacer = new Panel();
            cmbFilterRoomType = new ComboBox();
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
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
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
            lblTitle.Size = new Size(304, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "New Reservation";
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
            pnlFormFields.Controls.Add(lblGuestName, 0, 0);
            pnlFormFields.Controls.Add(txtGuestName, 0, 1);
            pnlFormFields.Controls.Add(lblContact, 0, 2);
            pnlFormFields.Controls.Add(txtContact, 0, 3);
            pnlFormFields.Controls.Add(lblEmail, 0, 4);
            pnlFormFields.Controls.Add(txtEmail, 0, 5);
            pnlFormFields.Controls.Add(lblRoomType, 0, 6);
            pnlFormFields.Controls.Add(cmbRoomType, 0, 7);
            pnlFormFields.Controls.Add(lblRoomNumber, 0, 8);
            pnlFormFields.Controls.Add(cmbRoomNumber, 0, 9);
            pnlFormFields.Controls.Add(lblCheckIn, 0, 10);
            pnlFormFields.Controls.Add(dtpCheckIn, 0, 11);
            pnlFormFields.Controls.Add(lblCheckOut, 0, 12);
            pnlFormFields.Controls.Add(dtpCheckOut, 0, 13);
            pnlFormFields.Controls.Add(lblGuests, 0, 14);
            pnlFormFields.Controls.Add(nudGuests, 0, 15);
            pnlFormFields.Controls.Add(lblNotes, 0, 16);
            pnlFormFields.Controls.Add(txtNotes, 0, 17);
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
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 114F));
            pnlFormFields.Size = new Size(572, 870);
            pnlFormFields.TabIndex = 0;
            // 
            // lblGuestName
            // 
            lblGuestName.Dock = DockStyle.Fill;
            lblGuestName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuestName.ForeColor = Color.FromArgb(80, 80, 80);
            lblGuestName.Location = new Point(4, 0);
            lblGuestName.Margin = new Padding(4, 0, 4, 0);
            lblGuestName.Name = "lblGuestName";
            lblGuestName.Size = new Size(564, 36);
            lblGuestName.TabIndex = 0;
            lblGuestName.Text = "Guest Full Name";
            lblGuestName.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtGuestName
            // 
            txtGuestName.Dock = DockStyle.Fill;
            txtGuestName.Font = new Font("Segoe UI", 10.5F);
            txtGuestName.Location = new Point(4, 40);
            txtGuestName.Margin = new Padding(4);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.PlaceholderText = "e.g. John Doe";
            txtGuestName.Size = new Size(564, 35);
            txtGuestName.TabIndex = 1;
            // 
            // lblContact
            // 
            lblContact.Dock = DockStyle.Fill;
            lblContact.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblContact.ForeColor = Color.FromArgb(80, 80, 80);
            lblContact.Location = new Point(4, 90);
            lblContact.Margin = new Padding(4, 0, 4, 0);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(564, 36);
            lblContact.TabIndex = 2;
            lblContact.Text = "Contact Number";
            lblContact.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtContact
            // 
            txtContact.Dock = DockStyle.Fill;
            txtContact.Font = new Font("Segoe UI", 10.5F);
            txtContact.Location = new Point(4, 130);
            txtContact.Margin = new Padding(4);
            txtContact.Name = "txtContact";
            txtContact.PlaceholderText = "e.g. +63 912 345 6789";
            txtContact.Size = new Size(564, 35);
            txtContact.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(80, 80, 80);
            lblEmail.Location = new Point(4, 180);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(564, 36);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email Address";
            lblEmail.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtEmail
            // 
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Segoe UI", 10.5F);
            txtEmail.Location = new Point(4, 220);
            txtEmail.Margin = new Padding(4);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "e.g. guest@email.com";
            txtEmail.Size = new Size(564, 35);
            txtEmail.TabIndex = 5;
            // 
            // lblRoomType
            // 
            lblRoomType.Dock = DockStyle.Fill;
            lblRoomType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomType.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomType.Location = new Point(4, 270);
            lblRoomType.Margin = new Padding(4, 0, 4, 0);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(564, 36);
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
            cmbRoomType.Items.AddRange(new object[] { "Single", "Double", "Suite", "Deluxe", "Family", "Penthouse" });
            cmbRoomType.Location = new Point(4, 310);
            cmbRoomType.Margin = new Padding(4);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(564, 38);
            cmbRoomType.TabIndex = 7;
            // 
            // lblRoomNumber
            // 
            lblRoomNumber.Dock = DockStyle.Fill;
            lblRoomNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomNumber.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomNumber.Location = new Point(4, 360);
            lblRoomNumber.Margin = new Padding(4, 0, 4, 0);
            lblRoomNumber.Name = "lblRoomNumber";
            lblRoomNumber.Size = new Size(564, 36);
            lblRoomNumber.TabIndex = 8;
            lblRoomNumber.Text = "Room Number";
            lblRoomNumber.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbRoomNumber
            // 
            cmbRoomNumber.Dock = DockStyle.Fill;
            cmbRoomNumber.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomNumber.Font = new Font("Segoe UI", 10.5F);
            cmbRoomNumber.FormattingEnabled = true;
            cmbRoomNumber.Location = new Point(4, 400);
            cmbRoomNumber.Margin = new Padding(4);
            cmbRoomNumber.Name = "cmbRoomNumber";
            cmbRoomNumber.Size = new Size(564, 38);
            cmbRoomNumber.TabIndex = 9;
            // 
            // lblCheckIn
            // 
            lblCheckIn.Dock = DockStyle.Fill;
            lblCheckIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckIn.ForeColor = Color.FromArgb(80, 80, 80);
            lblCheckIn.Location = new Point(4, 450);
            lblCheckIn.Margin = new Padding(4, 0, 4, 0);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(564, 36);
            lblCheckIn.TabIndex = 10;
            lblCheckIn.Text = "Check-In Date";
            lblCheckIn.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Dock = DockStyle.Fill;
            dtpCheckIn.Font = new Font("Segoe UI", 10.5F);
            dtpCheckIn.Format = DateTimePickerFormat.Short;
            dtpCheckIn.Location = new Point(4, 490);
            dtpCheckIn.Margin = new Padding(4);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(564, 35);
            dtpCheckIn.TabIndex = 11;
            // 
            // lblCheckOut
            // 
            lblCheckOut.Dock = DockStyle.Fill;
            lblCheckOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCheckOut.ForeColor = Color.FromArgb(80, 80, 80);
            lblCheckOut.Location = new Point(4, 540);
            lblCheckOut.Margin = new Padding(4, 0, 4, 0);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(564, 36);
            lblCheckOut.TabIndex = 12;
            lblCheckOut.Text = "Check-Out Date";
            lblCheckOut.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Dock = DockStyle.Fill;
            dtpCheckOut.Font = new Font("Segoe UI", 10.5F);
            dtpCheckOut.Format = DateTimePickerFormat.Short;
            dtpCheckOut.Location = new Point(4, 580);
            dtpCheckOut.Margin = new Padding(4);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(564, 35);
            dtpCheckOut.TabIndex = 13;
            // 
            // lblGuests
            // 
            lblGuests.Dock = DockStyle.Fill;
            lblGuests.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuests.ForeColor = Color.FromArgb(80, 80, 80);
            lblGuests.Location = new Point(4, 630);
            lblGuests.Margin = new Padding(4, 0, 4, 0);
            lblGuests.Name = "lblGuests";
            lblGuests.Size = new Size(564, 36);
            lblGuests.TabIndex = 14;
            lblGuests.Text = "Number of Guests";
            lblGuests.TextAlign = ContentAlignment.BottomLeft;
            // 
            // nudGuests
            // 
            nudGuests.Dock = DockStyle.Fill;
            nudGuests.Font = new Font("Segoe UI", 10.5F);
            nudGuests.Location = new Point(4, 670);
            nudGuests.Margin = new Padding(4);
            nudGuests.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudGuests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudGuests.Name = "nudGuests";
            nudGuests.Size = new Size(564, 35);
            nudGuests.TabIndex = 15;
            nudGuests.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblNotes
            // 
            lblNotes.Dock = DockStyle.Fill;
            lblNotes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNotes.ForeColor = Color.FromArgb(80, 80, 80);
            lblNotes.Location = new Point(4, 720);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(564, 36);
            lblNotes.TabIndex = 16;
            lblNotes.Text = "Special Requests / Notes";
            lblNotes.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtNotes
            // 
            txtNotes.Dock = DockStyle.Fill;
            txtNotes.Font = new Font("Segoe UI", 10.5F);
            txtNotes.Location = new Point(4, 760);
            txtNotes.Margin = new Padding(4);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.PlaceholderText = "Early check-in, extra pillows, airport pickup...";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(564, 106);
            txtNotes.TabIndex = 17;
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 2;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpButtons.Controls.Add(btnCreate, 0, 0);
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
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(42, 157, 143);
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.Dock = DockStyle.Fill;
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(0, 18);
            btnCreate.Margin = new Padding(0, 0, 15, 0);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(377, 66);
            btnCreate.TabIndex = 0;
            btnCreate.Text = "➕  Book Reservation";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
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
            lblFormTitle.Text = "Reservation Details";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblFormTitle.UseMnemonic = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvRooms);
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
            // dgvRooms
            // 
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvRooms.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = Color.White;
            dgvRooms.BorderStyle = BorderStyle.None;
            dgvRooms.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dgvRooms.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRooms.ColumnHeadersHeight = 42;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRooms.Columns.AddRange(new DataGridViewColumn[] { colRoomNumber, colRoomType, colCapacity, colRate, colStatus, colNotes });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRooms.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRooms.Dock = DockStyle.Fill;
            dgvRooms.EnableHeadersVisualStyles = false;
            dgvRooms.GridColor = Color.FromArgb(230, 230, 230);
            dgvRooms.Location = new Point(36, 156);
            dgvRooms.Margin = new Padding(4);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.RowHeadersWidth = 62;
            dgvRooms.RowTemplate.Height = 36;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(950, 702);
            dgvRooms.TabIndex = 0;
            dgvRooms.CellClick += dgvRooms_CellClick;
            // 
            // colRoomNumber
            // 
            colRoomNumber.FillWeight = 70F;
            colRoomNumber.HeaderText = "Room #";
            colRoomNumber.MinimumWidth = 8;
            colRoomNumber.Name = "colRoomNumber";
            colRoomNumber.ReadOnly = true;
            // 
            // colRoomType
            // 
            colRoomType.FillWeight = 90F;
            colRoomType.HeaderText = "Room Type";
            colRoomType.MinimumWidth = 8;
            colRoomType.Name = "colRoomType";
            colRoomType.ReadOnly = true;
            // 
            // colCapacity
            // 
            colCapacity.FillWeight = 70F;
            colCapacity.HeaderText = "Capacity";
            colCapacity.MinimumWidth = 8;
            colCapacity.Name = "colCapacity";
            colCapacity.ReadOnly = true;
            // 
            // colRate
            // 
            colRate.FillWeight = 85F;
            colRate.HeaderText = "Rate/Night";
            colRate.MinimumWidth = 8;
            colRate.Name = "colRate";
            colRate.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 80F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colNotes
            // 
            colNotes.FillWeight = 130F;
            colNotes.HeaderText = "Notes";
            colNotes.MinimumWidth = 8;
            colNotes.Name = "colNotes";
            colNotes.ReadOnly = true;
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Controls.Add(pnlFilterSpacer);
            pnlSearchBar.Controls.Add(cmbFilterRoomType);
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
            txtSearch.PlaceholderText = "Search available rooms by room # or type...";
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
            // cmbFilterRoomType
            // 
            cmbFilterRoomType.Dock = DockStyle.Right;
            cmbFilterRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterRoomType.Font = new Font("Segoe UI", 10F);
            cmbFilterRoomType.FormattingEnabled = true;
            cmbFilterRoomType.Items.AddRange(new object[] { "All Types", "Single", "Double", "Suite", "Deluxe", "Family", "Penthouse" });
            cmbFilterRoomType.Location = new Point(727, 6);
            cmbFilterRoomType.Margin = new Padding(4);
            cmbFilterRoomType.Name = "cmbFilterRoomType";
            cmbFilterRoomType.Size = new Size(223, 36);
            cmbFilterRoomType.TabIndex = 2;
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
            lblGridTitle.Text = "Available Rooms";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // NewReservation
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1800, 1050);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(4);
            Name = "NewReservation";
            Text = "New Reservation — StaySync";
            Load += NewReservation_Load;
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
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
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
        private Label lblGuestName;
        private TextBox txtGuestName;
        private Label lblContact;
        private TextBox txtContact;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label lblRoomNumber;
        private ComboBox cmbRoomNumber;
        private Label lblCheckIn;
        private DateTimePicker dtpCheckIn;
        private Label lblCheckOut;
        private DateTimePicker dtpCheckOut;
        private Label lblGuests;
        private NumericUpDown nudGuests;
        private Label lblNotes;
        private TextBox txtNotes;
        private TableLayoutPanel tlpButtons;
        private Button btnCreate;
        private Button btnClear;

        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private Label lblSearchIcon;
        private TextBox txtSearch;
        private Panel pnlFilterSpacer;
        private ComboBox cmbFilterRoomType;
        private DataGridView dgvRooms;
        private DataGridViewTextBoxColumn colRoomNumber;
        private DataGridViewTextBoxColumn colRoomType;
        private DataGridViewTextBoxColumn colCapacity;
        private DataGridViewTextBoxColumn colRate;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colNotes;
    }
}
