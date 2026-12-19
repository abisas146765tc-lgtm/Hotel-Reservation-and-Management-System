using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Hotel_Reservation_and_Management_System
{
    public partial class Manager_Dashboard : Form
    {
        public Manager_Dashboard()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            pnlDashboardCard.BackColor = Color.FromArgb(40, 255, 255, 255);
            ApplyRoundedCorners(pnlDashboardCard, 20);
            pnlDashboardCard.Resize += (s, e) => ApplyRoundedCorners(pnlDashboardCard, 20);

            navDashboard.Click += (s, e) => SetActiveNav(navDashboard);
            SetActiveNav(navDashboard);
        }

        private void ApplyRoundedCorners(Control control, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(control.Width - d, 0, d, d, 270, 90);
            path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
            path.AddArc(0, control.Height - d, d, d, 90, 90);
            path.CloseFigure();
            control.Region = new Region(path);
        }

        private void SetActiveNav(Button activeButton)
        {
            Button[] navButtons =
            {
                navDashboard, navNewReservation, navCheckIn, navCheckout,
                navSearchReservation, navGuestRecords, navBilling,
                navRoomManagement, navUserManagement, navRateManagement, navReports
            };

            foreach (Button btn in navButtons)
            {
                btn.BackColor = Color.FromArgb(15, 23, 42);
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }

            activeButton.BackColor = Color.FromArgb(42, 157, 143);
            activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void OpenScreen(Button navButton, Form screen)
        {
            SetActiveNav(navButton);
            screen.ShowDialog();
            SetActiveNav(navDashboard);
        }

        private void Manager_Dashboard_Load(object? sender, EventArgs e) { }
        private void Manager_Dashboard_Resize(object? sender, EventArgs e) { }

        // Sidebar Navigation Handlers (Wired by Designer)
        private void navNewReservation_Click(object? sender, EventArgs e) => OpenScreen(navNewReservation, new NewReservation());
        private void navCheckIn_Click(object? sender, EventArgs e) => OpenScreen(navCheckIn, new CheckIn());
        private void navCheckout_Click(object? sender, EventArgs e) => OpenScreen(navCheckout, new CheckOut());
        private void navSearchReservation_Click(object? sender, EventArgs e) => OpenScreen(navSearchReservation, new SearchReservation());
        private void navGuestRecords_Click(object? sender, EventArgs e) => OpenScreen(navGuestRecords, new GuestRecords());
        private void navBilling_Click(object? sender, EventArgs e) => OpenScreen(navBilling, new Billing());
        private void navRoomManagement_Click(object? sender, EventArgs e) => OpenScreen(navRoomManagement, new RoomManagement());
        private void navUserManagement_Click(object? sender, EventArgs e) => OpenScreen(navUserManagement, new UserManagement());
        private void navRateManagement_Click(object? sender, EventArgs e) => OpenScreen(navRateManagement, new RateManagement());
        private void navReports_Click(object? sender, EventArgs e) => OpenScreen(navReports, new Reports());

        // Center Shortcut Card Handlers (Wired by Designer)
        private void btnNewReservation_Click(object? sender, EventArgs e) => OpenScreen(navNewReservation, new NewReservation());
        private void btnCheckIn_Click(object? sender, EventArgs e) => OpenScreen(navCheckIn, new CheckIn());
        private void btnCheckOut_Click(object? sender, EventArgs e) => OpenScreen(navCheckout, new CheckOut());
        private void btnSearchReservation_Click(object? sender, EventArgs e) => OpenScreen(navSearchReservation, new SearchReservation());
        private void btnGuestRecords_Click(object? sender, EventArgs e) => OpenScreen(navGuestRecords, new GuestRecords());
        private void btnBilling_Click(object? sender, EventArgs e) => OpenScreen(navBilling, new Billing());
        private void btnRoomManagement_Click(object? sender, EventArgs e) => OpenScreen(navRoomManagement, new RoomManagement());
        private void btnUserManagement_Click(object? sender, EventArgs e) => OpenScreen(navUserManagement, new UserManagement());
        private void btnRateManagement_Click(object? sender, EventArgs e) => OpenScreen(navRateManagement, new RateManagement());
        private void btnReports_Click(object? sender, EventArgs e) => OpenScreen(navReports, new Reports());

        private void btnlogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new frmLogin().Show();
                this.Close();
            }
        }
    }
}
