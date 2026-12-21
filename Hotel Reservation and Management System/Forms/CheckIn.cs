using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System
{
    public partial class CheckIn : Form
    {
        // Peso sign written as an escape so a file-encoding problem can never turn it into "?"
        private const string Peso = "\u20B1";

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

            // "-=" first so the handler can never end up attached twice if the Designer also wires it.
            dgvArrivals.CellClick -= dgvArrivals_CellClick;
            dgvArrivals.CellClick += dgvArrivals_CellClick;
            btnCheckIn.Click -= btnCheckIn_Click;
            btnCheckIn.Click += btnCheckIn_Click;

            // NOTE: the old SelectionChanged handler was removed. DataGridView auto-selects the first row
            // every time the grid is refilled, which silently loaded ANOTHER guest into the form
            // right after a successful check-in.

            btnClear.Click += (s, e) => ClearFields();
            btnBack.Click += (s, e) => this.Close();

            LoadInitialData();
        }

        private void LoadInitialData()
        {
            txtReservationId.ReadOnly = true;
            txtGuestName.ReadOnly = true;
            dtpCheckInDate.Value = DateTime.Today;
            dtpCheckInDate.Enabled = false; // check-in always happens "now"; the date is not stored separately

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
                .OrderBy(r => r.CheckInDate)
                .ToList();

            cmbRoomNumber.Items.Clear();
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

            // Nothing is selected until the receptionist clicks a row on purpose.
            dgvArrivals.ClearSelection();
            dgvArrivals.CurrentCell = null;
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
            PopulateRoomChoices(res);

            if (guest != null && guest.IdNumber != "WALK-IN")
                txtIdNumber.Text = guest.IdNumber;
            else
                txtIdNumber.Clear();

            dtpCheckInDate.Value = DateTime.Today;
        }

        // The reserved room, plus any other room of the SAME type that is free right now
        // and has no booking during this stay (so staff can move a guest if their room is not ready).
        private void PopulateRoomChoices(Reservation res)
        {
            var busy = _resRepo.GetUnavailableRoomIds(res.CheckInDate, res.CheckOutDate);

            cmbRoomNumber.Items.Clear();
            foreach (var rm in _allRooms.Where(r =>
                         r.RoomId == res.RoomID ||
                         (r.RoomType == res.RoomType &&
                          r.Status == RoomStatus.Available &&
                          !busy.Contains(r.RoomId))))
            {
                cmbRoomNumber.Items.Add(rm.RoomNumber);
            }

            cmbRoomNumber.SelectedItem = res.RoomNumber;
        }

        private static bool TryParseMoney(string? text, out decimal value)
        {
            value = 0;
            string t = (text ?? "").Replace("\u20B1", "").Replace(",", "").Trim();
            if (t.Length == 0 || t.StartsWith("e.g.", StringComparison.OrdinalIgnoreCase)) return true; // blank = no deposit
            return decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private void btnCheckIn_Click(object? sender, EventArgs e)
        {
            // No more "grab whatever row is current" fallback: that is how the wrong guest got checked in.
            if (!int.TryParse(txtReservationId.Text, out int resId))
            {
                MessageBox.Show("Please select a guest arrival from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idNumber = txtIdNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(idNumber) || idNumber.StartsWith("e.g.", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Please enter the guest's valid ID number before check-in.", "ID Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = _confirmedReservations.FirstOrDefault(r => r.ReservationID == resId);
            if (res == null)
            {
                MessageBox.Show("That reservation is no longer waiting for check-in. The list will be refreshed.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadArrivals();
                return;
            }

            if (res.CheckOutDate.Date < DateTime.Today)
            {
                MessageBox.Show("The stay period of this reservation has already ended, so it cannot be checked in.", "Expired Reservation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Which room? (reserved room unless staff picked another from the list)
            string? roomNum = cmbRoomNumber.SelectedItem?.ToString();
            var room = _allRooms.FirstOrDefault(r => r.RoomNumber == roomNum);
            if (room == null)
            {
                MessageBox.Show("Please select the room for this guest.", "Room Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (room.Status != RoomStatus.Available)
            {
                MessageBox.Show(
                    $"Room {room.RoomNumber} is currently {room.Status} and cannot be used for check-in.\nChoose another available room of the same type.",
                    "Room Not Ready", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (room.RoomId != res.RoomID &&
                !_resRepo.IsRoomAvailable(room.RoomId, res.CheckInDate, res.CheckOutDate))
            {
                MessageBox.Show($"Room {room.RoomNumber} already has another booking during this stay.", "Room Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Early arrival: only allowed if nobody else has the room between today and the booked date.
            if (res.CheckInDate.Date > DateTime.Today)
            {
                if (!_resRepo.IsRoomAvailable(room.RoomId, DateTime.Today, res.CheckInDate))
                {
                    MessageBox.Show(
                        $"This reservation starts on {res.CheckInDate:MMM dd, yyyy}, and Room {room.RoomNumber} is booked by someone else before then, so early check-in is not possible.",
                        "Early Check-In Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var early = MessageBox.Show(
                    $"This reservation starts on {res.CheckInDate:MMM dd, yyyy}. Check the guest in early?",
                    "Early Check-In", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (early != DialogResult.Yes) return;
            }

            if (!TryParseMoney(txtDeposit.Text, out decimal deposit) || deposit < 0)
            {
                MessageBox.Show("Please enter a valid deposit amount, or leave it blank.", "Invalid Deposit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // One transaction: reservation -> CheckedIn, room -> Occupied, deposit saved as a payment.
            try
            {
                _resRepo.CheckIn(resId, room.RoomId, deposit);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Check-In Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearFields();
                LoadArrivals();
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Check-in failed. Nothing was changed.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Save the verified ID to the guest profile (after the stay is safely checked in).
            try
            {
                var guest = _allGuests.FirstOrDefault(g => g.GuestId == res.GuestID);
                if (guest != null)
                {
                    guest.IdNumber = idNumber;
                    _guestRepo.Update(guest);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("The guest was checked in, but the ID number could not be saved to the guest profile.\n\n" + ex.Message,
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            string depositLine = deposit > 0 ? $"\nDeposit recorded: {Peso}{deposit:N2}" : "";
            MessageBox.Show(
                $"Guest {res.GuestName} has been checked into Room {room.RoomNumber}!\nRoom status is now Occupied.{depositLine}",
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
            cmbRoomNumber.Items.Clear();
            cmbRoomNumber.SelectedIndex = -1;
            dtpCheckInDate.Value = DateTime.Today;
        }

        // Designer event hooks (kept so the Designer file still compiles)
        private void CheckIn_Load(object? sender, EventArgs e) => LoadArrivals();
        private void btnBack_Click(object? sender, EventArgs e) => this.Close();
        private void btnClear_Click(object? sender, EventArgs e) => ClearFields();
        private void txtSearch_TextChanged(object? sender, EventArgs e) => RefreshGrid();
        private void dgvArrivals_CellContentClick(object? sender, DataGridViewCellEventArgs e) => dgvArrivals_CellClick(sender, e);
    }
}