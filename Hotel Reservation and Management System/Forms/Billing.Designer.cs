namespace Hotel_Reservation_and_Management_System
{
    partial class Billing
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
            lblInvoiceNo = new Label();
            txtInvoiceNo = new TextBox();
            lblReservationId = new Label();
            txtReservationId = new TextBox();
            lblGuestName = new Label();
            txtGuestName = new TextBox();
            lblRoomCharges = new Label();
            txtRoomCharges = new TextBox();
            lblServiceCharges = new Label();
            txtServiceCharges = new TextBox();
            lblDiscount = new Label();
            txtDiscount = new TextBox();
            lblTax = new Label();
            txtTax = new TextBox();
            lblTotalAmount = new Label();
            txtTotalAmount = new TextBox();
            lblPaymentMethod = new Label();
            cmbPaymentMethod = new ComboBox();
            lblPaymentStatus = new Label();
            cmbPaymentStatus = new ComboBox();
            tlpButtons = new TableLayoutPanel();
            btnPay = new Button();
            btnPrint = new Button();
            btnClear = new Button();
            lblFormTitle = new Label();
            pnlGridContainer = new Panel();
            dgvInvoices = new DataGridView();
            colInvoiceNo = new DataGridViewTextBoxColumn();
            colResId = new DataGridViewTextBoxColumn();
            colGuestName = new DataGridViewTextBoxColumn();
            colRoomNumber = new DataGridViewTextBoxColumn();
            colRoomCharges = new DataGridViewTextBoxColumn();
            colExtras = new DataGridViewTextBoxColumn();
            colDiscount = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colMethod = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlSearchBar = new Panel();
            txtSearch = new TextBox();
            pnlFilterSpacer = new Panel();
            cmbFilterStatus = new ComboBox();
            lblSearchIcon = new Label();
            lblGridTitle = new Label();
            lblPaymentAmount = new Label();
            txtPaymentAmount = new TextBox();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlFormContainer.SuspendLayout();
            pnlFormScroll.SuspendLayout();
            pnlFormFields.SuspendLayout();
            tlpButtons.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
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
            pnlHeader.Size = new Size(913, 70);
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
            lblTitle.Size = new Size(215, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Billing & Invoices";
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
            btnBack.Location = new Point(784, 15);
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
            pnlBody.Size = new Size(913, 429);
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
            tlpMain.Size = new Size(865, 389);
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
            pnlFormContainer.Size = new Size(336, 389);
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
            pnlFormScroll.Size = new Size(288, 255);
            pnlFormScroll.TabIndex = 0;
            // 
            // pnlFormFields
            // 
            pnlFormFields.AutoSize = true;
            pnlFormFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFormFields.ColumnCount = 1;
            pnlFormFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlFormFields.Controls.Add(lblInvoiceNo, 0, 0);
            pnlFormFields.Controls.Add(txtInvoiceNo, 0, 1);
            pnlFormFields.Controls.Add(lblReservationId, 0, 2);
            pnlFormFields.Controls.Add(txtReservationId, 0, 3);
            pnlFormFields.Controls.Add(lblGuestName, 0, 4);
            pnlFormFields.Controls.Add(txtGuestName, 0, 5);
            pnlFormFields.Controls.Add(lblRoomCharges, 0, 6);
            pnlFormFields.Controls.Add(txtRoomCharges, 0, 7);
            pnlFormFields.Controls.Add(lblServiceCharges, 0, 8);
            pnlFormFields.Controls.Add(txtServiceCharges, 0, 9);
            pnlFormFields.Controls.Add(lblDiscount, 0, 10);
            pnlFormFields.Controls.Add(txtDiscount, 0, 11);
            pnlFormFields.Controls.Add(lblTax, 0, 12);
            pnlFormFields.Controls.Add(txtTax, 0, 13);
            pnlFormFields.Controls.Add(lblTotalAmount, 0, 14);
            pnlFormFields.Controls.Add(txtTotalAmount, 0, 15);
            pnlFormFields.Controls.Add(lblPaymentMethod, 0, 16);
            pnlFormFields.Controls.Add(cmbPaymentMethod, 0, 17);
            pnlFormFields.Controls.Add(lblPaymentStatus, 0, 18);
            pnlFormFields.Controls.Add(cmbPaymentStatus, 0, 19);
            pnlFormFields.Controls.Add(txtPaymentAmount, 0, 21);
            pnlFormFields.Controls.Add(lblPaymentAmount, 0, 20);
            pnlFormFields.Dock = DockStyle.Top;
            pnlFormFields.Location = new Point(0, 4);
            pnlFormFields.Name = "pnlFormFields";
            pnlFormFields.RowCount = 22;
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
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            pnlFormFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            pnlFormFields.Size = new Size(267, 640);
            pnlFormFields.TabIndex = 0;
            // 
            // lblInvoiceNo
            // 
            lblInvoiceNo.Dock = DockStyle.Fill;
            lblInvoiceNo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblInvoiceNo.ForeColor = Color.FromArgb(80, 80, 80);
            lblInvoiceNo.Location = new Point(3, 0);
            lblInvoiceNo.Name = "lblInvoiceNo";
            lblInvoiceNo.Size = new Size(261, 24);
            lblInvoiceNo.TabIndex = 0;
            lblInvoiceNo.Text = "Invoice #";
            lblInvoiceNo.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtInvoiceNo
            // 
            txtInvoiceNo.BackColor = Color.FromArgb(245, 245, 245);
            txtInvoiceNo.Dock = DockStyle.Fill;
            txtInvoiceNo.Font = new Font("Segoe UI", 10.5F);
            txtInvoiceNo.Location = new Point(3, 27);
            txtInvoiceNo.Name = "txtInvoiceNo";
            txtInvoiceNo.PlaceholderText = "Auto-generated";
            txtInvoiceNo.ReadOnly = true;
            txtInvoiceNo.Size = new Size(261, 26);
            txtInvoiceNo.TabIndex = 1;
            // 
            // lblReservationId
            // 
            lblReservationId.Dock = DockStyle.Fill;
            lblReservationId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblReservationId.ForeColor = Color.FromArgb(80, 80, 80);
            lblReservationId.Location = new Point(3, 60);
            lblReservationId.Name = "lblReservationId";
            lblReservationId.Size = new Size(261, 24);
            lblReservationId.TabIndex = 2;
            lblReservationId.Text = "Reservation #";
            lblReservationId.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtReservationId
            // 
            txtReservationId.BackColor = Color.FromArgb(245, 245, 245);
            txtReservationId.Dock = DockStyle.Fill;
            txtReservationId.Font = new Font("Segoe UI", 10.5F);
            txtReservationId.Location = new Point(3, 87);
            txtReservationId.Name = "txtReservationId";
            txtReservationId.ReadOnly = true;
            txtReservationId.Size = new Size(261, 26);
            txtReservationId.TabIndex = 3;
            // 
            // lblGuestName
            // 
            lblGuestName.Dock = DockStyle.Fill;
            lblGuestName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGuestName.ForeColor = Color.FromArgb(80, 80, 80);
            lblGuestName.Location = new Point(3, 120);
            lblGuestName.Name = "lblGuestName";
            lblGuestName.Size = new Size(261, 24);
            lblGuestName.TabIndex = 4;
            lblGuestName.Text = "Guest Name";
            lblGuestName.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtGuestName
            // 
            txtGuestName.BackColor = Color.FromArgb(245, 245, 245);
            txtGuestName.Dock = DockStyle.Fill;
            txtGuestName.Font = new Font("Segoe UI", 10.5F);
            txtGuestName.Location = new Point(3, 147);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.ReadOnly = true;
            txtGuestName.Size = new Size(261, 26);
            txtGuestName.TabIndex = 5;
            // 
            // lblRoomCharges
            // 
            lblRoomCharges.Dock = DockStyle.Fill;
            lblRoomCharges.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoomCharges.ForeColor = Color.FromArgb(80, 80, 80);
            lblRoomCharges.Location = new Point(3, 180);
            lblRoomCharges.Name = "lblRoomCharges";
            lblRoomCharges.Size = new Size(261, 24);
            lblRoomCharges.TabIndex = 6;
            lblRoomCharges.Text = "Room Charges (₱)";
            lblRoomCharges.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtRoomCharges
            // 
            txtRoomCharges.BackColor = Color.FromArgb(245, 245, 245);
            txtRoomCharges.Dock = DockStyle.Fill;
            txtRoomCharges.Font = new Font("Segoe UI", 10.5F);
            txtRoomCharges.Location = new Point(3, 207);
            txtRoomCharges.Name = "txtRoomCharges";
            txtRoomCharges.ReadOnly = true;
            txtRoomCharges.Size = new Size(261, 26);
            txtRoomCharges.TabIndex = 7;
            // 
            // lblServiceCharges
            // 
            lblServiceCharges.Dock = DockStyle.Fill;
            lblServiceCharges.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblServiceCharges.ForeColor = Color.FromArgb(80, 80, 80);
            lblServiceCharges.Location = new Point(3, 240);
            lblServiceCharges.Name = "lblServiceCharges";
            lblServiceCharges.Size = new Size(261, 24);
            lblServiceCharges.TabIndex = 8;
            lblServiceCharges.Text = "Additional Services / Extras (₱)";
            lblServiceCharges.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtServiceCharges
            // 
            txtServiceCharges.Dock = DockStyle.Fill;
            txtServiceCharges.Font = new Font("Segoe UI", 10.5F);
            txtServiceCharges.Location = new Point(3, 267);
            txtServiceCharges.Name = "txtServiceCharges";
            txtServiceCharges.PlaceholderText = "e.g. 0.00";
            txtServiceCharges.Size = new Size(261, 26);
            txtServiceCharges.TabIndex = 9;
            // 
            // lblDiscount
            // 
            lblDiscount.Dock = DockStyle.Fill;
            lblDiscount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDiscount.ForeColor = Color.FromArgb(80, 80, 80);
            lblDiscount.Location = new Point(3, 300);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(261, 24);
            lblDiscount.TabIndex = 10;
            lblDiscount.Text = "Discount (₱)";
            lblDiscount.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtDiscount
            // 
            txtDiscount.Dock = DockStyle.Fill;
            txtDiscount.Font = new Font("Segoe UI", 10.5F);
            txtDiscount.Location = new Point(3, 327);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.PlaceholderText = "e.g. 0.00";
            txtDiscount.Size = new Size(261, 26);
            txtDiscount.TabIndex = 11;
            // 
            // lblTax
            // 
            lblTax.Dock = DockStyle.Fill;
            lblTax.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTax.ForeColor = Color.FromArgb(80, 80, 80);
            lblTax.Location = new Point(3, 360);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(261, 24);
            lblTax.TabIndex = 12;
            lblTax.Text = "Tax / VAT (₱)";
            lblTax.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtTax
            // 
            txtTax.BackColor = Color.FromArgb(245, 245, 245);
            txtTax.Dock = DockStyle.Fill;
            txtTax.Font = new Font("Segoe UI", 10.5F);
            txtTax.Location = new Point(3, 387);
            txtTax.Name = "txtTax";
            txtTax.ReadOnly = true;
            txtTax.Size = new Size(261, 26);
            txtTax.TabIndex = 13;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.Dock = DockStyle.Fill;
            lblTotalAmount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(31, 58, 95);
            lblTotalAmount.Location = new Point(3, 420);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(261, 24);
            lblTotalAmount.TabIndex = 14;
            lblTotalAmount.Text = "Grand Total (₱)";
            lblTotalAmount.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.BackColor = Color.FromArgb(238, 245, 244);
            txtTotalAmount.Dock = DockStyle.Fill;
            txtTotalAmount.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            txtTotalAmount.ForeColor = Color.FromArgb(31, 58, 95);
            txtTotalAmount.Location = new Point(3, 447);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.ReadOnly = true;
            txtTotalAmount.Size = new Size(261, 26);
            txtTotalAmount.TabIndex = 15;
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.Dock = DockStyle.Fill;
            lblPaymentMethod.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaymentMethod.ForeColor = Color.FromArgb(80, 80, 80);
            lblPaymentMethod.Location = new Point(3, 480);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(261, 24);
            lblPaymentMethod.TabIndex = 16;
            lblPaymentMethod.Text = "Payment Method";
            lblPaymentMethod.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.Dock = DockStyle.Fill;
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new Font("Segoe UI", 10.5F);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "Credit Card", "Debit Card", "Bank Transfer", "E-Wallet" });
            cmbPaymentMethod.Location = new Point(3, 507);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(261, 27);
            cmbPaymentMethod.TabIndex = 17;
            // 
            // lblPaymentStatus
            // 
            lblPaymentStatus.Dock = DockStyle.Fill;
            lblPaymentStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaymentStatus.ForeColor = Color.FromArgb(80, 80, 80);
            lblPaymentStatus.Location = new Point(3, 540);
            lblPaymentStatus.Name = "lblPaymentStatus";
            lblPaymentStatus.Size = new Size(261, 18);
            lblPaymentStatus.TabIndex = 18;
            lblPaymentStatus.Text = "Payment Status";
            lblPaymentStatus.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbPaymentStatus
            // 
            cmbPaymentStatus.Dock = DockStyle.Fill;
            cmbPaymentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentStatus.Font = new Font("Segoe UI", 10.5F);
            cmbPaymentStatus.FormattingEnabled = true;
            cmbPaymentStatus.Items.AddRange(new object[] { "Unpaid", "Partial", "Paid", "Refunded" });
            cmbPaymentStatus.Location = new Point(3, 561);
            cmbPaymentStatus.Name = "cmbPaymentStatus";
            cmbPaymentStatus.Size = new Size(261, 27);
            cmbPaymentStatus.TabIndex = 19;
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 3;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpButtons.Controls.Add(btnPay, 0, 0);
            tlpButtons.Controls.Add(btnPrint, 1, 0);
            tlpButtons.Controls.Add(btnClear, 2, 0);
            tlpButtons.Dock = DockStyle.Bottom;
            tlpButtons.Location = new Point(24, 315);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.Padding = new Padding(0, 12, 0, 0);
            tlpButtons.RowCount = 1;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpButtons.Size = new Size(288, 56);
            tlpButtons.TabIndex = 1;
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.FromArgb(42, 157, 143);
            btnPay.Cursor = Cursors.Hand;
            btnPay.Dock = DockStyle.Fill;
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(0, 12);
            btnPay.Margin = new Padding(0, 0, 8, 0);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(95, 44);
            btnPay.TabIndex = 0;
            btnPay.Text = "💳  Process Payment";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(31, 58, 95);
            btnPrint.Cursor = Cursors.Hand;
            btnPrint.Dock = DockStyle.Fill;
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(103, 12);
            btnPrint.Margin = new Padding(0, 0, 8, 0);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(89, 44);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "🖨  Print Receipt";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(31, 58, 95);
            btnClear.Location = new Point(200, 12);
            btnClear.Margin = new Padding(0);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(88, 44);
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
            lblFormTitle.Size = new Size(288, 42);
            lblFormTitle.TabIndex = 2;
            lblFormTitle.Text = "Invoice & Payment Details";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblFormTitle.UseMnemonic = false;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvInvoices);
            pnlGridContainer.Controls.Add(pnlSearchBar);
            pnlGridContainer.Controls.Add(lblGridTitle);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(356, 0);
            pnlGridContainer.Margin = new Padding(10, 0, 0, 0);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(24, 18, 24, 18);
            pnlGridContainer.Size = new Size(509, 389);
            pnlGridContainer.TabIndex = 1;
            // 
            // dgvInvoices
            // 
            dgvInvoices.AllowUserToAddRows = false;
            dgvInvoices.AllowUserToDeleteRows = false;
            dgvInvoices.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvInvoices.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvInvoices.ScrollBars = ScrollBars.Both;
            dgvInvoices.BackgroundColor = Color.White;
            dgvInvoices.BorderStyle = BorderStyle.None;
            dgvInvoices.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvInvoices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvInvoices.ColumnHeadersHeight = 42;
            dgvInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvInvoices.Columns.AddRange(new DataGridViewColumn[] { colInvoiceNo, colResId, colGuestName, colRoomNumber, colRoomCharges, colExtras, colDiscount, colTotal, colMethod, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 230, 226);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvInvoices.DefaultCellStyle = dataGridViewCellStyle3;
            dgvInvoices.Dock = DockStyle.Fill;
            dgvInvoices.EnableHeadersVisualStyles = false;
            dgvInvoices.GridColor = Color.FromArgb(230, 230, 230);
            dgvInvoices.Location = new Point(24, 104);
            dgvInvoices.MultiSelect = false;
            dgvInvoices.Name = "dgvInvoices";
            dgvInvoices.ReadOnly = true;
            dgvInvoices.RowHeadersVisible = false;
            dgvInvoices.RowHeadersWidth = 62;
            dgvInvoices.RowTemplate.Height = 36;
            dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.Size = new Size(461, 267);
            dgvInvoices.TabIndex = 0;
            dgvInvoices.CellClick += dgvInvoices_CellClick;
            // 
            // colInvoiceNo
            // 
            colInvoiceNo.FillWeight = 70F;
            colInvoiceNo.HeaderText = "Invoice #";
            colInvoiceNo.MinimumWidth = 8;
            colInvoiceNo.Name = "colInvoiceNo";
            colInvoiceNo.ReadOnly = true;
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
            // colRoomCharges
            // 
            colRoomCharges.FillWeight = 70F;
            colRoomCharges.HeaderText = "Room";
            colRoomCharges.MinimumWidth = 8;
            colRoomCharges.Name = "colRoomCharges";
            colRoomCharges.ReadOnly = true;
            // 
            // colExtras
            // 
            colExtras.FillWeight = 65F;
            colExtras.HeaderText = "Extras";
            colExtras.MinimumWidth = 8;
            colExtras.Name = "colExtras";
            colExtras.ReadOnly = true;
            // 
            // colDiscount
            // 
            colDiscount.HeaderText = "Discount";
            colDiscount.Name = "colDiscount";
            colDiscount.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.FillWeight = 75F;
            colTotal.HeaderText = "Total";
            colTotal.MinimumWidth = 8;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colMethod
            // 
            colMethod.FillWeight = 80F;
            colMethod.HeaderText = "Amount Paid";
            colMethod.MinimumWidth = 8;
            colMethod.Name = "colMethod";
            colMethod.ReadOnly = true;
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
            pnlSearchBar.Controls.Add(pnlFilterSpacer);
            pnlSearchBar.Controls.Add(cmbFilterStatus);
            pnlSearchBar.Controls.Add(lblSearchIcon);
            pnlSearchBar.Dock = DockStyle.Top;
            pnlSearchBar.Location = new Point(24, 60);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Padding = new Padding(0, 4, 0, 10);
            pnlSearchBar.Size = new Size(461, 44);
            pnlSearchBar.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.Location = new Point(32, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search invoices by invoice #, reservation #, or guest...";
            txtSearch.Size = new Size(274, 26);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // pnlFilterSpacer
            // 
            pnlFilterSpacer.Dock = DockStyle.Right;
            pnlFilterSpacer.Location = new Point(306, 4);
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
            cmbFilterStatus.Items.AddRange(new object[] { "All Statuses", "Unpaid", "Partial", "Paid", "Refunded" });
            cmbFilterStatus.Location = new Point(316, 4);
            cmbFilterStatus.Name = "cmbFilterStatus";
            cmbFilterStatus.Size = new Size(145, 25);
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
            lblGridTitle.Size = new Size(461, 42);
            lblGridTitle.TabIndex = 2;
            lblGridTitle.Text = "Invoices & Payment History";
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.UseMnemonic = false;
            // 
            // lblPaymentAmount
            // 
            lblPaymentAmount.AutoSize = true;
            lblPaymentAmount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentAmount.ForeColor = Color.FromArgb(80, 80, 80);
            lblPaymentAmount.Location = new Point(3, 590);
            lblPaymentAmount.Name = "lblPaymentAmount";
            lblPaymentAmount.Size = new Size(116, 17);
            lblPaymentAmount.TabIndex = 20;
            lblPaymentAmount.Text = "Payment Amount";
            // 
            // txtPaymentAmount
            // 
            txtPaymentAmount.Location = new Point(3, 612);
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new Size(261, 23);
            txtPaymentAmount.TabIndex = 21;
            // 
            // Billing
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(913, 499);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "Billing";
            Text = "Billing & Invoices — StaySync";
            Load += Billing_Load;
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
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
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
        private Label lblInvoiceNo;
        private TextBox txtInvoiceNo;
        private Label lblReservationId;
        private TextBox txtReservationId;
        private Label lblGuestName;
        private TextBox txtGuestName;
        private Label lblRoomCharges;
        private TextBox txtRoomCharges;
        private Label lblServiceCharges;
        private TextBox txtServiceCharges;
        private Label lblDiscount;
        private TextBox txtDiscount;
        private Label lblTax;
        private TextBox txtTax;
        private Label lblTotalAmount;
        private TextBox txtTotalAmount;
        private Label lblPaymentMethod;
        private ComboBox cmbPaymentMethod;
        private Label lblPaymentStatus;
        private ComboBox cmbPaymentStatus;
        private TableLayoutPanel tlpButtons;
        private Button btnPay;
        private Button btnPrint;
        private Button btnClear;

        private Panel pnlGridContainer;
        private Label lblGridTitle;
        private Panel pnlSearchBar;
        private Label lblSearchIcon;
        private TextBox txtSearch;
        private Panel pnlFilterSpacer;
        private ComboBox cmbFilterStatus;
        private DataGridView dgvInvoices;
        private DataGridViewTextBoxColumn colInvoiceNo;
        private DataGridViewTextBoxColumn colResId;
        private DataGridViewTextBoxColumn colGuestName;
        private DataGridViewTextBoxColumn colRoomNumber;
        private DataGridViewTextBoxColumn colRoomCharges;
        private DataGridViewTextBoxColumn colExtras;
        private DataGridViewTextBoxColumn colDiscount;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colMethod;
        private DataGridViewTextBoxColumn colStatus;
        private Label lblPaymentAmount;
        private TextBox txtPaymentAmount;
    }
}
