using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System
{
    public partial class CheckIn : Form
    {
        private readonly ReservationRepository _resRepo = new();
        private readonly GuestRepository _guestRepo = new();
        private readonly RoomRepository _roomRepo = new();
        private List<Reservation> _confirmedReservations = new();
        private List<Guest> _allGuests = new();
        private List<Room> _allRooms = new();

        public CheckIn()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            txtSearch.TextChanged += (s, e) => RefreshGrid();
            dgvArrivals.CellClick += dgvArrivals_CellClick;
            dgvArrivals.SelectionChanged += (s, e) =>
            {
                if (dgvArrivals.CurrentRow != null && dgvArrivals.CurrentRow.Index >= 0)
                    dgvArrivals_CellClick(s, new DataGridViewCellEventArgs(0, dgvArrivals.CurrentRow.Index));
            };
            btnCheckIn.Click += btnCheckIn_Click;
            btnClear.Click += (s, e) => ClearFields();
            btnBack.Click += (s, e) => this.Close();

            LoadInitialData();
        }

        private void LoadInitialData()
        {
            txtReservationId.ReadOnly = true;
            txtGuestName.ReadOnly = true;
            dtpCheckInDate.Value = DateTime.Today;

            if (cmbIdType.Items.Count == 0)
            {
                cmbIdType.Items.AddRange(new object[]
                {
                    "Passport", "Driver's License", "National ID", "SSS / UMID", "Voter's ID", "Company ID"
                });
            }
            if (cmbIdType.Items.Count > 0) cmbIdType.SelectedIndex = 0;

            LoadArrivals();
        }

        private void LoadArrivals()
        {
            _allGuests = _guestRepo.GetAllGuests();
            _allRooms = _roomRepo.GetAllRooms();
            _confirmedReservations = _resRepo.GetAllReservation()
                .Where(r => r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Pending)
                .ToList();

            cmbRoomNumber.Items.Clear();
            foreach (var rm in _allRooms.Where(r => r.Status == RoomStatus.Available))
                cmbRoomNumber.Items.Add(rm.RoomNumber);

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvArrivals.Rows.Clear();
            string keyword = txtSearch.Text.Trim();
            if (keyword.StartsWith("Search", StringComparison.OrdinalIgnoreCase)) keyword = "";

            var filtered = _confirmedReservations.Where(r =>
                string.IsNullOrEmpty(keyword) ||
                r.ReservationID.ToString().Contains(keyword) ||
                r.GuestName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                r.RoomNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            foreach (var res in filtered)
            {
                var guest = _allGuests.FirstOrDefault(g => g.GuestId == res.GuestID);
                int nights = Math.Max((res.CheckOutDate.Date - res.CheckInDate.Date).Days, 1);

                dgvArrivals.Rows.Add(
                    res.ReservationID,
                    res.GuestName,
                    guest?.Phone ?? "",
                    res.RoomNumber,
                    res.RoomType,
                    res.CheckInDate.ToString("MMM dd, yyyy"),
                    nights,
                    res.Status.ToString());
            }
        }

        private void dgvArrivals_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!int.TryParse(dgvArrivals.Rows[e.RowIndex].Cells[0].Value?.ToString(), out int id)) return;

            var res = _confirmedReservations.FirstOrDefault(r => r.ReservationID == id);
            if (res == null) return;

            var guest = _allGuests.FirstOrDefault(g => g.GuestId == res.GuestID);

            txtReservationId.Text = res.ReservationID.ToString();
            txtGuestName.Text = res.GuestName;
            if (!cmbRoomNumber.Items.Contains(res.RoomNumber))
                cmbRoomNumber.Items.Add(res.RoomNumber);
            cmbRoomNumber.SelectedItem = res.RoomNumber;

            if (guest != null && guest.IdNumber != "WALK-IN")
                txtIdNumber.Text = guest.IdNumber;
            else
                txtIdNumber.Clear();

            dtpCheckInDate.Value = DateTime.Today;
        }

        private void btnCheckIn_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReservationId.Text) && dgvArrivals.CurrentRow != null && dgvArrivals.CurrentRow.Index >= 0)
                dgvArrivals_CellClick(sender, new DataGridViewCellEventArgs(0, dgvArrivals.CurrentRow.Index));

            if (!int.TryParse(txtReservationId.Text, out int resId))
            {
                MessageBox.Show("Please select a guest arrival from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIdNumber.Text) || txtIdNumber.Text.StartsWith("e.g."))
            {
                MessageBox.Show("Please enter the guest's valid ID number before check-in.", "ID Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = _confirmedReservations.FirstOrDefault(r => r.ReservationID == resId);
            if (res == null) return;

            // 1. Save verified ID number to Guest profile
            var guest = _allGuests.FirstOrDefault(g => g.GuestId == res.GuestID);
            if (guest != null)
            {
                guest.IdNumber = txtIdNumber.Text.Trim();
                _guestRepo.Update(guest);
            }

            // 2. Update Reservation Status to CheckedIn
            res.Status = ReservationStatus.CheckedIn;
            _resRepo.Update(res);

            // 3. Update Room Status to Occupied
            var room = _allRooms.FirstOrDefault(r => r.RoomId == res.RoomID);
            if (room != null)
            {
                room.Status = RoomStatus.Occupied;
                _roomRepo.UpdateRoom(room);
            }

            MessageBox.Show(
                $"Guest {res.GuestName} has been checked into Room {res.RoomNumber}!\nRoom status is now Occupied.",
                "Check-In Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            LoadArrivals();
        }

        private void ClearFields()
        {
            txtReservationId.Clear();
            txtGuestName.Clear();
            txtIdNumber.Clear();
            txtDeposit.Clear();
            txtNotes.Clear();
            cmbRoomNumber.SelectedIndex = -1;
            dtpCheckInDate.Value = DateTime.Today;
        }

        // Designer event hooks (in case wired in CheckIn.Designer.cs)
        private void CheckIn_Load(object? sender, EventArgs e) => LoadArrivals();
        private void btnBack_Click(object? sender, EventArgs e) => this.Close();
        private void btnClear_Click(object? sender, EventArgs e) => ClearFields();
        private void txtSearch_TextChanged(object? sender, EventArgs e) => RefreshGrid();
        private void dgvArrivals_CellContentClick(object? sender, DataGridViewCellEventArgs e) => dgvArrivals_CellClick(sender, e);
    }
}
