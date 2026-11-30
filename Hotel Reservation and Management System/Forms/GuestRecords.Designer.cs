namespace Hotel_Reservation_and_Management_System
{
    partial class GuestRecords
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
            lblGuestId = new Label();
            txtGuestId = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblIdType = new Label();
            cmbIdType = new ComboBox();
            lblIdNumber = new Label();
            txtIdNumber = new TextBox();
            lblNationality = new Label();
            txtNationality = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            tlpButtons = new TableLayoutPanel();
            btnSave = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblFormTitle = new Label();
            pnlGridContainer = new Panel();
            dgvGuests = new DataGridView();
            colGuestId = new DataGridViewTextBoxColumn();
            colFullName = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colIdType = new DataGridViewTextBoxColumn();
            colIdNumber = new DataGridViewTextBoxColumn();
            colNationality = new DataGridViewTextBoxColumn();
            colTotalStays = new DataGridViewTextBoxColumn();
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
            ((System.ComponentModel.ISupportInitialize)dgvGuests).BeginInit();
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
            lblTitle.Size = new Size(177, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Guest Records";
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
            pnlFormFields.Controls.Add(lblGuestId, 0, 0);
            pnlFormFields.Controls.Add(txtGuestId, 0, 1);
            pnlFormFields.Controls.Add(lblFullName, 0, 2);
            pnlFormFields.Controls.Add(txtFullName, 0, 3);
            pnlFormFields.Controls.Add(lblPhone, 0, 4);
            pnlFormFields.Controls.Add(txtPhone, 0, 5);
            pnlFormFields.Controls.Add(lblEmail, 0, 6);
            pnlFormFields.Controls.Add(txtEmail, 0, 7);
            pnlFormFields.Controls.Add(lblIdType, 0, 8);
            pnlFormFields.Controls.Add(cmbIdType, 0, 9);
            pnlFormFields.Controls.Add(lblIdNumber, 0, 10);
            pnlFormFields.Controls.Add(txtIdNumber, 0, 11);
            pnlFormFields.Controls.Add(lblNationality, 0, 12);
            pnlFormFields.Controls.Add(txtNationality, 0, 13);
            pnlFormFields.Controls.Add(lblAddress, 0, 14);
            pnlFormFields.Controls.Add(txtAddress, 0, 15);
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
            // lblGuestId
            // 
            lblGuestId.Dock = DockStyle.Fill;
            lblGuestId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuestId.ForeColor = Color.FromArgb(80, 80, 80);
            lblGuestId.Location = new Point(3, 0);
            lblGuestId.Name = "lblGuestId";
            lblGuestId.Size = new Size(375, 24);
            lblGuestId.TabIndex = 0;
            lblGuestId.Text = "Guest ID";
            lblGuestId.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtGuestId
            // 
            txtGuestId.BackColor = Color.FromArgb(245, 245, 245);
            txtGuestId.Dock = DockStyle.Fill;
            txtGuestId.Font = new Font("Segoe UI", 10.5F);
            txtGuestId.Location = new Point(3, 27);
            txtGuestId.Name = "txtGuestId";
            txtGuestId.PlaceholderText = "Auto-generated";
            txtGuestId.ReadOnly = true;
            txtGuestId.Size = new Size(375, 26);
            txtGuestId.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.Dock = DockStyle.Fill;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(80, 80, 80);
            lblFullName.Location = new Point(3, 60);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(375, 24);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name";
            lblFullName.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtFullName
            // 
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.Font = new Font("Segoe UI", 10.5F);
            txtFullName.Location = new Point(3, 87);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "e.g. Maria Clara";
            txtFullName.Size = new Size(375, 26);
            txtFullName.TabIndex = 3;
            // 
            // lblPhone
            // 
            lblPhone.Dock = DockStyle.Fill;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(80, 80, 80);
            lblPhone.Location = new Point(3, 120);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(375, 24);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone Number";
            lblPhone.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtPhone
            // 
            txtPhone.Dock = DockStyle.Fill;
            txtPhone.Font = new Font("Segoe UI", 10.5F);
            txtPhone.Location = new Point(3, 147);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "e.g. +63 912 345 6789";
            txtPhone.Size = new Size(375, 26);
            txtPhone.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(80, 80, 80);
            lblEmail.Location = new Point(3, 180);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(375, 24);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email Address";
            lblEmail.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtEmail
            // 
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Segoe UI", 10.5F);
            txtEmail.Location = new Point(3, 207);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "e.g. guest@email.com";
            txtEmail.Size = new Size(375, 26);
            txtEmail.TabIndex = 7;
            // 
            // lblIdType
            // 
            lblIdType.Dock = DockStyle.Fill;
            lblIdType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIdType.ForeColor = Color.FromArgb(80, 80, 80);
            lblIdType.Location = new Point(3, 240);
            lblIdType.Name = "lblIdType";
            lblIdType.Size = new Size(375, 24);
            lblIdType.TabIndex = 8;
            lblIdType.Text = "ID Type";
            lblIdType.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbIdType
            // 
            cmbIdType.Dock = DockStyle.Fill;
            cmbIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdType.Font = new Font("Segoe UI", 10.5F);
            cmbIdType.FormattingEnabled = true;
            cmbIdType.Items.AddRange(new object[] { "National ID", "Passport", "Driver's License", "Company ID" });
            cmbIdType.Location = new Point(3, 267);
            cmbIdType.Name = "cmbIdType";
            cmbIdType.Size = new Size(375, 27);
            cmbIdType.TabIndex = 9;
            // 
            // lblIdNumber
            // 
            lblIdNumber.Dock = DockStyle.Fill;
            lblIdNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIdNumber.ForeColor = Color.FromArgb(80, 80, 80);
            lblIdNumber.Location = new Point(3, 300);
            lblIdNumber.Name = "lblIdNumber";
            lblIdNumber.Size = new Size(375, 24);
            lblIdNumber.TabIndex = 10;
            lblIdNumber.Text = "ID Number";
            lblIdNumber.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtIdNumber
            // 
            txtIdNumber.Dock = DockStyle.Fill;
            txtIdNumber.Font = new Font("Segoe UI", 10.5F);
            txtIdNumber.Location = new Point(3, 327);
            txtIdNumber.Name = "txtIdNumber";
            txtIdNumber.PlaceholderText = "Enter ID number";
            txtIdNumber.Size = new Size(375, 26);
            txtIdNumber.TabIndex = 11;
            // 
            // lblNationality
            // 
            lblNationality.Dock = DockStyle.Fill;
            lblNationality.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNationality.ForeColor = Color.FromArgb(80, 80, 80);
            lblNationality.Location = new Point(3, 360);
            lblNationality.Name = "lblNationality";
            lblNationality.Size = new Size(375, 24);
            lblNationality.TabIndex = 12;
            lblNationality.Text = "Nationality";
            lblNationality.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtNationality
            // 
            txtNationality.Dock = DockStyle.Fill;
            txtNationality.Font = new Font("Segoe UI", 10.5F);
            txtNationality.Location = new Point(3, 387);
            txtNationality.Name = "txtNationality";
            txtNationality.PlaceholderText = "e.g. Filipino";
            txtNationality.Size = new Size(375, 26);
            txtNationality.TabIndex = 13;
            // 
            // lblAddress
            // 
            lblAddress.Dock = DockStyle.Fill;
            lblAddress.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAddress.ForeColor = Color.FromArgb(80, 80, 80);
            lblAddress.Location = new Point(3, 420);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(375, 24);
            lblAddress.TabIndex = 14;
            lblAddress.Text = "Home Address";
            lblAddress.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtAddress
            // 
            txtAddress.Dock = DockStyle.Fill;
            txtAddress.Font = new Font("Segoe UI", 10.5F);
            txtAddress.Location = new Point(3, 447);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Street, City, Province / Country";
            txtAddress.ScrollBars = ScrollBars.Vertical;
            txtAddress.Size = new Size(375, 70);
            txtAddress.TabIndex = 15;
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
            btnSave.Text = "➕  Save Guest";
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
            lblFormTitle.Text = "Guest Profile";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblFormTitle.UseMnemonic = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvGuests);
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
            // dgvGuests
            // 
            dgvGuests.AllowUserToAddRows = false;
            dgvGuests.AllowUserToDeleteRows = false;
            dgvGuests.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvGuests.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvGuests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGuests.BackgroundColor = Color.White;
            dgvGuests.BorderStyle = BorderStyle.None;
            dgvGuests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dgvGuests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvGuests.ColumnHeadersHeight = 42;
            dgvGuests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGuests.Columns.AddRange(new DataGridViewColumn[] { colGuestId, colFullName, colPhone, colEmail, colIdType, colIdNumber, colNationality, colTotalStays });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvGuests.DefaultCellStyle = dataGridViewCellStyle3;
            dgvGuests.Dock = DockStyle.Fill;
            dgvGuests.EnableHeadersVisualStyles = false;
            dgvGuests.GridColor = Color.FromArgb(230, 230, 230);
            dgvGuests.Location = new Point(24, 104);
            dgvGuests.MultiSelect = false;
            dgvGuests.Name = "dgvGuests";
            dgvGuests.ReadOnly = true;
            dgvGuests.RowHeadersVisible = false;
            dgvGuests.RowTemplate.Height = 36;
            dgvGuests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGuests.Size = new Size(634, 488);
            dgvGuests.TabIndex = 0;
            dgvGuests.CellClick += dgvGuests_CellClick;
            // 
            // colGuestId
            // 
            colGuestId.FillWeight = 45F;
            colGuestId.HeaderText = "ID";
            colGuestId.Name = "colGuestId";
            colGuestId.ReadOnly = true;
            // 
            // colFullName
            // 
            colFullName.FillWeight = 110F;
            colFullName.HeaderText = "Full Name";
            colFullName.Name = "colFullName";
            colFullName.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.FillWeight = 90F;
            colPhone.HeaderText = "Phone";
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.FillWeight = 120F;
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colIdType
            // 
            colIdType.FillWeight = 80F;
            colIdType.HeaderText = "ID Type";
            colIdType.Name = "colIdType";
            colIdType.ReadOnly = true;
            // 
            // colIdNumber
            // 
            colIdNumber.FillWeight = 85F;
            colIdNumber.HeaderText = "ID #";
            colIdNumber.Name = "colIdNumber";
            colIdNumber.ReadOnly = true;
            // 
            // colNationality
            // 
            colNationality.FillWeight = 75F;
            colNationality.HeaderText = "Nationality";
            colNationality.Name = "colNationality";
            colNationality.ReadOnly = true;
            // 
            // colTotalStays
            // 
            colTotalStays.FillWeight = 50F;
            colTotalStays.HeaderText = "Stays";
            colTotalStays.Name = "colTotalStays";
            colTotalStays.ReadOnly = true;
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
            txtSearch.PlaceholderText = "Search guests by name, phone, email, or ID number...";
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
            lblGridTitle.Text = "Guest Directory";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // GuestRecords
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1200, 720);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "GuestRecords";
            Text = "Guest Records — StaySync";
            Load += GuestRecords_Load;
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
            ((System.ComponentModel.ISupportInitialize)dgvGuests).EndInit();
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
        private Label lblGuestId;
        private TextBox txtGuestId;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblIdType;
        private ComboBox cmbIdType;
        private Label lblIdNumber;
        private TextBox txtIdNumber;
        private Label lblNationality;
        private TextBox txtNationality;
        private Label lblAddress;
        private TextBox txtAddress;
        private TableLayoutPanel tlpButtons;
        private Button btnSave;
        private Button btnDelete;
        private Button btnClear;

        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private Label lblSearchIcon;
        private TextBox txtSearch;
        private DataGridView dgvGuests;
        private DataGridViewTextBoxColumn colGuestId;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colIdType;
        private DataGridViewTextBoxColumn colIdNumber;
        private DataGridViewTextBoxColumn colNationality;
        private DataGridViewTextBoxColumn colTotalStays;
    }
}
