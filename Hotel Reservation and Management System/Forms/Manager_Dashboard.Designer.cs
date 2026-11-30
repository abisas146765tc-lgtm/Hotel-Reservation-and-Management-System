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
            lblStaySyncDashboard = new Label();
            lblTaglineDashboard = new Label();
            btnlogout = new Button();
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
            pnlDashboardCard.SuspendLayout();
            SuspendLayout();
            // 
            // lblStaySyncDashboard
            // 
            lblStaySyncDashboard.AutoSize = true;
            lblStaySyncDashboard.BackColor = Color.Transparent;
            lblStaySyncDashboard.Font = new Font("Microsoft Sans Serif", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStaySyncDashboard.ForeColor = Color.White;
            lblStaySyncDashboard.Location = new Point(31, 25);
            lblStaySyncDashboard.Name = "lblStaySyncDashboard";
            lblStaySyncDashboard.Size = new Size(149, 36);
            lblStaySyncDashboard.TabIndex = 0;
            lblStaySyncDashboard.Text = "StaySync";
            // 
            // lblTaglineDashboard
            // 
            lblTaglineDashboard.AutoSize = true;
            lblTaglineDashboard.BackColor = Color.Transparent;
            lblTaglineDashboard.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTaglineDashboard.ForeColor = Color.White;
            lblTaglineDashboard.Location = new Point(31, 79);
            lblTaglineDashboard.Name = "lblTaglineDashboard";
            lblTaglineDashboard.RightToLeft = RightToLeft.Yes;
            lblTaglineDashboard.Size = new Size(341, 20);
            lblTaglineDashboard.TabIndex = 1;
            lblTaglineDashboard.Text = "Seamless reservation, smarter hotel operations";
            // 
            // btnlogout
            // 
            btnlogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnlogout.BackColor = Color.Transparent;
            btnlogout.FlatStyle = FlatStyle.Flat;
            btnlogout.ForeColor = Color.White;
            btnlogout.Location = new Point(1207, 35);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(115, 42);
            btnlogout.TabIndex = 3;
            btnlogout.Text = "⍈ Logout";
            btnlogout.UseVisualStyleBackColor = false;
            btnlogout.Click += btnlogout_Click;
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
            lblDashboard.Location = new Point(35, 25);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(140, 29);
            lblDashboard.TabIndex = 0;
            lblDashboard.Text = "Dashboard";
            // 
            // Manager_Dashboard
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSize = true;
            BackgroundImage = Properties.Resources.artistic_blurry_colorful_wallpaper_background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1370, 735);
            Controls.Add(btnlogout);
            Controls.Add(lblTaglineDashboard);
            Controls.Add(lblStaySyncDashboard);
            Controls.Add(pnlDashboardCard);
            ForeColor = Color.Black;
            Name = "Manager_Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard";
            WindowState = FormWindowState.Maximized;
            Load += Manager_Dashboard_Load;
            Resize += Manager_Dashboard_Resize;
            pnlDashboardCard.ResumeLayout(false);
            pnlDashboardCard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TableLayoutPanel tlpAdmin;
        private Label lblStaySyncDashboard;
        private Label lblTaglineDashboard;
        private Button btnNewReservation;
        private Button btnlogout;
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
    }
}