using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Models;
using Microsoft.Data.SqlClient;

namespace Hotel_Reservation_and_Management_System
{
    public partial class NewReservation : Form
    {
        private readonly RoomRepository _roomRepo = new();
        private readonly GuestRepository _guestRepo = new();
        private readonly ReservationRepository _resRepo = new();
        private List<Room> _allRooms = new();

        public NewReservation()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            cmbRoomType.SelectedIndexChanged += (s, e) => FilterRoomsByType();
            cmbFilterRoomType.SelectedIndexChanged += (s, e) => RefreshGrid();
            LoadRoomsAndTypes();
        }

        private void LoadRoomsAndTypes()
        {
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            nudGuests.Minimum = 1;
            nudGuests.Value = 1;

            _allRooms = _roomRepo.GetAllRooms();
            var types = _allRooms.Select(r => r.RoomType).Distinct().OrderBy(t => t).ToList();

            cmbRoomType.Items.Clear();
            cmbFilterRoomType.Items.Clear();
            cmbFilterRoomType.Items.Add("All Types");

            foreach (var t in types)
            {
                cmbRoomType.Items.Add(t);
                cmbFilterRoomType.Items.Add(t);
            }

            cmbFilterRoomType.SelectedIndex = 0;
            if (cmbRoomType.Items.Count > 0)
            {
                cmbRoomType.SelectedIndex = 0;
                FilterRoomsByType();
            }
            RefreshGrid();
        }

        private void NewReservation_Load(object sender, EventArgs e) => LoadRoomsAndTypes();

        private void FilterRoomsByType()
        {
            string? selectedType = cmbRoomType.SelectedItem?.ToString();
            cmbRoomNumber.Items.Clear();
            if (string.IsNullOrEmpty(selectedType)) return;

            var matching = _allRooms
                .Where(r => r.RoomType == selectedType && r.Status == RoomStatus.Available)
                .Select(r => r.RoomNumber)
                .ToList();

            foreach (var num in matching) cmbRoomNumber.Items.Add(num);
            if (cmbRoomNumber.Items.Count > 0) cmbRoomNumber.SelectedIndex = 0;
        }

        private decimal GetRoomRate(int roomId)
        {
            using var conn = Database.GetConnection();
            using var cmd = new SqlCommand("SELECT RatePerNight FROM Rooms WHERE RoomId = @id", conn);
            cmd.Parameters.AddWithValue("@id", roomId);
            conn.Open();
            var result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 1500m;
        }

        private void RefreshGrid()
        {
            dgvRooms.Rows.Clear();
            string search = txtSearch.Text.Trim();
            if (search.StartsWith("Search available", StringComparison.OrdinalIgnoreCase)) search = "";

            string filterType = cmbFilterRoomType.SelectedItem?.ToString() ?? "All Types";

            var filtered = _allRooms.Where(r =>
                r.Status == RoomStatus.Available &&
                (filterType == "All Types" || r.RoomType == filterType) &&
                (string.IsNullOrEmpty(search) ||
                 r.RoomNumber.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                 r.RoomType.Contains(search, StringComparison.OrdinalIgnoreCase)));

            foreach (var room in filtered)
            {
                decimal rate = GetRoomRate(room.RoomId);
                dgvRooms.Rows.Add(
                    room.RoomNumber,
                    room.RoomType,
                    room.MaxOccupancy,
                    $"₱{rate:N2}",
                    room.Status.ToString(),
                    room.Description ?? "");
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string guestName = txtGuestName.Text.Trim();
            string contact = txtContact.Text.Trim();
            string email = txtEmail.Text.Trim();
            string? roomNum = cmbRoomNumber.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(guestName) || guestName.StartsWith("e.g."))
            {
                MessageBox.Show("Please enter the guest's full name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(roomNum))
            {
                MessageBox.Show("Please select an available room number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                MessageBox.Show("Check-out date must be after check-in date.", "Invalid Dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var room = _allRooms.FirstOrDefault(r => r.RoomNumber == roomNum);
            if (room == null) return;

            if ((int)nudGuests.Value > room.MaxOccupancy)
            {
                MessageBox.Show($"Room {room.RoomNumber} allows a maximum of {room.MaxOccupancy} guest(s).", "Capacity Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_resRepo.IsRoomAvailable(room.RoomId, dtpCheckIn.Value, dtpCheckOut.Value))
            {
                MessageBox.Show($"Room {room.RoomNumber} is already booked for those dates.", "Double-Booking Blocked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var existingGuest = _guestRepo.GetAllGuests()
                .FirstOrDefault(g => g.Name.Equals(guestName, StringComparison.OrdinalIgnoreCase));

            int guestId;
            if (existingGuest != null)
            {
                guestId = existingGuest.GuestId;
            }
            else
            {
                _guestRepo.Add(new Guest
                {
                    Name = guestName,
                    Email = email.StartsWith("e.g.") ? "" : email,
                    Phone = contact.StartsWith("e.g.") ? "" : contact,
                    IdNumber = "WALK-IN",
                    Classification = GuestClassification.Regular
                });
                guestId = _guestRepo.GetAllGuests().Max(g => g.GuestId);
            }

            int nights = Math.Max((dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days, 1);
            decimal total = GetRoomRate(room.RoomId) * nights;

            _resRepo.Add(new Reservation
            {
                GuestID = guestId,
                RoomID = room.RoomId,
                CheckInDate = dtpCheckIn.Value.Date,
                CheckOutDate = dtpCheckOut.Value.Date,
                NumberOfGuests = (int)nudGuests.Value,
                TotalAmount = total,
                Status = ReservationStatus.Confirmed
            });

            MessageBox.Show(
                $"Reservation confirmed for {guestName}!\nRoom: {room.RoomNumber} ({room.RoomType})\nNights: {nights} | Total: ₱{total:N2}",
                "Reservation Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnClear_Click(sender, e);
            RefreshGrid();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtGuestName.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtNotes.Clear();
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            nudGuests.Value = 1;
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string? type = dgvRooms.Rows[e.RowIndex].Cells[1].Value?.ToString();
            string? num = dgvRooms.Rows[e.RowIndex].Cells[0].Value?.ToString();
            if (!string.IsNullOrEmpty(type)) cmbRoomType.SelectedItem = type;
            if (!string.IsNullOrEmpty(num)) cmbRoomNumber.SelectedItem = num;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => RefreshGrid();
        private void dgvRooms_CellContentClick(object sender, DataGridViewCellEventArgs e) => dgvRooms_CellClick(sender, e);
    }
}
