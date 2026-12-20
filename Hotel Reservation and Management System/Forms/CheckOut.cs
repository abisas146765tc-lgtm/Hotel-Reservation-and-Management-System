using Hotel_Reservation_and_Management_System.Configuration;
using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;
    using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Hotel_Reservation_and_Management_System
{
    public partial class CheckOut : Form
    {
        private readonly IPaymentRepository _paymentRepo =
        RepositoryFactory.CreatePaymentRepository();
        private readonly ReservationRepository _resRepo = new();
        private readonly RoomRepository _roomRepo = new();
        private readonly BillRepository _billRepo = new();
        private List<Reservation> _checkedInReservations = new();
        private List<Room> _allRooms = new();

        public CheckOut()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            txtExtraCharges.TextChanged += (s, e) => RecalculateBalance();
            txtSearch.TextChanged += (s, e) => RefreshGrid();
            dgvCheckedIn.CellClick += dgvCheckedIn_CellClick;
            dgvCheckedIn.SelectionChanged += (s, e) =>
            {
                if (dgvCheckedIn.CurrentRow != null && dgvCheckedIn.CurrentRow.Index >= 0)
                    dgvCheckedIn_CellClick(s, new DataGridViewCellEventArgs(0, dgvCheckedIn.CurrentRow.Index));
            };
            btnCheckOut.Click += btnCheckOut_Click;
            btnClear.Click += (s, e) => ClearFields();
            btnBack.Click += (s, e) => this.Close();

            LoadInitialData();
        }

        private void LoadInitialData()
        {
            txtReservationId.ReadOnly = true;
            txtGuestName.ReadOnly = true;
            txtRoomNumber.ReadOnly = true;
            txtCheckInDate.ReadOnly = true;
            txtRoomCharges.ReadOnly = true;
            txtTotalDue.ReadOnly = true;
            dtpCheckOutDate.Value = DateTime.Today;

            if (cmbRoomCondition.Items.Count == 0)
                cmbRoomCondition.Items.AddRange(new object[] { "Clean / Ready", "Needs Cleaning", "Maintenance Required" });
            cmbRoomCondition.SelectedIndex = 0;

            LoadCheckedInGuests();
        }

        private void LoadCheckedInGuests()
        {
            _allRooms = _roomRepo.GetAllRooms();
            _checkedInReservations = _resRepo.GetAllReservation()
                .Where(r => r.Status == ReservationStatus.CheckedIn)
                .ToList();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvCheckedIn.Rows.Clear();
            string keyword = txtSearch.Text.Trim();
            if (keyword.StartsWith("Search", StringComparison.OrdinalIgnoreCase)) keyword = "";

            var filtered = _checkedInReservations.Where(r =>
                string.IsNullOrEmpty(keyword) ||
                r.ReservationID.ToString().Contains(keyword) ||
                r.GuestName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                r.RoomNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            foreach (var res in filtered)
            {
                var bill = _billRepo.GetByReservationId(res.ReservationID);
                decimal total = bill?.TotalAmount ?? Math.Round(res.TotalAmount * 1.12m, 2);
                decimal paid = _paymentRepo.GetTotalPaid(res.ReservationID);
                decimal balance = Math.Max(0, total - paid);

                dgvCheckedIn.Rows.Add(
                    res.ReservationID,
                    res.GuestName,
                    res.RoomNumber,
                    res.RoomType,
                    res.CheckInDate.ToString("MMM dd, yyyy"),
                    res.CheckOutDate.ToString("MMM dd, yyyy"),
                    $"₱{balance:N2}",
                    res.Status.ToString());
            }
        }

        private void dgvCheckedIn_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!int.TryParse(dgvCheckedIn.Rows[e.RowIndex].Cells[0].Value?.ToString(), out int id)) return;

            var res = _checkedInReservations.FirstOrDefault(r => r.ReservationID == id);
            if (res == null) return;

            var bill = _billRepo.GetByReservationId(id);
            txtReservationId.Text = res.ReservationID.ToString();
            txtGuestName.Text = res.GuestName;
            txtRoomNumber.Text = res.RoomNumber;
            txtCheckInDate.Text = res.CheckInDate.ToString("MMM dd, yyyy");
            dtpCheckOutDate.Value = DateTime.Today;
            txtRoomCharges.Text = res.TotalAmount.ToString("F2");
            txtExtraCharges.Text = bill != null ? Math.Max(0, bill.Subtotal - res.TotalAmount).ToString("F2") : "0.00";
            RecalculateBalance();
        }

        private void RecalculateBalance()
        {
            if (!int.TryParse(txtReservationId.Text, out int resId)) return;
            decimal.TryParse(txtRoomCharges.Text, out decimal room);
            decimal.TryParse(txtExtraCharges.Text, out decimal extra);

            decimal totalWithTax = Math.Round((room + extra) * 1.12m, 2);
            decimal paid = _paymentRepo.GetTotalPaid(resId);
            decimal due = Math.Max(0, totalWithTax - paid);
            txtTotalDue.Text = due.ToString("F2");
        }

        private void btnCheckOut_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReservationId.Text) && dgvCheckedIn.CurrentRow != null && dgvCheckedIn.CurrentRow.Index >= 0)
                dgvCheckedIn_CellClick(sender, new DataGridViewCellEventArgs(0, dgvCheckedIn.CurrentRow.Index));

            if (!int.TryParse(txtReservationId.Text, out int resId))
            {
                MessageBox.Show("Select a checked-in guest from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = _checkedInReservations.FirstOrDefault(r => r.ReservationID == resId);
            if (res == null) return;

            decimal.TryParse(txtTotalDue.Text, out decimal balanceDue);
            if (balanceDue > 0)
            {
                var settle = MessageBox.Show(
                    $"Guest still has an unpaid balance of ₱{balanceDue:N2}.\nRecord Cash payment now and complete check-out?",
                    "Settle Balance & Check Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (settle != DialogResult.Yes) return;
                _paymentRepo.AddPayment(resId, balanceDue, "Cash");
            }

            // 1. Update Reservation Status to CheckedOut
            res.Status = ReservationStatus.CheckedOut;
            _resRepo.Update(res);

            // 2. Update Room Status back to Available (or Maintenance if flagged)
            var room = _allRooms.FirstOrDefault(r => r.RoomId == res.RoomID);
            if (room != null)
            {
                string condition = cmbRoomCondition.SelectedItem?.ToString() ?? "";
                room.Status = condition.StartsWith("Maintenance") ? RoomStatus.Maintenance : RoomStatus.Available;
                _roomRepo.UpdateRoom(room);
            }

            MessageBox.Show(
                $"Guest {res.GuestName} has checked out of Room {res.RoomNumber}!\nRoom status is now {room?.Status}.",
                "Check-Out Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            LoadCheckedInGuests();
        }

        private void ClearFields()
        {
            txtReservationId.Clear();
            txtGuestName.Clear();
            txtRoomNumber.Clear();
            txtCheckInDate.Clear();
            txtRoomCharges.Clear();
            txtExtraCharges.Clear();
            txtTotalDue.Clear();
        }

        // Designer event hooks (if wired)
        private void CheckOut_Load(object? sender, EventArgs e) => LoadCheckedInGuests();
        private void btnBack_Click(object? sender, EventArgs e) => this.Close();
        private void btnClear_Click(object? sender, EventArgs e) => ClearFields();
        private void btnBilling_Click(object? sender, EventArgs e)
        {
            new Billing().ShowDialog();
            LoadCheckedInGuests();
        }
        private void txtSearch_TextChanged(object? sender, EventArgs e) => RefreshGrid();
        private void dgvCheckedIn_CellContentClick(object? sender, DataGridViewCellEventArgs e) => dgvCheckedIn_CellClick(sender, e);
    }
}
