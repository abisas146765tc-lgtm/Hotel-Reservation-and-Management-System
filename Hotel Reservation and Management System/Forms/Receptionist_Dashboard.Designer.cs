namespace Hotel_Reservation_and_Management_System
{
    partial class Receptionist_Dashboard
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
            btnGuestRecordsReceptionist = new Button();
            btnSearchReservationManageReceptionist = new Button();
            btnCheckoutReceptionist = new Button();
            btnCheckinReceptionist = new Button();
            btnNewReservationReceptionist = new Button();
            pnlDashboardDividerReceptionist = new Panel();
            lblReceptionist = new Label();
            lblDashboardReceptionist = new Label();
            btnlogoutReceptionist = new Button();
            lblTaglineDashboardReceptionist = new Label();
            lblStaySyncDashboardReceptionist = new Label();
            pnlDashboardCardReceptionist = new Panel();
            pnlDashboardCardReceptionist.SuspendLayout();
            SuspendLayout();
            // 
            // btnGuestRecordsReceptionist
            // 
            btnGuestRecordsReceptionist.BackColor = Color.FromArgb(42, 157, 143);
            btnGuestRecordsReceptionist.Cursor = Cursors.Hand;
            btnGuestRecordsReceptionist.FlatAppearance.BorderSize = 0;
            btnGuestRecordsReceptionist.FlatStyle = FlatStyle.Flat;
            btnGuestRecordsReceptionist.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuestRecordsReceptionist.ForeColor = Color.White;
            btnGuestRecordsReceptionist.Image = Properties.Resources.guest_records;
            btnGuestRecordsReceptionist.Location = new Point(370, 164);
            btnGuestRecordsReceptionist.Margin = new Padding(2, 2, 2, 2);
            btnGuestRecordsReceptionist.Name = "btnGuestRecordsReceptionist";
            btnGuestRecordsReceptionist.Size = new Size(164, 57);
            btnGuestRecordsReceptionist.TabIndex = 7;
            btnGuestRecordsReceptionist.Text = "Guest Records";
            btnGuestRecordsReceptionist.TextImageRelation = TextImageRelation.ImageAboveText;
            btnGuestRecordsReceptionist.UseVisualStyleBackColor = false;
            btnGuestRecordsReceptionist.Click += btnGuestRecord_Click;
            // 
            // btnSearchReservationManageReceptionist
            // 
            btnSearchReservationManageReceptionist.BackColor = Color.FromArgb(42, 157, 143);
            btnSearchReservationManageReceptionist.Cursor = Cursors.Hand;
            btnSearchReservationManageReceptionist.FlatAppearance.BorderSize = 0;
            btnSearchReservationManageReceptionist.FlatStyle = FlatStyle.Flat;
            btnSearchReservationManageReceptionist.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearchReservationManageReceptionist.ForeColor = Color.White;
            btnSearchReservationManageReceptionist.Image = Properties.Resources.search_reservations;
            btnSearchReservationManageReceptionist.Location = new Point(151, 164);
            btnSearchReservationManageReceptionist.Margin = new Padding(2, 2, 2, 2);
            btnSearchReservationManageReceptionist.Name = "btnSearchReservationManageReceptionist";
            btnSearchReservationManageReceptionist.Size = new Size(164, 57);
            btnSearchReservationManageReceptionist.TabIndex = 6;
            btnSearchReservationManageReceptionist.Text = "Search/Manage Reservation";
            btnSearchReservationManageReceptionist.TextImageRelation = TextImageRelation.ImageAboveText;
            btnSearchReservationManageReceptionist.UseVisualStyleBackColor = false;
            btnSearchReservationManageReceptionist.Click += btnManageReservation_Click;
            // 
            // btnCheckoutReceptionist
            // 
            btnCheckoutReceptionist.BackColor = Color.FromArgb(42, 157, 143);
            btnCheckoutReceptionist.Cursor = Cursors.Hand;
            btnCheckoutReceptionist.FlatAppearance.BorderSize = 0;
            btnCheckoutReceptionist.FlatStyle = FlatStyle.Flat;
            btnCheckoutReceptionist.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckoutReceptionist.ForeColor = Color.White;
            btnCheckoutReceptionist.Image = Properties.Resources.check_out;
            btnCheckoutReceptionist.Location = new Point(470, 89);
            btnCheckoutReceptionist.Margin = new Padding(2, 2, 2, 2);
            btnCheckoutReceptionist.Name = "btnCheckoutReceptionist";
            btnCheckoutReceptionist.Size = new Size(164, 57);
            btnCheckoutReceptionist.TabIndex = 5;
            btnCheckoutReceptionist.Text = "Check-out";
            btnCheckoutReceptionist.TextImageRelation = TextImageRelation.ImageAboveText;
            btnCheckoutReceptionist.UseVisualStyleBackColor = false;
            btnCheckoutReceptionist.Click += btnCheckOut_Click;
            // 
            // btnCheckinReceptionist
            // 
            btnCheckinReceptionist.BackColor = Color.FromArgb(42, 157, 143);
            btnCheckinReceptionist.Cursor = Cursors.Hand;
            btnCheckinReceptionist.FlatAppearance.BorderSize = 0;
            btnCheckinReceptionist.FlatStyle = FlatStyle.Flat;
            btnCheckinReceptionist.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckinReceptionist.ForeColor = Color.White;
            btnCheckinReceptionist.Image = Properties.Resources.check_in;
            btnCheckinReceptionist.Location = new Point(260, 89);
            btnCheckinReceptionist.Margin = new Padding(2, 2, 2, 2);
            btnCheckinReceptionist.Name = "btnCheckinReceptionist";
            btnCheckinReceptionist.Size = new Size(164, 57);
            btnCheckinReceptionist.TabIndex = 4;
            btnCheckinReceptionist.Text = "Check-in";
            btnCheckinReceptionist.TextImageRelation = TextImageRelation.ImageAboveText;
            btnCheckinReceptionist.UseVisualStyleBackColor = false;
            btnCheckinReceptionist.Click += btnCheckIn_Click;
            // 
            // btnNewReservationReceptionist
            // 
            btnNewReservationReceptionist.BackColor = Color.FromArgb(42, 157, 143);
            btnNewReservationReceptionist.Cursor = Cursors.Hand;
            btnNewReservationReceptionist.FlatAppearance.BorderSize = 0;
            btnNewReservationReceptionist.FlatStyle = FlatStyle.Flat;
            btnNewReservationReceptionist.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNewReservationReceptionist.ForeColor = Color.White;
            btnNewReservationReceptionist.Image = Properties.Resources.new_reservation;
            btnNewReservationReceptionist.Location = new Point(51, 89);
            btnNewReservationReceptionist.Margin = new Padding(2, 2, 2, 2);
            btnNewReservationReceptionist.Name = "btnNewReservationReceptionist";
            btnNewReservationReceptionist.Size = new Size(164, 57);
            btnNewReservationReceptionist.TabIndex = 3;
            btnNewReservationReceptionist.Text = "New Reservation";
            btnNewReservationReceptionist.TextImageRelation = TextImageRelation.ImageAboveText;
            btnNewReservationReceptionist.UseVisualStyleBackColor = false;
            btnNewReservationReceptionist.Click += btnNewReservation_Click;
            // 
            // pnlDashboardDividerReceptionist
            // 
            pnlDashboardDividerReceptionist.BackColor = Color.FromArgb(166, 191, 212);
            pnlDashboardDividerReceptionist.Location = new Point(133, 58);
            pnlDashboardDividerReceptionist.Margin = new Padding(2, 2, 2, 2);
            pnlDashboardDividerReceptionist.Name = "pnlDashboardDividerReceptionist";
            pnlDashboardDividerReceptionist.Size = new Size(469, 1);
            pnlDashboardDividerReceptionist.TabIndex = 2;
            // 
            // lblReceptionist
            // 
            lblReceptionist.AutoSize = true;
            lblReceptionist.BackColor = Color.Transparent;
            lblReceptionist.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReceptionist.ForeColor = Color.White;
            lblReceptionist.Location = new Point(24, 45);
            lblReceptionist.Margin = new Padding(2, 0, 2, 0);
            lblReceptionist.Name = "lblReceptionist";
            lblReceptionist.Size = new Size(98, 20);
            lblReceptionist.TabIndex = 1;
            lblReceptionist.Text = "Receptionist";
            // 
            // lblDashboardReceptionist
            // 
            lblDashboardReceptionist.AutoSize = true;
            lblDashboardReceptionist.BackColor = Color.Transparent;
            lblDashboardReceptionist.FlatStyle = FlatStyle.Flat;
            lblDashboardReceptionist.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardReceptionist.ForeColor = Color.White;
            lblDashboardReceptionist.Location = new Point(24, 15);
            lblDashboardReceptionist.Margin = new Padding(2, 0, 2, 0);
            lblDashboardReceptionist.Name = "lblDashboardReceptionist";
            lblDashboardReceptionist.Size = new Size(140, 29);
            lblDashboardReceptionist.TabIndex = 0;
            lblDashboardReceptionist.Text = "Dashboard";
            // 
            // btnlogoutReceptionist
            // 
            btnlogoutReceptionist.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnlogoutReceptionist.BackColor = Color.Transparent;
            btnlogoutReceptionist.FlatStyle = FlatStyle.Flat;
            btnlogoutReceptionist.ForeColor = Color.White;
            btnlogoutReceptionist.Location = new Point(868, 24);
            btnlogoutReceptionist.Margin = new Padding(2, 2, 2, 2);
            btnlogoutReceptionist.Name = "btnlogoutReceptionist";
            btnlogoutReceptionist.Size = new Size(80, 25);
            btnlogoutReceptionist.TabIndex = 7;
            btnlogoutReceptionist.Text = "⍈ Logout";
            btnlogoutReceptionist.UseVisualStyleBackColor = false;
            btnlogoutReceptionist.Click += btnlogoutReceptionist_Click;
            // 
            // lblTaglineDashboardReceptionist
            // 
            lblTaglineDashboardReceptionist.AutoSize = true;
            lblTaglineDashboardReceptionist.BackColor = Color.Transparent;
            lblTaglineDashboardReceptionist.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTaglineDashboardReceptionist.ForeColor = Color.White;
            lblTaglineDashboardReceptionist.Location = new Point(22, 47);
            lblTaglineDashboardReceptionist.Margin = new Padding(2, 0, 2, 0);
            lblTaglineDashboardReceptionist.Name = "lblTaglineDashboardReceptionist";
            lblTaglineDashboardReceptionist.RightToLeft = RightToLeft.Yes;
            lblTaglineDashboardReceptionist.Size = new Size(341, 20);
            lblTaglineDashboardReceptionist.TabIndex = 6;
            lblTaglineDashboardReceptionist.Text = "Seamless reservation, smarter hotel operations";
            // 
            // lblStaySyncDashboardReceptionist
            // 
            lblStaySyncDashboardReceptionist.AutoSize = true;
            lblStaySyncDashboardReceptionist.BackColor = Color.Transparent;
            lblStaySyncDashboardReceptionist.Font = new Font("Microsoft Sans Serif", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStaySyncDashboardReceptionist.ForeColor = Color.White;
            lblStaySyncDashboardReceptionist.Location = new Point(22, 15);
            lblStaySyncDashboardReceptionist.Margin = new Padding(2, 0, 2, 0);
            lblStaySyncDashboardReceptionist.Name = "lblStaySyncDashboardReceptionist";
            lblStaySyncDashboardReceptionist.Size = new Size(149, 36);
            lblStaySyncDashboardReceptionist.TabIndex = 5;
            lblStaySyncDashboardReceptionist.Text = "StaySync";
            // 
            // pnlDashboardCardReceptionist
            // 
            pnlDashboardCardReceptionist.Anchor = AnchorStyles.None;
            pnlDashboardCardReceptionist.AutoSize = true;
            pnlDashboardCardReceptionist.Controls.Add(btnGuestRecordsReceptionist);
            pnlDashboardCardReceptionist.Controls.Add(btnSearchReservationManageReceptionist);
            pnlDashboardCardReceptionist.Controls.Add(btnCheckoutReceptionist);
            pnlDashboardCardReceptionist.Controls.Add(btnCheckinReceptionist);
            pnlDashboardCardReceptionist.Controls.Add(btnNewReservationReceptionist);
            pnlDashboardCardReceptionist.Controls.Add(pnlDashboardDividerReceptionist);
            pnlDashboardCardReceptionist.Controls.Add(lblReceptionist);
            pnlDashboardCardReceptionist.Controls.Add(lblDashboardReceptionist);
            pnlDashboardCardReceptionist.Location = new Point(178, 106);
            pnlDashboardCardReceptionist.Margin = new Padding(2, 2, 2, 2);
            pnlDashboardCardReceptionist.Name = "pnlDashboardCardReceptionist";
            pnlDashboardCardReceptionist.Size = new Size(685, 258);
            pnlDashboardCardReceptionist.TabIndex = 8;
            // 
            // Receptionist_Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.ButtonHighlight;
            BackgroundImage = Properties.Resources.artistic_blurry_colorful_wallpaper_background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(956, 439);
            Controls.Add(btnlogoutReceptionist);
            Controls.Add(lblTaglineDashboardReceptionist);
            Controls.Add(lblStaySyncDashboardReceptionist);
            Controls.Add(pnlDashboardCardReceptionist);
            Cursor = Cursors.Hand;
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MinimumSize = new Size(706, 437);
            Name = "Receptionist_Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Receptionist";
            WindowState = FormWindowState.Maximized;
            Load += Receptionist_Dashboard_Load;
            pnlDashboardCardReceptionist.ResumeLayout(false);
            pnlDashboardCardReceptionist.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnGuestRecordsReceptionist;
        private Button btnSearchReservationManageReceptionist;
        private Button btnCheckoutReceptionist;
        private Button btnCheckinReceptionist;
        private Button btnNewReservationReceptionist;
        private Panel pnlDashboardDividerReceptionist;
        private Label lblReceptionist;
        private Label lblDashboardReceptionist;
        private Button btnlogoutReceptionist;
        private Label lblTaglineDashboardReceptionist;
        private Label lblStaySyncDashboardReceptionist;
        private Panel pnlDashboardCardReceptionist;
    }
}