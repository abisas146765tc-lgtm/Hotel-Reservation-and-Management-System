using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Configuration;
using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System
{
    public partial class NewReservation : Form
    {
        // Peso sign written as an escape so a file-encoding problem can never turn it into "?"
        private const string Peso = "\u20B1";

        private readonly RoomRepository _roomRepo = new();
        private readonly GuestRepository _guestRepo = new();
        private readonly ReservationRepository _resRepo = new();
        private readonly IRateRepository _rateRepo = RepositoryFactory.CreateRateRepository();
        private List<Room> _allRooms = new();
        private bool _loading; // stops the date/combo events from firing while we set values in code

        public NewReservation()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            cmbRoomType.SelectedIndexChanged += (s, e) => { if (!_loading) FilterRoomsByType(); };
            cmbFilterRoomType.SelectedIndexChanged += (s, e) => { if (!_loading) RefreshGrid(); };

            // The list of rooms now depends on the chosen dates, so it refreshes when the dates change.
            dtpCheckIn.ValueChanged += (s, e) => OnDatesChanged();
            dtpCheckOut.ValueChanged += (s, e) => OnDatesChanged();

            LoadRoomsAndTypes();
        }

        private void LoadRoomsAndTypes()
        {
            _loading = true;
            try
            {
                // No bookings in the past, and check-out is always at least one day after check-in.
                dtpCheckIn.MinDate = DateTime.Today;
                dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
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
                    cmbRoomType.SelectedIndex = 0;
            }
            finally
            {
                _loading = false;
            }

            FilterRoomsByType();
            RefreshGrid();
        }

        private void NewReservation_Load(object sender, EventArgs e) { /* already loaded in the constructor */ }

        private void OnDatesChanged()
        {
            if (_loading) return;

            _loading = true;
            try
            {
                if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
                    dtpCheckOut.Value = dtpCheckIn.Value.Date.AddDays(1);
            }
            finally
            {
                _loading = false;
            }

            FilterRoomsByType();
            RefreshGrid();
        }

        // Rooms that can actually be booked for the chosen dates:
        // not in maintenance and with no overlapping booking. (A room that is occupied TODAY
        // can still be booked for a later date once the current guest leaves.)
        private List<Room> GetBookableRooms()
        {
            var busy = _resRepo.GetUnavailableRoomIds(dtpCheckIn.Value.Date, dtpCheckOut.Value.Date);
            return _allRooms
                .Where(r => r.Status != RoomStatus.Maintenance && !busy.Contains(r.RoomId))
                .ToList();
        }

        private void FilterRoomsByType()
        {
            string? selectedType = cmbRoomType.SelectedItem?.ToString();
            string? previous = cmbRoomNumber.SelectedItem?.ToString();
            cmbRoomNumber.Items.Clear();
            if (string.IsNullOrEmpty(selectedType)) return;

            foreach (var room in GetBookableRooms().Where(r => r.RoomType == selectedType))
                cmbRoomNumber.Items.Add(room.RoomNumber);

            if (previous != null && cmbRoomNumber.Items.Contains(previous))
                cmbRoomNumber.SelectedItem = previous;
            else if (cmbRoomNumber.Items.Count > 0)
                cmbRoomNumber.SelectedIndex = 0;
        }

        private RatePlan? FindActivePlan(List<RatePlan> plans, string roomType, DateTime date)
        {
            DateTime target = date.Date;
            return plans
                .Where(p => p.Status == RateStatus.Active &&
                            string.Equals(p.RoomType, roomType, StringComparison.OrdinalIgnoreCase) &&
                            target >= p.EffectiveFrom.Date &&
                            target <= p.EffectiveTo.Date)
                .OrderBy(p => string.Equals(p.Season, "Regular", StringComparison.OrdinalIgnoreCase) ? 1 : 0)
                .ThenByDescending(p => p.RateId)
                .FirstOrDefault();
        }

        private void RefreshGrid()
        {
            dgvRooms.Rows.Clear();
            string search = txtSearch.Text.Trim();
            if (search.StartsWith("Search available", StringComparison.OrdinalIgnoreCase)) search = "";

            string filterType = cmbFilterRoomType.SelectedItem?.ToString() ?? "All Types";

            var plans = _rateRepo.GetRatePlans();
            DateTime checkIn = dtpCheckIn.Value.Date;

            var filtered = GetBookableRooms().Where(r =>
                (filterType == "All Types" || r.RoomType == filterType) &&
                (string.IsNullOrEmpty(search) ||
                 r.RoomNumber.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                 r.RoomType.Contains(search, StringComparison.OrdinalIgnoreCase)));

            foreach (var room in filtered)
            {
                var plan = FindActivePlan(plans, room.RoomType, checkIn);
                string rateDisplay = plan != null
                    ? $"{Peso}{RateRepository.GetNightlyRate(plan, checkIn):N2}"
                    : "No Rate Plan";

                dgvRooms.Rows.Add(
                    room.RoomNumber,
                    room.RoomType,
                    room.MaxOccupancy,
                    rateDisplay,
                    "Available",
                    room.Description ?? "");
            }
        }

        // Placeholder text such as "e.g. Juan Dela Cruz" counts as empty.
        private static string Clean(string text)
        {
            string t = text.Trim();
            return t.StartsWith("e.g.", StringComparison.OrdinalIgnoreCase) ? "" : t;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string guestName = Clean(txtGuestName.Text);
            string contact = Clean(txtContact.Text);
            string email = Clean(txtEmail.Text);
            string? roomNum = cmbRoomNumber.SelectedItem?.ToString();

            if (guestName == "")
            {
                MessageBox.Show("Please enter the guest's full name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (contact.Count(char.IsDigit) < 7)
            {
                MessageBox.Show("Please enter a valid contact number (at least 7 digits).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (email != "" && !email.Contains('@'))
            {
                MessageBox.Show("Please enter a valid email address, or leave it blank.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(roomNum))
            {
                MessageBox.Show("Please select an available room number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpCheckIn.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Check-in date cannot be in the past.", "Invalid Dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                MessageBox.Show("Check-out date must be after check-in date.", "Invalid Dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var room = _allRooms.FirstOrDefault(r => r.RoomNumber == roomNum);
            if (room == null) return;

            if (room.Status == RoomStatus.Maintenance)
            {
                MessageBox.Show($"Room {room.RoomNumber} is under maintenance and cannot be booked.", "Room Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((int)nudGuests.Value > room.MaxOccupancy)
            {
                MessageBox.Show($"Room {room.RoomNumber} allows a maximum of {room.MaxOccupancy} guest(s).", "Capacity Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Look up active rate plan(s) for the entire stay before saving or creating a guest record.
            decimal? calculatedTotal = _rateRepo.CalculateStayTotal(room.RoomType, dtpCheckIn.Value.Date, dtpCheckOut.Value.Date);
            if (calculatedTotal == null)
            {
                MessageBox.Show(
                    $"No active rate plan is configured for \"{room.RoomType}\" covering {dtpCheckIn.Value:MMM dd, yyyy} to {dtpCheckOut.Value:MMM dd, yyyy}.\n\nPlease configure a rate plan in Rate Management first.",
                    "Missing Rate Plan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Final check right before saving (another receptionist may have booked it a moment ago).
            if (!_resRepo.IsRoomAvailable(room.RoomId, dtpCheckIn.Value, dtpCheckOut.Value))
            {
                MessageBox.Show($"Room {room.RoomNumber} is already booked for those dates.", "Double-Booking Blocked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FilterRoomsByType();
                RefreshGrid();
                return;
            }

            try
            {
                // Same person = same name AND same phone. Matching on name alone merged different guests.
                var existingGuest = _guestRepo.GetAllGuests().FirstOrDefault(g =>
                    g.Name.Equals(guestName, StringComparison.OrdinalIgnoreCase) &&
                    g.Phone.Trim() == contact);

                int guestId;
                if (existingGuest != null)
                {
                    guestId = existingGuest.GuestId;
                }
                else
                {
                    // AddAndReturnId: see Patch_Notes.md (paste into GuestRepository first).
                    guestId = _guestRepo.AddAndReturnId(new Guest
                    {
                        Name = guestName,
                        Email = email,
                        Phone = contact,
                        IdNumber = "WALK-IN",
                        Classification = GuestClassification.Regular
                    });
                }

                int nights = Math.Max((dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days, 1);
                decimal total = calculatedTotal.Value;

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
                    $"Reservation confirmed for {guestName}!\nRoom: {room.RoomNumber} ({room.RoomType})\nNights: {nights} | Total: {Peso}{total:N2}",
                    "Reservation Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the reservation.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnClear_Click(sender, e);
            FilterRoomsByType();
            RefreshGrid();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtGuestName.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtNotes.Clear();

            _loading = true;
            try
            {
                dtpCheckIn.Value = DateTime.Today;
                dtpCheckOut.Value = DateTime.Today.AddDays(1);
                nudGuests.Value = 1;
            }
            finally
            {
                _loading = false;
            }

            FilterRoomsByType();
            RefreshGrid();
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