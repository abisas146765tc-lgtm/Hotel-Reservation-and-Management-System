namespace Hotel_Reservation_and_Management_System
{
    partial class Manager_Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTaglineDashboard = new Label();
            pnlDashboardCard = new Panel();
            btnReports = new Button();
            btnRateManagement = new Button();
            btnUserManagement = new Button();
            btnRoomManagement = new Button();
            pnlAdministrationDivider = new Panel();
            lblAdministration = new Label();
            btnBilling = new Button();
            btnGuestRecords = new Button();
            btnSearchReservation = new Button();
            btnCheckout = new Button();
            btnCheckin = new Button();
            btnNewReservation = new Button();
            pnlDashboardDivider = new Panel();
            lblFrontDeskOperation = new Label();
            lblDashboard = new Label();
            lblStaySyncDashboard = new Label();
            pnlSidebarManager = new Panel();
            btnlogout = new Button();
            flpNav = new FlowLayoutPanel();
            navDashboard = new Button();
            navNewReservation = new Button();
            navCheckIn = new Button();
            navCheckout = new Button();
            navSearchReservation = new Button();
            navGuestRecords = new Button();
            navBilling = new Button();
            navRoomManagement = new Button();
            navUserManagement = new Button();
            navRateManagement = new Button();
            navReports = new Button();
            pnlDashboardCard.SuspendLayout();
            pnlSidebarManager.SuspendLayout();
            flpNav.SuspendLayout();
            SuspendLayout();
            // 
            // lblTaglineDashboard
            // 
            lblTaglineDashboard.AutoSize = true;
            lblTaglineDashboard.BackColor = Color.Transparent;
            lblTaglineDashboard.Font = new Font("Microsoft Sans Serif", 9F);
            lblTaglineDashboard.ForeColor = Color.White;
            lblTaglineDashboard.Location = new Point(22, 69);
            lblTaglineDashboard.MaximumSize = new Size(210, 0);
            lblTaglineDashboard.Name = "lblTaglineDashboard";
            lblTaglineDashboard.RightToLeft = RightToLeft.No;
            lblTaglineDashboard.Size = new Size(206, 30);
            lblTaglineDashboard.TabIndex = 1;
            lblTaglineDashboard.Text = "Seamless reservation, smarter hotel operations";
            // 
            // pnlDashboardCard
            // 
            pnlDashboardCard.Anchor = AnchorStyles.None;
            pnlDashboardCard.AutoSize = true;
            pnlDashboardCard.Controls.Add(btnReports);
            pnlDashboardCard.Controls.Add(btnRateManagement);
            pnlDashboardCard.Controls.Add(btnUserManagement);
            pnlDashboardCard.Controls.Add(btnRoomManagement);
            pnlDashboardCard.Controls.Add(pnlAdministrationDivider);
            pnlDashboardCard.Controls.Add(lblAdministration);
            pnlDashboardCard.Controls.Add(btnBilling);
            pnlDashboardCard.Controls.Add(btnGuestRecords);
            pnlDashboardCard.Controls.Add(btnSearchReservation);
            pnlDashboardCard.Controls.Add(btnCheckout);
            pnlDashboardCard.Controls.Add(btnCheckin);
            pnlDashboardCard.Controls.Add(btnNewReservation);
            pnlDashboardCard.Controls.Add(pnlDashboardDivider);
            pnlDashboardCard.Controls.Add(lblFrontDeskOperation);
            pnlDashboardCard.Controls.Add(lblDashboard);
            pnlDashboardCard.Location = new Point(324, 189);
            pnlDashboardCard.Name = "pnlDashboardCard";
            pnlDashboardCard.Size = new Size(978, 557);
            pnlDashboardCard.TabIndex = 4;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(31, 58, 95);
            btnReports.Cursor = Cursors.Hand;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Microsoft Sans Serif", 11F);
            btnReports.ForeColor = Color.White;
            btnReports.Image = Properties.Resources.reports;
            btnReports.Location = new Point(730, 407);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(175, 115);
            btnReports.TabIndex = 14;
            btnReports.Text = "Reports";
            btnReports.TextImageRelation = TextImageRelation.ImageAboveText;
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnRateManagement
            // 
            btnRateManagement.BackColor = Color.FromArgb(31, 58, 95);
            btnRateManagement.Cursor = Cursors.Hand;
            btnRateManagement.FlatAppearance.BorderSize = 0;
            btnRateManagement.FlatStyle = FlatStyle.Flat;
            btnRateManagement.Font = new Font("Microsoft Sans Serif", 11F);
            btnRateManagement.ForeColor = Color.White;
            btnRateManagement.Image = Properties.Resources.rate_management;
            btnRateManagement.Location = new Point(511, 407);
            btnRateManagement.Name = "btnRateManagement";
            btnRateManagement.Size = new Size(175, 115);
            btnRateManagement.TabIndex = 13;
            btnRateManagement.Text = "Rate Management";
            btnRateManagement.TextImageRelation = TextImageRelation.ImageAboveText;
            btnRateManagement.UseVisualStyleBackColor = false;
            btnRateManagement.Click += btnRateManagement_Click;
            // 
            // btnUserManagement
            // 
            btnUserManagement.BackColor = Color.FromArgb(31, 58, 95);
            btnUserManagement.Cursor = Cursors.Hand;
            btnUserManagement.FlatAppearance.BorderSize = 0;
            btnUserManagement.FlatStyle = FlatStyle.Flat;
            btnUserManagement.Font = new Font("Microsoft Sans Serif", 11F);
            btnUserManagement.ForeColor = Color.White;
            btnUserManagement.Image = Properties.Resources.user_management;
            btnUserManagement.Location = new Point(292, 407);
            btnUserManagement.Name = "btnUserManagement";
            btnUserManagement.Size = new Size(175, 115);
            btnUserManagement.TabIndex = 12;
            btnUserManagement.Text = "User Management";
            btnUserManagement.TextImageRelation = TextImageRelation.ImageAboveText;
            btnUserManagement.UseVisualStyleBackColor = false;
            btnUserManagement.Click += btnUserManagement_Click;
            // 
            // btnRoomManagement
            // 
            btnRoomManagement.BackColor = Color.FromArgb(31, 58, 95);
            btnRoomManagement.Cursor = Cursors.Hand;
            btnRoomManagement.FlatAppearance.BorderSize = 0;
            btnRoomManagement.FlatStyle = FlatStyle.Flat;
            btnRoomManagement.Font = new Font("Microsoft Sans Serif", 11F);
            btnRoomManagement.ForeColor = Color.White;
            btnRoomManagement.Image = Properties.Resources.room_management;
            btnRoomManagement.Location = new Point(73, 407);
            btnRoomManagement.Name = "btnRoomManagement";
            btnRoomManagement.Size = new Size(175, 115);
            btnRoomManagement.TabIndex = 11;
            btnRoomManagement.Text = "Room Management";
            btnRoomManagement.TextImageRelation = TextImageRelation.ImageAboveText;
            btnRoomManagement.UseVisualStyleBackColor = false;
            btnRoomManagement.Click += btnRoomManagement_Click;
            // 
            // pnlAdministrationDivider
            // 
            pnlAdministrationDivider.BackColor = Color.FromArgb(166, 191, 212);
            pnlAdministrationDivider.Location = new Point(331, 374);
            pnlAdministrationDivider.Name = "pnlAdministrationDivider";
            pnlAdministrationDivider.Size = new Size(509, 1);
            pnlAdministrationDivider.TabIndex = 10;
            // 
            // lblAdministration
            // 
            lblAdministration.AutoSize = true;
            lblAdministration.BackColor = Color.Transparent;
            lblAdministration.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdministration.ForeColor = Color.White;
            lblAdministration.Location = new Point(44, 343);
            lblAdministration.Name = "lblAdministration";
            lblAdministration.Size = new Size(110, 20);
            lblAdministration.TabIndex = 9;
            lblAdministration.Text = "Administration";
            // 
            // btnBilling
            // 
            btnBilling.BackColor = Color.FromArgb(42, 157, 143);
            btnBilling.Cursor = Cursors.Hand;
            btnBilling.FlatAppearance.BorderSize = 0;
            btnBilling.FlatStyle = FlatStyle.Flat;
            btnBilling.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBilling.ForeColor = Color.White;
            btnBilling.Image = Properties.Resources.billing;
            btnBilling.Location = new Point(671, 242);
            btnBilling.Name = "btnBilling";
            btnBilling.Size = new Size(235, 85);
            btnBilling.TabIndex = 8;
            btnBilling.Text = "Billing";
            btnBilling.TextImageRelation = TextImageRelation.ImageAboveText;
            btnBilling.UseVisualStyleBackColor = false;
            btnBilling.Click += btnBilling_Click;
            // 
            // btnGuestRecords
            // 
            btnGuestRecords.BackColor = Color.FromArgb(42, 157, 143);
            btnGuestRecords.Cursor = Cursors.Hand;
            btnGuestRecords.FlatAppearance.BorderSize = 0;
            btnGuestRecords.FlatStyle = FlatStyle.Flat;
            btnGuestRecords.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuestRecords.ForeColor = Color.White;
            btnGuestRecords.Image = Properties.Resources.guest_records;
            btnGuestRecords.Location = new Point(372, 242);
            btnGuestRecords.Name = "btnGuestRecords";
            btnGuestRecords.Size = new Size(235, 85);
            btnGuestRecords.TabIndex = 7;
            btnGuestRecords.Text = "Guest Records";
            btnGuestRecords.TextImageRelation = TextImageRelation.ImageAboveText;
            btnGuestRecords.UseVisualStyleBackColor = false;
            btnGuestRecords.Click += btnGuestRecords_Click;
            // 
            // btnSearchReservation
            // 
            btnSearchReservation.BackColor = Color.FromArgb(42, 157, 143);
            btnSearchReservation.Cursor = Cursors.Hand;
            btnSearchReservation.FlatAppearance.BorderSize = 0;
            btnSearchReservation.FlatStyle = FlatStyle.Flat;
            btnSearchReservation.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearchReservation.ForeColor = Color.White;
            btnSearchReservation.Image = Properties.Resources.search_reservations;
            btnSearchReservation.Location = new Point(73, 242);
            btnSearchReservation.Name = "btnSearchReservation";
            btnSearchReservation.Size = new Size(235, 85);
            btnSearchReservation.TabIndex = 6;
            btnSearchReservation.Text = "Search Reservation";
            btnSearchReservation.TextImageRelation = TextImageRelation.ImageAboveText;
            btnSearchReservation.UseVisualStyleBackColor = false;
            btnSearchReservation.Click += btnSearchReservation_Click;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.FromArgb(42, 157, 143);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Image = Properties.Resources.check_out;
            btnCheckout.Location = new Point(671, 149);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(235, 85);
            btnCheckout.TabIndex = 5;
            btnCheckout.Text = "Check-out";
            btnCheckout.TextImageRelation = TextImageRelation.ImageAboveText;
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckOut_Click;
            // 
            // btnCheckin
            // 
            btnCheckin.BackColor = Color.FromArgb(42, 157, 143);
            btnCheckin.Cursor = Cursors.Hand;
            btnCheckin.FlatAppearance.BorderSize = 0;
            btnCheckin.FlatStyle = FlatStyle.Flat;
            btnCheckin.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckin.ForeColor = Color.White;
            btnCheckin.Image = Properties.Resources.check_in;
            btnCheckin.Location = new Point(372, 149);
            btnCheckin.Name = "btnCheckin";
            btnCheckin.Size = new Size(235, 85);
            btnCheckin.TabIndex = 4;
            btnCheckin.Text = "Check-in";
            btnCheckin.TextImageRelation = TextImageRelation.ImageAboveText;
            btnCheckin.UseVisualStyleBackColor = false;
            btnCheckin.Click += btnCheckIn_Click;
            // 
            // btnNewReservation
            // 
            btnNewReservation.BackColor = Color.FromArgb(42, 157, 143);
            btnNewReservation.Cursor = Cursors.Hand;
            btnNewReservation.FlatAppearance.BorderSize = 0;
            btnNewReservation.FlatStyle = FlatStyle.Flat;
            btnNewReservation.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNewReservation.ForeColor = Color.White;
            btnNewReservation.Image = Properties.Resources.new_reservation;
            btnNewReservation.Location = new Point(73, 149);
            btnNewReservation.Name = "btnNewReservation";
            btnNewReservation.Size = new Size(235, 85);
            btnNewReservation.TabIndex = 3;
            btnNewReservation.Text = "New Reservation";
            btnNewReservation.TextImageRelation = TextImageRelation.ImageAboveText;
            btnNewReservation.UseVisualStyleBackColor = false;
            btnNewReservation.Click += btnNewReservation_Click;
            // 
            // pnlDashboardDivider
            // 
            pnlDashboardDivider.BackColor = Color.FromArgb(166, 191, 212);
            pnlDashboardDivider.Location = new Point(331, 97);
            pnlDashboardDivider.Name = "pnlDashboardDivider";
            pnlDashboardDivider.Size = new Size(509, 1);
            pnlDashboardDivider.TabIndex = 2;
            // 
            // lblFrontDeskOperation
            // 
            lblFrontDeskOperation.AutoSize = true;
            lblFrontDeskOperation.BackColor = Color.Transparent;
            lblFrontDeskOperation.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFrontDeskOperation.ForeColor = Color.White;
            lblFrontDeskOperation.Location = new Point(35, 75);
            lblFrontDeskOperation.Name = "lblFrontDeskOperation";
            lblFrontDeskOperation.Size = new Size(162, 20);
            lblFrontDeskOperation.TabIndex = 1;
            lblFrontDeskOperation.Text = "Front Desk Operation";
            // 
            // lblDashboard
            // 
            lblDashboard.AutoSize = true;
            lblDashboard.BackColor = Color.Transparent;
            lblDashboard.FlatStyle = FlatStyle.Flat;
            lblDashboard.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboard.ForeColor = Color.White;
            lblDashboard.Location = new Point(35, 27);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(140, 29);
            lblDashboard.TabIndex = 0;
            lblDashboard.Text = "Dashboard";
            // 
            // lblStaySyncDashboard
            // 
            lblStaySyncDashboard.AutoSize = true;
            lblStaySyncDashboard.BackColor = Color.Transparent;
            lblStaySyncDashboard.Font = new Font("Microsoft Sans Serif", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStaySyncDashboard.ForeColor = Color.White;
            lblStaySyncDashboard.Location = new Point(0, 9);
            lblStaySyncDashboard.Name = "lblStaySyncDashboard";
            lblStaySyncDashboard.Size = new Size(149, 36);
            lblStaySyncDashboard.TabIndex = 0;
            lblStaySyncDashboard.Text = "StaySync";
            // 
            // pnlSidebarManager
            // 
            pnlSidebarManager.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebarManager.Controls.Add(btnlogout);
            pnlSidebarManager.Controls.Add(flpNav);
            pnlSidebarManager.Controls.Add(lblStaySyncDashboard);
            pnlSidebarManager.Controls.Add(lblTaglineDashboard);
            pnlSidebarManager.Dock = DockStyle.Left;
            pnlSidebarManager.Location = new Point(0, 0);
            pnlSidebarManager.Name = "pnlSidebarManager";
            pnlSidebarManager.Size = new Size(250, 735);
            pnlSidebarManager.TabIndex = 5;
            // 
            // btnlogout
            // 
            btnlogout.BackColor = Color.FromArgb(30, 41, 59);
            btnlogout.Dock = DockStyle.Bottom;
            btnlogout.FlatAppearance.BorderSize = 0;
            btnlogout.FlatStyle = FlatStyle.Flat;
            btnlogout.ForeColor = Color.FromArgb(248, 113, 113);
            btnlogout.Image = Properties.Resources.logout;
            btnlogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnlogout.Location = new Point(0, 687);
            btnlogout.Name = "btnlogout";
            btnlogout.Padding = new Padding(16, 0, 0, 0);
            btnlogout.Size = new Size(250, 48);
            btnlogout.TabIndex = 6;
            btnlogout.Text = "Logout";
            btnlogout.TextAlign = ContentAlignment.MiddleLeft;
            btnlogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnlogout.UseVisualStyleBackColor = false;
            btnlogout.Click += btnlogout_Click;
            // 
            // flpNav
            // 
            flpNav.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            flpNav.AutoScroll = true;
            flpNav.Controls.Add(navDashboard);
            flpNav.Controls.Add(navNewReservation);
            flpNav.Controls.Add(navCheckIn);
            flpNav.Controls.Add(navCheckout);
            flpNav.Controls.Add(navSearchReservation);
            flpNav.Controls.Add(navGuestRecords);
            flpNav.Controls.Add(navBilling);
            flpNav.Controls.Add(navRoomManagement);
            flpNav.Controls.Add(navUserManagement);
            flpNav.Controls.Add(navRateManagement);
            flpNav.Controls.Add(navReports);
            flpNav.FlowDirection = FlowDirection.TopDown;
            flpNav.Location = new Point(0, 148);
            flpNav.Name = "flpNav";
            flpNav.Size = new Size(250, 502);
            flpNav.TabIndex = 5;
            flpNav.WrapContents = false;
            // 
            // navDashboard
            // 
            navDashboard.BackColor = Color.FromArgb(15, 23, 42);
            navDashboard.Cursor = Cursors.Hand;
            navDashboard.FlatAppearance.BorderSize = 0;
            navDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navDashboard.FlatStyle = FlatStyle.Flat;
            navDashboard.Font = new Font("Microsoft Sans Serif", 9F);
            navDashboard.ForeColor = Color.FromArgb(226, 232, 240);
            navDashboard.Image = Properties.Resources.dashboard;
            navDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            navDashboard.Location = new Point(3, 3);
            navDashboard.Name = "navDashboard";
            navDashboard.Padding = new Padding(16, 0, 0, 0);
            navDashboard.Size = new Size(243, 48);
            navDashboard.TabIndex = 0;
            navDashboard.Text = "Dashboard";
            navDashboard.TextAlign = ContentAlignment.MiddleLeft;
            navDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            navDashboard.UseVisualStyleBackColor = false;
            // 
            // navNewReservation
            // 
            navNewReservation.BackColor = Color.FromArgb(15, 23, 42);
            navNewReservation.Cursor = Cursors.Hand;
            navNewReservation.FlatAppearance.BorderSize = 0;
            navNewReservation.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navNewReservation.FlatStyle = FlatStyle.Flat;
            navNewReservation.Font = new Font("Microsoft Sans Serif", 9F);
            navNewReservation.ForeColor = Color.FromArgb(226, 232, 240);
            navNewReservation.Image = Properties.Resources.new_reservation;
            navNewReservation.ImageAlign = ContentAlignment.MiddleLeft;
            navNewReservation.Location = new Point(3, 57);
            navNewReservation.Name = "navNewReservation";
            navNewReservation.Padding = new Padding(16, 0, 0, 0);
            navNewReservation.Size = new Size(243, 48);
            navNewReservation.TabIndex = 1;
            navNewReservation.Text = "New Reservation";
            navNewReservation.TextAlign = ContentAlignment.MiddleLeft;
            navNewReservation.TextImageRelation = TextImageRelation.ImageBeforeText;
            navNewReservation.UseVisualStyleBackColor = false;
            navNewReservation.Click += btnNewReservation_Click;
            // 
            // navCheckIn
            // 
            navCheckIn.BackColor = Color.FromArgb(15, 23, 42);
            navCheckIn.Cursor = Cursors.Hand;
            navCheckIn.FlatAppearance.BorderSize = 0;
            navCheckIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navCheckIn.FlatStyle = FlatStyle.Flat;
            navCheckIn.Font = new Font("Microsoft Sans Serif", 9F);
            navCheckIn.ForeColor = Color.FromArgb(226, 232, 240);
            navCheckIn.Image = Properties.Resources.check_in;
            navCheckIn.ImageAlign = ContentAlignment.MiddleLeft;
            navCheckIn.Location = new Point(3, 111);
            navCheckIn.Name = "navCheckIn";
            navCheckIn.Padding = new Padding(16, 0, 0, 0);
            navCheckIn.Size = new Size(243, 48);
            navCheckIn.TabIndex = 2;
            navCheckIn.Text = "Check-In";
            navCheckIn.TextAlign = ContentAlignment.MiddleLeft;
            navCheckIn.TextImageRelation = TextImageRelation.ImageBeforeText;
            navCheckIn.UseVisualStyleBackColor = false;
            navCheckIn.Click += btnCheckIn_Click;
            // 
            // navCheckout
            // 
            navCheckout.BackColor = Color.FromArgb(15, 23, 42);
            navCheckout.Cursor = Cursors.Hand;
            navCheckout.FlatAppearance.BorderSize = 0;
            navCheckout.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navCheckout.FlatStyle = FlatStyle.Flat;
            navCheckout.Font = new Font("Microsoft Sans Serif", 9F);
            navCheckout.ForeColor = Color.FromArgb(226, 232, 240);
            navCheckout.Image = Properties.Resources.check_out;
            navCheckout.ImageAlign = ContentAlignment.MiddleLeft;
            navCheckout.Location = new Point(3, 165);
            navCheckout.Name = "navCheckout";
            navCheckout.Padding = new Padding(16, 0, 0, 0);
            navCheckout.Size = new Size(243, 48);
            navCheckout.TabIndex = 3;
            navCheckout.Text = "Check-Out";
            navCheckout.TextAlign = ContentAlignment.MiddleLeft;
            navCheckout.TextImageRelation = TextImageRelation.ImageBeforeText;
            navCheckout.UseVisualStyleBackColor = false;
            navCheckout.Click += btnCheckOut_Click;
            // 
            // navSearchReservation
            // 
            navSearchReservation.BackColor = Color.FromArgb(15, 23, 42);
            navSearchReservation.Cursor = Cursors.Hand;
            navSearchReservation.FlatAppearance.BorderSize = 0;
            navSearchReservation.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navSearchReservation.FlatStyle = FlatStyle.Flat;
            navSearchReservation.Font = new Font("Microsoft Sans Serif", 9F);
            navSearchReservation.ForeColor = Color.FromArgb(226, 232, 240);
            navSearchReservation.Image = Properties.Resources.search_reservations;
            navSearchReservation.ImageAlign = ContentAlignment.MiddleLeft;
            navSearchReservation.Location = new Point(3, 219);
            navSearchReservation.Name = "navSearchReservation";
            navSearchReservation.Padding = new Padding(16, 0, 0, 0);
            navSearchReservation.Size = new Size(243, 48);
            navSearchReservation.TabIndex = 4;
            navSearchReservation.Text = "Search Reservation";
            navSearchReservation.TextAlign = ContentAlignment.MiddleLeft;
            navSearchReservation.TextImageRelation = TextImageRelation.ImageBeforeText;
            navSearchReservation.UseVisualStyleBackColor = false;
            navSearchReservation.Click += btnSearchReservation_Click;
            // 
            // navGuestRecords
            // 
            navGuestRecords.BackColor = Color.FromArgb(15, 23, 42);
            navGuestRecords.Cursor = Cursors.Hand;
            navGuestRecords.FlatAppearance.BorderSize = 0;
            navGuestRecords.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navGuestRecords.FlatStyle = FlatStyle.Flat;
            navGuestRecords.Font = new Font("Microsoft Sans Serif", 9F);
            navGuestRecords.ForeColor = Color.FromArgb(226, 232, 240);
            navGuestRecords.Image = Properties.Resources.guest_records;
            navGuestRecords.ImageAlign = ContentAlignment.MiddleLeft;
            navGuestRecords.Location = new Point(3, 273);
            navGuestRecords.Name = "navGuestRecords";
            navGuestRecords.Padding = new Padding(16, 0, 0, 0);
            navGuestRecords.Size = new Size(243, 48);
            navGuestRecords.TabIndex = 5;
            navGuestRecords.Text = "Guest Records";
            navGuestRecords.TextAlign = ContentAlignment.MiddleLeft;
            navGuestRecords.TextImageRelation = TextImageRelation.ImageBeforeText;
            navGuestRecords.UseVisualStyleBackColor = false;
            navGuestRecords.Click += btnGuestRecords_Click;
            // 
            // navBilling
            // 
            navBilling.BackColor = Color.FromArgb(15, 23, 42);
            navBilling.Cursor = Cursors.Hand;
            navBilling.FlatAppearance.BorderSize = 0;
            navBilling.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navBilling.FlatStyle = FlatStyle.Flat;
            navBilling.Font = new Font("Microsoft Sans Serif", 9F);
            navBilling.ForeColor = Color.FromArgb(226, 232, 240);
            navBilling.Image = Properties.Resources.billing;
            navBilling.ImageAlign = ContentAlignment.MiddleLeft;
            navBilling.Location = new Point(3, 327);
            navBilling.Name = "navBilling";
            navBilling.Padding = new Padding(16, 0, 0, 0);
            navBilling.Size = new Size(243, 48);
            navBilling.TabIndex = 6;
            navBilling.Text = "Billing";
            navBilling.TextAlign = ContentAlignment.MiddleLeft;
            navBilling.TextImageRelation = TextImageRelation.ImageBeforeText;
            navBilling.UseVisualStyleBackColor = false;
            navBilling.Click += btnBilling_Click;
            // 
            // navRoomManagement
            // 
            navRoomManagement.BackColor = Color.FromArgb(15, 23, 42);
            navRoomManagement.Cursor = Cursors.Hand;
            navRoomManagement.FlatAppearance.BorderSize = 0;
            navRoomManagement.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navRoomManagement.FlatStyle = FlatStyle.Flat;
            navRoomManagement.Font = new Font("Microsoft Sans Serif", 9F);
            navRoomManagement.ForeColor = Color.FromArgb(226, 232, 240);
            navRoomManagement.Image = Properties.Resources.room_management;
            navRoomManagement.Location = new Point(3, 381);
            navRoomManagement.Name = "navRoomManagement";
            navRoomManagement.Padding = new Padding(16, 0, 0, 0);
            navRoomManagement.Size = new Size(243, 48);
            navRoomManagement.TabIndex = 7;
            navRoomManagement.Text = "Room Management";
            navRoomManagement.TextAlign = ContentAlignment.MiddleLeft;
            navRoomManagement.TextImageRelation = TextImageRelation.ImageBeforeText;
            navRoomManagement.UseVisualStyleBackColor = false;
            navRoomManagement.Click += btnRoomManagement_Click;
            // 
            // navUserManagement
            // 
            navUserManagement.BackColor = Color.FromArgb(15, 23, 42);
            navUserManagement.Cursor = Cursors.Hand;
            navUserManagement.FlatAppearance.BorderSize = 0;
            navUserManagement.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navUserManagement.FlatStyle = FlatStyle.Flat;
            navUserManagement.Font = new Font("Microsoft Sans Serif", 9F);
            navUserManagement.ForeColor = Color.FromArgb(226, 232, 240);
            navUserManagement.Image = Properties.Resources.user_management;
            navUserManagement.ImageAlign = ContentAlignment.MiddleLeft;
            navUserManagement.Location = new Point(3, 435);
            navUserManagement.Name = "navUserManagement";
            navUserManagement.Padding = new Padding(16, 0, 0, 0);
            navUserManagement.Size = new Size(243, 48);
            navUserManagement.TabIndex = 8;
            navUserManagement.Text = "User Management";
            navUserManagement.TextAlign = ContentAlignment.MiddleLeft;
            navUserManagement.TextImageRelation = TextImageRelation.ImageBeforeText;
            navUserManagement.UseVisualStyleBackColor = false;
            navUserManagement.Click += btnUserManagement_Click;
            // 
            // navRateManagement
            // 
            navRateManagement.BackColor = Color.FromArgb(15, 23, 42);
            navRateManagement.FlatAppearance.BorderSize = 0;
            navRateManagement.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navRateManagement.FlatStyle = FlatStyle.Flat;
            navRateManagement.Font = new Font("Microsoft Sans Serif", 9F);
            navRateManagement.ForeColor = Color.FromArgb(226, 232, 240);
            navRateManagement.Image = Properties.Resources.rate_management;
            navRateManagement.ImageAlign = ContentAlignment.MiddleLeft;
            navRateManagement.Location = new Point(3, 489);
            navRateManagement.Name = "navRateManagement";
            navRateManagement.Padding = new Padding(16, 0, 0, 0);
            navRateManagement.Size = new Size(243, 48);
            navRateManagement.TabIndex = 9;
            navRateManagement.Text = "Rate Management";
            navRateManagement.TextAlign = ContentAlignment.MiddleLeft;
            navRateManagement.TextImageRelation = TextImageRelation.ImageBeforeText;
            navRateManagement.UseVisualStyleBackColor = false;
            navRateManagement.Click += btnRateManagement_Click;
            // 
            // navReports
            // 
            navReports.BackColor = Color.FromArgb(15, 23, 42);
            navReports.FlatAppearance.BorderSize = 0;
            navReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            navReports.FlatStyle = FlatStyle.Flat;
            navReports.Font = new Font("Microsoft Sans Serif", 9F);
            navReports.ForeColor = Color.FromArgb(226, 232, 240);
            navReports.Image = Properties.Resources.reports;
            navReports.ImageAlign = ContentAlignment.MiddleLeft;
            navReports.Location = new Point(3, 543);
            navReports.Name = "navReports";
            navReports.Padding = new Padding(16, 0, 0, 0);
            navReports.Size = new Size(243, 48);
            navReports.TabIndex = 10;
            navReports.Text = "Reports";
            navReports.TextAlign = ContentAlignment.MiddleLeft;
            navReports.TextImageRelation = TextImageRelation.ImageBeforeText;
            navReports.UseVisualStyleBackColor = false;
            navReports.Click += btnReports_Click;
            // 
            // Manager_Dashboard
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSize = true;
            BackColor = Color.FromArgb(15, 23, 42);
            BackgroundImage = Properties.Resources.artistic_blurry_colorful_wallpaper_background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1370, 735);
            Controls.Add(pnlSidebarManager);
            Controls.Add(pnlDashboardCard);
            Cursor = Cursors.Hand;
            Font = new Font("Microsoft Sans Serif", 9F);
            ForeColor = Color.FromArgb(226, 232, 240);
            Name = "Manager_Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard";
            WindowState = FormWindowState.Maximized;
            Load += Manager_Dashboard_Load;
            Resize += Manager_Dashboard_Resize;
            pnlDashboardCard.ResumeLayout(false);
            pnlDashboardCard.PerformLayout();
            pnlSidebarManager.ResumeLayout(false);
            pnlSidebarManager.PerformLayout();
            flpNav.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TableLayoutPanel tlpAdmin;
        private Label lblTaglineDashboard;
        private Button btnNewReservation;
        private Panel pnlDashboardCard;
        private Label lblFrontDeskOperation;
        private Label lblDashboard;
        private Button btnBilling;
        private Button btnGuestRecords;
        private Button btnSearchReservation;
        private Button btnCheckout;
        private Button btnCheckin;
        private Panel pnlDashboardDivider;
        private Button btnReports;
        private Button btnRateManagement;
        private Button btnUserManagement;
        private Button btnRoomManagement;
        private Panel pnlAdministrationDivider;
        private Label lblAdministration;
        private Label lblStaySyncDashboard;
        private Panel pnlSidebarManager;
        private FlowLayoutPanel flpNav;
        private Button btnlogout;
        private Button navDashboard;
        private Button navNewReservation;
        private Button navCheckIn;
        private Button navCheckout;
        private Button navSearchReservation;
        private Button navGuestRecords;
        private Button navBilling;
        private Button navRoomManagement;
        private Button navUserManagement;
        private Button navRateManagement;
        private Button navReports;
    }
}