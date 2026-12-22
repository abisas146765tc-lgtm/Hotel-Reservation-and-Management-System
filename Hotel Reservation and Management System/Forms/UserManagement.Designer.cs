namespace Hotel_Reservation_and_Management_System
{
    partial class UserManagement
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
            lblUserId = new Label();
            txtUserId = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            lblUserStatus = new Label();
            cmbUserStatus = new ComboBox();
            pnlPasswordFields = new Panel();
            tblPasswordFields = new TableLayoutPanel();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            tlpButtons = new TableLayoutPanel();
            btnSave = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblFormTitle = new Label();
            pnlGridContainer = new Panel();
            dgvUsers = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colUsername = new DataGridViewTextBoxColumn();
            colFullName = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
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
            pnlPasswordFields.SuspendLayout();
            tblPasswordFields.SuspendLayout();
            tlpButtons.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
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
            lblTitle.Text = "User Management";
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
            pnlFormFields.Controls.Add(lblUserId, 0, 0);
            pnlFormFields.Controls.Add(txtUserId, 0, 1);
            pnlFormFields.Controls.Add(lblUsername, 0, 2);
            pnlFormFields.Controls.Add(txtUsername, 0, 3);
            pnlFormFields.Controls.Add(lblFullName, 0, 4);
            pnlFormFields.Controls.Add(txtFullName, 0, 5);
            pnlFormFields.Controls.Add(lblEmail, 0, 6);
            pnlFormFields.Controls.Add(txtEmail, 0, 7);
            pnlFormFields.Controls.Add(lblRole, 0, 8);
            pnlFormFields.Controls.Add(cmbRole, 0, 9);
            pnlFormFields.Controls.Add(lblUserStatus, 0, 10);
            pnlFormFields.Controls.Add(cmbUserStatus, 0, 11);
            pnlFormFields.Controls.Add(pnlPasswordFields, 0, 12);
            pnlFormFields.Dock = DockStyle.Top;
            pnlFormFields.Location = new Point(0, 4);
            pnlFormFields.Name = "pnlFormFields";
            pnlFormFields.RowCount = 13;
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
            pnlFormFields.RowStyles.Add(new RowStyle());
            pnlFormFields.Size = new Size(381, 486);
            pnlFormFields.TabIndex = 0;
            // 
            // lblUserId
            // 
            lblUserId.Dock = DockStyle.Fill;
            lblUserId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserId.ForeColor = Color.FromArgb(80, 80, 80);
            lblUserId.Location = new Point(3, 0);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(375, 24);
            lblUserId.TabIndex = 0;
            lblUserId.Text = "User ID";
            lblUserId.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtUserId
            // 
            txtUserId.BackColor = Color.FromArgb(245, 245, 245);
            txtUserId.Dock = DockStyle.Fill;
            txtUserId.Font = new Font("Segoe UI", 10.5F);
            txtUserId.Location = new Point(3, 27);
            txtUserId.Name = "txtUserId";
            txtUserId.PlaceholderText = "Auto-generated";
            txtUserId.ReadOnly = true;
            txtUserId.Size = new Size(375, 26);
            txtUserId.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.Dock = DockStyle.Fill;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(80, 80, 80);
            lblUsername.Location = new Point(3, 60);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(375, 24);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            lblUsername.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtUsername
            // 
            txtUsername.Dock = DockStyle.Fill;
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Location = new Point(3, 87);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "e.g. jdoe";
            txtUsername.Size = new Size(375, 26);
            txtUsername.TabIndex = 3;
            // 
            // lblFullName
            // 
            lblFullName.Dock = DockStyle.Fill;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(80, 80, 80);
            lblFullName.Location = new Point(3, 120);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(375, 24);
            lblFullName.TabIndex = 4;
            lblFullName.Text = "Full Name";
            lblFullName.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtFullName
            // 
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.Font = new Font("Segoe UI", 10.5F);
            txtFullName.Location = new Point(3, 147);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "e.g. John Doe";
            txtFullName.Size = new Size(375, 26);
            txtFullName.TabIndex = 5;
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
            txtEmail.PlaceholderText = "e.g. user@staysync.com";
            txtEmail.Size = new Size(375, 26);
            txtEmail.TabIndex = 7;
            // 
            // lblRole
            // 
            lblRole.Dock = DockStyle.Fill;
            lblRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(80, 80, 80);
            lblRole.Location = new Point(3, 240);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(375, 24);
            lblRole.TabIndex = 8;
            lblRole.Text = "Role";
            lblRole.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbRole
            // 
            cmbRole.Dock = DockStyle.Fill;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 10.5F);
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Super Admin", "Front Desk" });
            cmbRole.Location = new Point(3, 267);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(375, 27);
            cmbRole.TabIndex = 9;
            // 
            // lblUserStatus
            // 
            lblUserStatus.Dock = DockStyle.Fill;
            lblUserStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserStatus.ForeColor = Color.FromArgb(80, 80, 80);
            lblUserStatus.Location = new Point(3, 300);
            lblUserStatus.Name = "lblUserStatus";
            lblUserStatus.Size = new Size(375, 24);
            lblUserStatus.TabIndex = 10;
            lblUserStatus.Text = "Status";
            lblUserStatus.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbUserStatus
            // 
            cmbUserStatus.Dock = DockStyle.Fill;
            cmbUserStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserStatus.Font = new Font("Segoe UI", 10.5F);
            cmbUserStatus.FormattingEnabled = true;
            cmbUserStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbUserStatus.Location = new Point(3, 327);
            cmbUserStatus.Name = "cmbUserStatus";
            cmbUserStatus.Size = new Size(375, 27);
            cmbUserStatus.TabIndex = 11;
            // 
            // pnlPasswordFields
            // 
            pnlPasswordFields.AutoSize = true;
            pnlPasswordFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlPasswordFields.Controls.Add(tblPasswordFields);
            pnlPasswordFields.Dock = DockStyle.Fill;
            pnlPasswordFields.Location = new Point(3, 363);
            pnlPasswordFields.Name = "pnlPasswordFields";
            pnlPasswordFields.Size = new Size(375, 120);
            pnlPasswordFields.TabIndex = 12;
            // 
            // tblPasswordFields
            // 
            tblPasswordFields.AutoSize = true;
            tblPasswordFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblPasswordFields.ColumnCount = 1;
            tblPasswordFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPasswordFields.Controls.Add(lblPassword, 0, 0);
            tblPasswordFields.Controls.Add(txtPassword, 0, 1);
            tblPasswordFields.Controls.Add(lblConfirmPassword, 0, 2);
            tblPasswordFields.Controls.Add(txtConfirmPassword, 0, 3);
            tblPasswordFields.Dock = DockStyle.Top;
            tblPasswordFields.Location = new Point(0, 0);
            tblPasswordFields.Name = "tblPasswordFields";
            tblPasswordFields.RowCount = 4;
            tblPasswordFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tblPasswordFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblPasswordFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tblPasswordFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblPasswordFields.Size = new Size(375, 120);
            tblPasswordFields.TabIndex = 0;
            // 
            // lblPassword
            // 
            lblPassword.Dock = DockStyle.Fill;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(80, 80, 80);
            lblPassword.Location = new Point(3, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(369, 24);
            lblPassword.TabIndex = 0;
            lblPassword.Text = "Password";
            lblPassword.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtPassword
            // 
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(3, 27);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Min. 6 characters";
            txtPassword.Size = new Size(369, 26);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.Dock = DockStyle.Fill;
            lblConfirmPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblConfirmPassword.ForeColor = Color.FromArgb(80, 80, 80);
            lblConfirmPassword.Location = new Point(3, 60);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(369, 24);
            lblConfirmPassword.TabIndex = 2;
            lblConfirmPassword.Text = "Confirm Password";
            lblConfirmPassword.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Dock = DockStyle.Fill;
            txtConfirmPassword.Font = new Font("Segoe UI", 10.5F);
            txtConfirmPassword.Location = new Point(3, 87);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PlaceholderText = "Re-enter password";
            txtConfirmPassword.Size = new Size(369, 26);
            txtConfirmPassword.TabIndex = 3;
            txtConfirmPassword.UseSystemPasswordChar = true;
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
            btnSave.Text = "➕  Add User";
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
            lblFormTitle.Text = "User Details";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblFormTitle.UseMnemonic = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvUsers);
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
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(248, 250, 252);
            dgvUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvUsers.ScrollBars = ScrollBars.Both;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvUsers.ColumnHeadersHeight = 42;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colId, colUsername, colFullName, colEmail, colRole, colStatus });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle6.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvUsers.DefaultCellStyle = dataGridViewCellStyle6;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.GridColor = Color.FromArgb(230, 230, 230);
            dgvUsers.Location = new Point(24, 104);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 36;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(634, 488);
            dgvUsers.TabIndex = 0;
            dgvUsers.CellClick += dgvUsers_CellClick;
            // 
            // colId
            // 
            colId.FillWeight = 40F;
            colId.HeaderText = "ID";
            colId.MinimumWidth = 8;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colUsername
            // 
            colUsername.FillWeight = 80F;
            colUsername.HeaderText = "Username";
            colUsername.MinimumWidth = 8;
            colUsername.Name = "colUsername";
            colUsername.ReadOnly = true;
            // 
            // colFullName
            // 
            colFullName.HeaderText = "Full Name";
            colFullName.MinimumWidth = 8;
            colFullName.Name = "colFullName";
            colFullName.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.FillWeight = 130F;
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 8;
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colRole
            // 
            colRole.FillWeight = 90F;
            colRole.HeaderText = "Role";
            colRole.MinimumWidth = 8;
            colRole.Name = "colRole";
            colRole.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 70F;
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
            txtSearch.PlaceholderText = "Search users...";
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
            lblGridTitle.Text = "User Accounts";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // UserManagement
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1200, 720);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(4);
            Name = "UserManagement";
            Text = "User Management — StaySync";
            Load += UserManagement_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            pnlFormContainer.ResumeLayout(false);
            pnlFormScroll.ResumeLayout(false);
            pnlFormScroll.PerformLayout();
            pnlFormFields.ResumeLayout(false);
            pnlFormFields.PerformLayout();
            pnlPasswordFields.ResumeLayout(false);
            pnlPasswordFields.PerformLayout();
            tblPasswordFields.ResumeLayout(false);
            tblPasswordFields.PerformLayout();
            tlpButtons.ResumeLayout(false);
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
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
        private Label lblUserId;
        private TextBox txtUserId;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblRole;
        private ComboBox cmbRole;
        private Label lblUserStatus;
        private ComboBox cmbUserStatus;
        private Panel pnlPasswordFields;
        private TableLayoutPanel tblPasswordFields;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private TableLayoutPanel tlpButtons;
        private Button btnSave;
        private Button btnDelete;
        private Button btnClear;

        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private Label lblSearchIcon;
        private TextBox txtSearch;
        private DataGridView dgvUsers;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colStatus;
    }
}
