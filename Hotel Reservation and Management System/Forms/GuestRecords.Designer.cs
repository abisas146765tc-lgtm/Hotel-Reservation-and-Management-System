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
            lblClassification = new Label();
            txtIdNumber = new TextBox();
            lblIdNumber = new Label();
            lblGuestId = new Label();
            txtGuestId = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            cmbClassification = new ComboBox();
            tlpButtons = new TableLayoutPanel();
            btnSave = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblFormTitle = new Label();
            pnlGridContainer = new Panel();
            dgvGuests = new DataGridView();
            colGuestId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colIdNumber = new DataGridViewTextBoxColumn();
            colClassification = new DataGridViewTextBoxColumn();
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
            lblTitle.Size = new Size(260, 48);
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
            pnlFormFields.Controls.Add(lblClassification, 0, 10);
            pnlFormFields.Controls.Add(txtIdNumber, 0, 9);
            pnlFormFields.Controls.Add(lblIdNumber, 0, 8);
            pnlFormFields.Controls.Add(lblGuestId, 0, 0);
            pnlFormFields.Controls.Add(txtGuestId, 0, 1);
            pnlFormFields.Controls.Add(lblFullName, 0, 2);
            pnlFormFields.Controls.Add(txtFullName, 0, 3);
            pnlFormFields.Controls.Add(lblPhone, 0, 4);
            pnlFormFields.Controls.Add(txtPhone, 0, 5);
            pnlFormFields.Controls.Add(lblEmail, 0, 6);
            pnlFormFields.Controls.Add(txtEmail, 0, 7);
            pnlFormFields.Controls.Add(cmbClassification, 0, 11);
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
            // lblClassification
            // 
            lblClassification.Dock = DockStyle.Fill;
            lblClassification.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblClassification.ForeColor = Color.FromArgb(80, 80, 80);
            lblClassification.Location = new Point(4, 450);
            lblClassification.Margin = new Padding(4, 0, 4, 0);
            lblClassification.Name = "lblClassification";
            lblClassification.Size = new Size(564, 36);
            lblClassification.TabIndex = 18;
            lblClassification.Text = "Classification";
            lblClassification.TextAlign = ContentAlignment.BottomLeft;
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
            txtIdNumber.TabIndex = 17;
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
            lblIdNumber.TabIndex = 16;
            lblIdNumber.Text = "ID Number";
            lblIdNumber.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblGuestId
            // 
            lblGuestId.Dock = DockStyle.Fill;
            lblGuestId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuestId.ForeColor = Color.FromArgb(80, 80, 80);
            lblGuestId.Location = new Point(4, 0);
            lblGuestId.Margin = new Padding(4, 0, 4, 0);
            lblGuestId.Name = "lblGuestId";
            lblGuestId.Size = new Size(564, 36);
            lblGuestId.TabIndex = 0;
            lblGuestId.Text = "Guest ID";
            lblGuestId.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtGuestId
            // 
            txtGuestId.BackColor = Color.FromArgb(245, 245, 245);
            txtGuestId.Dock = DockStyle.Fill;
            txtGuestId.Font = new Font("Segoe UI", 10.5F);
            txtGuestId.Location = new Point(4, 40);
            txtGuestId.Margin = new Padding(4);
            txtGuestId.Name = "txtGuestId";
            txtGuestId.PlaceholderText = "Auto-generated";
            txtGuestId.ReadOnly = true;
            txtGuestId.Size = new Size(564, 35);
            txtGuestId.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.Dock = DockStyle.Fill;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(80, 80, 80);
            lblFullName.Location = new Point(4, 90);
            lblFullName.Margin = new Padding(4, 0, 4, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(564, 36);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name";
            lblFullName.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtFullName
            // 
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.Font = new Font("Segoe UI", 10.5F);
            txtFullName.Location = new Point(4, 130);
            txtFullName.Margin = new Padding(4);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "e.g. Maria Clara";
            txtFullName.Size = new Size(564, 35);
            txtFullName.TabIndex = 3;
            // 
            // lblPhone
            // 
            lblPhone.Dock = DockStyle.Fill;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(80, 80, 80);
            lblPhone.Location = new Point(4, 180);
            lblPhone.Margin = new Padding(4, 0, 4, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(564, 36);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone Number";
            lblPhone.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtPhone
            // 
            txtPhone.Dock = DockStyle.Fill;
            txtPhone.Font = new Font("Segoe UI", 10.5F);
            txtPhone.Location = new Point(4, 220);
            txtPhone.Margin = new Padding(4);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "e.g. +63 912 345 6789";
            txtPhone.Size = new Size(564, 35);
            txtPhone.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(80, 80, 80);
            lblEmail.Location = new Point(4, 270);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(564, 36);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email Address";
            lblEmail.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtEmail
            // 
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Segoe UI", 10.5F);
            txtEmail.Location = new Point(4, 310);
            txtEmail.Margin = new Padding(4);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "e.g. guest@email.com";
            txtEmail.Size = new Size(564, 35);
            txtEmail.TabIndex = 7;
            // 
            // cmbClassification
            // 
            cmbClassification.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClassification.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbClassification.FormattingEnabled = true;
            cmbClassification.Items.AddRange(new object[] { "Regular", "VIP", "Corporate", "WalkIn", "Returning" });
            cmbClassification.Location = new Point(4, 490);
            cmbClassification.Margin = new Padding(4);
            cmbClassification.Name = "cmbClassification";
            cmbClassification.Size = new Size(560, 39);
            cmbClassification.TabIndex = 19;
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
            tlpButtons.Location = new Point(36, 774);
            tlpButtons.Margin = new Padding(4);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.Padding = new Padding(0, 18, 0, 0);
            tlpButtons.RowCount = 1;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpButtons.Size = new Size(604, 84);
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
            btnSave.Location = new Point(0, 18);
            btnSave.Margin = new Padding(0, 0, 12, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(205, 66);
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
            btnDelete.Location = new Point(217, 18);
            btnDelete.Margin = new Padding(0, 0, 12, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(181, 66);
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
            btnClear.Location = new Point(410, 18);
            btnClear.Margin = new Padding(0);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(194, 66);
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
            pnlGridContainer.Location = new Point(706, 0);
            pnlGridContainer.Margin = new Padding(15, 0, 0, 0);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(36, 27, 36, 27);
            pnlGridContainer.Size = new Size(1022, 885);
            pnlGridContainer.TabIndex = 1;
            // 
            // dgvGuests
            // 
            dgvGuests.AllowUserToAddRows = false;
            dgvGuests.AllowUserToDeleteRows = false;
            dgvGuests.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(248, 250, 252);
            dgvGuests.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvGuests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvGuests.ScrollBars = ScrollBars.Both;
            dgvGuests.BackgroundColor = Color.White;
            dgvGuests.BorderStyle = BorderStyle.None;
            dgvGuests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvGuests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvGuests.ColumnHeadersHeight = 42;
            dgvGuests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGuests.Columns.AddRange(new DataGridViewColumn[] { colGuestId, colName, colPhone, colEmail, colIdNumber, colClassification });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle6.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvGuests.DefaultCellStyle = dataGridViewCellStyle6;
            dgvGuests.Dock = DockStyle.Fill;
            dgvGuests.EnableHeadersVisualStyles = false;
            dgvGuests.GridColor = Color.FromArgb(230, 230, 230);
            dgvGuests.Location = new Point(36, 156);
            dgvGuests.Margin = new Padding(4);
            dgvGuests.MultiSelect = false;
            dgvGuests.Name = "dgvGuests";
            dgvGuests.ReadOnly = true;
            dgvGuests.RowHeadersVisible = false;
            dgvGuests.RowHeadersWidth = 62;
            dgvGuests.RowTemplate.Height = 36;
            dgvGuests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGuests.Size = new Size(950, 702);
            dgvGuests.TabIndex = 0;
            dgvGuests.CellClick += dgvGuests_CellClick;
            // 
            // colGuestId
            // 
            colGuestId.FillWeight = 45F;
            colGuestId.HeaderText = "ID";
            colGuestId.MinimumWidth = 8;
            colGuestId.Name = "colGuestId";
            colGuestId.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 110F;
            colName.HeaderText = "Name";
            colName.MinimumWidth = 8;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.FillWeight = 90F;
            colPhone.HeaderText = "Phone";
            colPhone.MinimumWidth = 8;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.FillWeight = 120F;
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 8;
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colIdNumber
            // 
            colIdNumber.FillWeight = 85F;
            colIdNumber.HeaderText = "ID #";
            colIdNumber.MinimumWidth = 8;
            colIdNumber.Name = "colIdNumber";
            colIdNumber.ReadOnly = true;
            // 
            // colClassification
            // 
            colClassification.HeaderText = "Classification";
            colClassification.MinimumWidth = 8;
            colClassification.Name = "colClassification";
            colClassification.ReadOnly = true;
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
            txtSearch.PlaceholderText = "Search guests by name, phone, email, or ID number...";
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
            lblGridTitle.Text = "Guest Directory";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // GuestRecords
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1800, 1050);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(4);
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

        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private Label lblSearchIcon;
        private TextBox txtSearch;
        private DataGridView dgvGuests;
        private DataGridViewTextBoxColumn colGuestId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colIdNumber;
        private DataGridViewTextBoxColumn colClassification;
        private Panel pnlFormContainer;
        private Panel pnlFormScroll;
        private TableLayoutPanel pnlFormFields;
        private Label lblClassification;
        private TextBox txtIdNumber;
        private Label lblIdNumber;
        private Label lblGuestId;
        private TextBox txtGuestId;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private ComboBox cmbClassification;
        private TableLayoutPanel tlpButtons;
        private Button btnSave;
        private Button btnDelete;
        private Button btnClear;
        private Label lblFormTitle;
    }
}
