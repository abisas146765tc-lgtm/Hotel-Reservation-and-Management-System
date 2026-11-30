namespace Hotel_Reservation_and_Management_System
{
    partial class RoomManagement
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
            splitContainer = new SplitContainer();
            pnlFormContainer = new Panel();
            pnlFormFields = new TableLayoutPanel();
            lblRoomNumber = new Label();
            txtRoomNumber = new TextBox();
            lblRoomType = new Label();
            cmbRoomType = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblCapacity = new Label();
            nudCapacity = new NumericUpDown();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            pnlButtons = new FlowLayoutPanel();
            btnSave = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblFormTitle = new Label();
            pnlGridContainer = new Panel();
            dgvRooms = new DataGridView();
            colRoomNumber = new DataGridViewTextBoxColumn();
            colRoomType = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colCapacity = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            pnlSearchBar = new Panel();
            txtSearch = new TextBox();
            lblSearchIcon = new Label();
            lblGridTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            pnlFormContainer.SuspendLayout();
            pnlFormFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).BeginInit();
            pnlButtons.SuspendLayout();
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
            pnlHeader.Padding = new Padding(30, 0, 30, 0);
            pnlHeader.Size = new Size(1650, 105);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 0);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(15, 24, 0, 0);
            lblTitle.Size = new Size(368, 72);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Room Management";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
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
            btnBack.Location = new Point(1470, 0);
            btnBack.Margin = new Padding(4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 105);
            btnBack.TabIndex = 1;
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(240, 243, 247);
            pnlBody.Controls.Add(splitContainer);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 105);
            pnlBody.Margin = new Padding(4);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(30);
            pnlBody.Size = new Size(1650, 945);
            pnlBody.TabIndex = 0;
            // 
            // splitContainer
            // 
            splitContainer.BackColor = Color.FromArgb(240, 243, 247);
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(30, 30);
            splitContainer.Margin = new Padding(4);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(pnlFormContainer);
            splitContainer.Panel1MinSize = 320;
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(pnlGridContainer);
            splitContainer.Panel2MinSize = 400;
            splitContainer.Size = new Size(1590, 885);
            splitContainer.SplitterDistance = 983;
            splitContainer.SplitterWidth = 6;
            splitContainer.TabIndex = 0;
            // 
            // pnlFormContainer
            // 
            pnlFormContainer.BackColor = Color.White;
            pnlFormContainer.Controls.Add(pnlFormFields);
            pnlFormContainer.Controls.Add(lblFormTitle);
            pnlFormContainer.Dock = DockStyle.Fill;
            pnlFormContainer.Location = new Point(0, 0);
            pnlFormContainer.Margin = new Padding(4);
            pnlFormContainer.Name = "pnlFormContainer";
            pnlFormContainer.Padding = new Padding(36, 24, 36, 24);
            pnlFormContainer.Size = new Size(983, 885);
            pnlFormContainer.TabIndex = 0;
            // 
            // pnlFormFields
            // 
            pnlFormFields.ColumnCount = 1;
            pnlFormFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlFormFields.Controls.Add(lblRoomNumber, 0, 0);
            pnlFormFields.Controls.Add(txtRoomNumber, 0, 1);
            pnlFormFields.Controls.Add(lblRoomType, 0, 2);
            pnlFormFields.Controls.Add(cmbRoomType, 0, 3);
            pnlFormFields.Controls.Add(lblStatus, 0, 4);
            pnlFormFields.Controls.Add(cmbStatus, 0, 5);
            pnlFormFields.Controls.Add(lblCapacity, 0, 6);
            pnlFormFields.Controls.Add(nudCapacity, 0, 7);
            pnlFormFields.Controls.Add(lblPrice, 0, 8);
            pnlFormFields.Controls.Add(txtPrice, 0, 9);
            pnlFormFields.Controls.Add(lblDescription, 0, 10);
            pnlFormFields.Controls.Add(txtDescription, 0, 11);
            pnlFormFields.Controls.Add(pnlButtons, 0, 12);
            pnlFormFields.Dock = DockStyle.Fill;
            pnlFormFields.Location = new Point(36, 90);
            pnlFormFields.Margin = new Padding(4);
            pnlFormFields.Name = "pnlFormFields";
            pnlFormFields.RowCount = 13;
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            pnlFormFields.Size = new Size(911, 771);
            pnlFormFields.TabIndex = 0;
            // 
            // lblRoomNumber
            // 
            lblRoomNumber.Dock = DockStyle.Fill;
            lblRoomNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomNumber.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomNumber.Location = new Point(4, 0);
            lblRoomNumber.Margin = new Padding(4, 0, 4, 0);
            lblRoomNumber.Name = "lblRoomNumber";
            lblRoomNumber.Size = new Size(903, 36);
            lblRoomNumber.TabIndex = 0;
            lblRoomNumber.Text = "Room Number";
            lblRoomNumber.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtRoomNumber
            // 
            txtRoomNumber.Dock = DockStyle.Fill;
            txtRoomNumber.Font = new Font("Segoe UI", 10.5F);
            txtRoomNumber.Location = new Point(4, 40);
            txtRoomNumber.Margin = new Padding(4);
            txtRoomNumber.Name = "txtRoomNumber";
            txtRoomNumber.PlaceholderText = "e.g. 101";
            txtRoomNumber.Size = new Size(903, 35);
            txtRoomNumber.TabIndex = 1;
            // 
            // lblRoomType
            // 
            lblRoomType.Dock = DockStyle.Fill;
            lblRoomType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomType.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomType.Location = new Point(4, 96);
            lblRoomType.Margin = new Padding(4, 0, 4, 0);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(903, 36);
            lblRoomType.TabIndex = 2;
            lblRoomType.Text = "Room Type";
            lblRoomType.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbRoomType
            // 
            cmbRoomType.Dock = DockStyle.Fill;
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.Font = new Font("Segoe UI", 10.5F);
            cmbRoomType.Items.AddRange(new object[] { "Single", "Double", "Suite", "Deluxe", "Family", "Penthouse" });
            cmbRoomType.Location = new Point(4, 136);
            cmbRoomType.Margin = new Padding(4);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(903, 38);
            cmbRoomType.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(80, 80, 80);
            lblStatus.Location = new Point(4, 192);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(903, 36);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbStatus
            // 
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10.5F);
            cmbStatus.Items.AddRange(new object[] { "Available", "Occupied", "Maintenance", "Reserved" });
            cmbStatus.Location = new Point(4, 232);
            cmbStatus.Margin = new Padding(4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(903, 38);
            cmbStatus.TabIndex = 5;
            // 
            // lblCapacity
            // 
            lblCapacity.Dock = DockStyle.Fill;
            lblCapacity.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCapacity.ForeColor = Color.FromArgb(80, 80, 80);
            lblCapacity.Location = new Point(4, 288);
            lblCapacity.Margin = new Padding(4, 0, 4, 0);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(903, 36);
            lblCapacity.TabIndex = 6;
            lblCapacity.Text = "Capacity (Guests)";
            lblCapacity.TextAlign = ContentAlignment.BottomLeft;
            // 
            // nudCapacity
            // 
            nudCapacity.Dock = DockStyle.Fill;
            nudCapacity.Font = new Font("Segoe UI", 10.5F);
            nudCapacity.Location = new Point(4, 328);
            nudCapacity.Margin = new Padding(4);
            nudCapacity.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCapacity.Name = "nudCapacity";
            nudCapacity.Size = new Size(903, 35);
            nudCapacity.TabIndex = 7;
            nudCapacity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPrice
            // 
            lblPrice.Dock = DockStyle.Fill;
            lblPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(80, 80, 80);
            lblPrice.Location = new Point(4, 384);
            lblPrice.Margin = new Padding(4, 0, 4, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(903, 36);
            lblPrice.TabIndex = 8;
            lblPrice.Text = "Price Per Night ($)";
            lblPrice.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtPrice
            // 
            txtPrice.Dock = DockStyle.Fill;
            txtPrice.Font = new Font("Segoe UI", 10.5F);
            txtPrice.Location = new Point(4, 424);
            txtPrice.Margin = new Padding(4);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "e.g. 120.00";
            txtPrice.Size = new Size(903, 35);
            txtPrice.TabIndex = 9;
            // 
            // lblDescription
            // 
            lblDescription.Dock = DockStyle.Fill;
            lblDescription.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(80, 80, 80);
            lblDescription.Location = new Point(4, 480);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(903, 36);
            lblDescription.TabIndex = 10;
            lblDescription.Text = "Description / Notes";
            lblDescription.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtDescription
            // 
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Font = new Font("Segoe UI", 10.5F);
            txtDescription.Location = new Point(4, 520);
            txtDescription.Margin = new Padding(4);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Floor, view, amenities...";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(903, 157);
            txtDescription.TabIndex = 11;
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnClear);
            pnlButtons.Dock = DockStyle.Fill;
            pnlButtons.Location = new Point(4, 685);
            pnlButtons.Margin = new Padding(4);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Padding = new Padding(0, 12, 0, 0);
            pnlButtons.Size = new Size(903, 82);
            pnlButtons.TabIndex = 12;
            pnlButtons.WrapContents = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(42, 157, 143);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(4, 16);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(210, 63);
            btnSave.TabIndex = 0;
            btnSave.Text = "➕  Add Room";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(200, 60, 60);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Enabled = false;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(222, 16);
            btnDelete.Margin = new Padding(4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(165, 63);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "🗑  Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(31, 58, 95);
            btnClear.Location = new Point(395, 16);
            btnClear.Margin = new Padding(4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 63);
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
            lblFormTitle.Location = new Point(36, 24);
            lblFormTitle.Margin = new Padding(4, 0, 4, 0);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(911, 66);
            lblFormTitle.TabIndex = 1;
            lblFormTitle.Text = "Room Details";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvRooms);
            pnlGridContainer.Controls.Add(pnlSearchBar);
            pnlGridContainer.Controls.Add(lblGridTitle);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(0, 0);
            pnlGridContainer.Margin = new Padding(4);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(36, 24, 36, 24);
            pnlGridContainer.Size = new Size(601, 885);
            pnlGridContainer.TabIndex = 0;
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
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRooms.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRooms.ColumnHeadersHeight = 42;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRooms.Columns.AddRange(new DataGridViewColumn[] { colRoomNumber, colRoomType, colStatus, colCapacity, colPrice, colDescription });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(42, 157, 143, 60);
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
            dgvRooms.Size = new Size(529, 705);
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
            colRoomType.FillWeight = 80F;
            colRoomType.HeaderText = "Type";
            colRoomType.MinimumWidth = 8;
            colRoomType.Name = "colRoomType";
            colRoomType.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 90F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colCapacity
            // 
            colCapacity.FillWeight = 65F;
            colCapacity.HeaderText = "Capacity";
            colCapacity.MinimumWidth = 8;
            colCapacity.Name = "colCapacity";
            colCapacity.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.FillWeight = 85F;
            colPrice.HeaderText = "Price/Night";
            colPrice.MinimumWidth = 8;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colDescription
            // 
            colDescription.FillWeight = 150F;
            colDescription.HeaderText = "Description";
            colDescription.MinimumWidth = 8;
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Controls.Add(lblSearchIcon);
            pnlSearchBar.Dock = DockStyle.Top;
            pnlSearchBar.Location = new Point(36, 90);
            pnlSearchBar.Margin = new Padding(4);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Padding = new Padding(0, 6, 0, 12);
            pnlSearchBar.Size = new Size(529, 66);
            pnlSearchBar.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(48, 6);
            txtSearch.Margin = new Padding(4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search rooms...";
            txtSearch.Size = new Size(481, 35);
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
            lblSearchIcon.Size = new Size(48, 48);
            lblSearchIcon.TabIndex = 1;
            lblSearchIcon.Text = "🔍";
            lblSearchIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGridTitle
            // 
            lblGridTitle.Dock = DockStyle.Top;
            lblGridTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGridTitle.ForeColor = Color.FromArgb(31, 58, 95);
            lblGridTitle.Location = new Point(36, 24);
            lblGridTitle.Margin = new Padding(4, 0, 4, 0);
            lblGridTitle.Name = "lblGridTitle";
            lblGridTitle.Size = new Size(529, 66);
            lblGridTitle.TabIndex = 2;
            lblGridTitle.Text = "Room Inventory";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // RoomManagement
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1650, 1050);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(4);
            Name = "RoomManagement";
            Text = "Room Management — StaySync";
            Load += RoomManagement_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            pnlFormContainer.ResumeLayout(false);
            pnlFormFields.ResumeLayout(false);
            pnlFormFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).EndInit();
            pnlButtons.ResumeLayout(false);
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
        private SplitContainer splitContainer;

        // Left — Form
        private Panel pnlFormContainer;
        private Label lblFormTitle;
        private TableLayoutPanel pnlFormFields;
        private Label lblRoomNumber;
        private TextBox txtRoomNumber;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblCapacity;
        private NumericUpDown nudCapacity;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblDescription;
        private TextBox txtDescription;
        private FlowLayoutPanel pnlButtons;
        private Button btnSave;
        private Button btnDelete;
        private Button btnClear;

        // Right — Grid
        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private TextBox txtSearch;
        private Label lblSearchIcon;
        private DataGridView dgvRooms;
        private DataGridViewTextBoxColumn colRoomNumber;
        private DataGridViewTextBoxColumn colRoomType;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colCapacity;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colDescription;
    }
}
