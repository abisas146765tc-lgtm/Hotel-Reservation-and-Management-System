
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

            // Frosted glass + rounded corners on the main card
            pnlDashboardCard.BackColor = Color.FromArgb(45, 255, 255, 255);
            RoundControl(pnlDashboardCard, 30);

            // Round all front desk buttons
            RoundControl(btnNewReservation, 16);
            RoundControl(btnCheckin, 16);
            RoundControl(btnCheckout, 16);
            RoundControl(btnSearchReservation, 16);
            RoundControl(btnGuestRecords, 16);
            RoundControl(btnBilling, 16);

            // Round administration buttons
            RoundControl(btnRoomManagement, 16);
            RoundControl(btnUserManagement, 16);
            RoundControl(btnRateManagement, 16);
            RoundControl(btnReports, 16);

            // Center immediately on startup
            Manager_Dashboard_Resize(null, null);
        }

        private void RoundControl(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(
                control.Width - radius,
                control.Height - radius,
                radius, radius, 0, 90);

            path.AddArc(
                0, control.Height - radius,
                radius, radius, 90, 90);

            path.CloseAllFigures();
            control.Region = new Region(path);
        }

        private void Manager_Dashboard_Resize(object sender, EventArgs e)
        {
            pnlDashboardCard.Left =
                (this.ClientSize.Width - pnlDashboardCard.Width) / 2;

            int centerY =
                (this.ClientSize.Height - pnlDashboardCard.Height) / 2 + 30;

            pnlDashboardCard.Top = Math.Max(120, centerY);
        }

        // Front Desk Buttons

        private void btnNewReservation_Click(object sender, EventArgs e)
        {
            var newResForm = new NewReservation();
            newResForm.ShowDialog();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            var checkInForm = new CheckIn();
            checkInForm.ShowDialog();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            var checkOutForm = new CheckOut();
            checkOutForm.ShowDialog();
        }

        private void btnSearchReservation_Click(object sender, EventArgs e)
        {
            var searchResForm = new SearchReservation();
            searchResForm.ShowDialog();
        }

        private void btnGuestRecords_Click(object sender, EventArgs e)
        {
            var guestRecordsForm = new GuestRecords();
            guestRecordsForm.ShowDialog();
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            var billingForm = new Billing();
            billingForm.ShowDialog();
        }

        // Administration Buttons

        private void btnRoomManagement_Click(object sender, EventArgs e)
        {
            var roomForm = new RoomManagement();
            roomForm.ShowDialog();
        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            var userForm = new UserManagement();
            userForm.ShowDialog();
        }

        private void btnRateManagement_Click(object sender, EventArgs e)
        {
            var rateForm = new RateManagement();
            rateForm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            var reportsForm = new Reports();
            reportsForm.ShowDialog();
        }

        // Logout

        private void btnlogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Are you sure you want to log out?",
               "Confirm Logout",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void navNewReservation_Click(object sender, EventArgs e)
        {
            new NewReservation().Show();
        }
        private void Manager_Dashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
