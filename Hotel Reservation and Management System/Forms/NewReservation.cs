using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Configuration;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System
{
    public partial class NewReservation : Form
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IGuestRepository _guestRepository;
        private List<Room> _availableRooms = new();
        private bool _isResetting = false;

        public NewReservation()
        {
            InitializeComponent();
            ConfigureRoomGrid();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            _reservationRepository = RepositoryFactory.CreateReservationRepository();
            _roomRepository = RepositoryFactory.CreateRoomRepository();
            _guestRepository = RepositoryFactory.CreateGuestRepository();

            cmbRoomType.SelectedIndexChanged += cmbRoomType_SelectedIndexChanged;
            cmbFilterRoomType.SelectedIndexChanged += cmbFilterRoomType_SelectedIndexChanged;
            dtpCheckIn.ValueChanged += Dates_ValueChanged;
            dtpCheckOut.ValueChanged += Dates_ValueChanged;
            dgvRooms.CellFormatting += dgvRooms_CellFormatting;
        }

        private void NewReservation_Load(object sender, EventArgs e)
        {
            ClearForm();
            LoadAvailableRooms();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string guestName = txtGuestName.Text.Trim();
            string contact = txtContact.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(guestName) || string.IsNullOrWhiteSpace(contact) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please fill in Guest Full Name, Contact Number, and Email Address.");
                return;
            }

            if (cmbRoomNumber.SelectedItem is not Room selectedRoom)
            {
                MessageBox.Show("Please select an available Room Number.");
                return;
            }

            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;

            if (checkOut <= checkIn)
            {
                MessageBox.Show("Check-Out Date must be after Check-In Date.");
                return;
            }

            int guestCount = (int)nudGuests.Value;
            if (guestCount > selectedRoom.MaxOccupancy)
            {
                MessageBox.Show($"Room {selectedRoom.RoomNumber} allows a maximum of {selectedRoom.MaxOccupancy} guest(s).");
                return;
            }

            try
            {
                Guest guest = FindOrCreateGuest(guestName, contact, email);

                Reservation reservation = new Reservation
                {
                    GuestID = guest.GuestId,
                    RoomID = selectedRoom.RoomId,
                    CheckInDate = checkIn,
                    CheckOutDate = checkOut,
                    NumberOfGuests = guestCount,
                    Status = ReservationStatus.Confirmed
                };

                _reservationRepository.Add(reservation);
                MessageBox.Show("Reservation booked successfully!");

                ClearForm();
                LoadAvailableRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not create reservation. {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadAvailableRooms();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvRooms.Rows[e.RowIndex].DataBoundItem is Room room)
            {
                _isResetting = true;
                cmbRoomType.SelectedItem = room.RoomType;
                _isResetting = false;

                PopulateRoomNumbers(room.RoomType);
                cmbRoomNumber.SelectedValue = room.RoomId;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyGridFilter();
        }

        private void cmbFilterRoomType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isResetting) return;
            ApplyGridFilter();
        }

        private void cmbRoomType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isResetting) return;
            string? selectedType = cmbRoomType.SelectedItem?.ToString();
            PopulateRoomNumbers(selectedType);
        }

        private void Dates_ValueChanged(object? sender, EventArgs e)
        {
            if (_isResetting) return;
            LoadAvailableRooms();
        }

        private void dgvRooms_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRooms.Columns[e.ColumnIndex].Name == "colRate" && e.Value == null)
            {
                e.Value = "—";
                e.FormattingApplied = true;
            }
        }

        private void ConfigureRoomGrid()
        {
            dgvRooms.AutoGenerateColumns = false;

            colRoomNumber.DataPropertyName = nameof(Room.RoomNumber);
            colRoomType.DataPropertyName = nameof(Room.RoomType);
            colCapacity.DataPropertyName = nameof(Room.MaxOccupancy);
            colStatus.DataPropertyName = nameof(Room.Status);
            colNotes.DataPropertyName = nameof(Room.Description);
        }

        private void LoadAvailableRooms()
        {
            try
            {
                DateTime checkIn = dtpCheckIn.Value.Date;
                DateTime checkOut = dtpCheckOut.Value.Date;
                if (checkOut <= checkIn)
                {
                    checkOut = checkIn.AddDays(1);
                }

                _availableRooms = _roomRepository.GetAvailableRooms(checkIn, checkOut);
                ApplyGridFilter();
                PopulateRoomNumbers(cmbRoomType.SelectedItem?.ToString());
            }
            catch
            {
                _availableRooms = new List<Room>();
                dgvRooms.DataSource = null;
            }
        }

        private void ApplyGridFilter()
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            string typeFilter = cmbFilterRoomType.SelectedItem?.ToString() ?? "All Types";

            IEnumerable<Room> filtered = _availableRooms;

            if (typeFilter != "All Types")
            {
                filtered = filtered.Where(r => string.Equals(r.RoomType, typeFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                filtered = filtered.Where(r =>
                    r.RoomNumber.ToLower().Contains(keyword) ||
                    r.RoomType.ToLower().Contains(keyword) ||
                    (r.Description ?? "").ToLower().Contains(keyword));
            }

            dgvRooms.DataSource = filtered.ToList();
        }

        private void PopulateRoomNumbers(string? roomType)
        {
            IEnumerable<Room> rooms = _availableRooms;
            if (!string.IsNullOrWhiteSpace(roomType))
            {
                rooms = rooms.Where(r => string.Equals(r.RoomType, roomType, StringComparison.OrdinalIgnoreCase));
            }

            var roomList = rooms.ToList();
            cmbRoomNumber.DataSource = null;
            cmbRoomNumber.DisplayMember = nameof(Room.RoomNumber);
            cmbRoomNumber.ValueMember = nameof(Room.RoomId);
            cmbRoomNumber.DataSource = roomList;
            cmbRoomNumber.SelectedIndex = -1;
        }

        private Guest FindOrCreateGuest(string name, string phone, string email)
        {
            var existingGuests = _guestRepository.GetAllGuests();
            var match = existingGuests.FirstOrDefault(g =>
                string.Equals(g.Email, email, StringComparison.OrdinalIgnoreCase) ||
                (string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase) &&
                 string.Equals(g.Phone, phone, StringComparison.OrdinalIgnoreCase)));

            if (match != null)
            {
                return match;
            }

            Guest newGuest = new Guest
            {
                Name = name,
                Phone = phone,
                Email = email,
                IdNumber = "N/A",
                Classification = GuestClassification.WalkIn
            };

            _guestRepository.Add(newGuest);

            var updatedGuests = _guestRepository.GetAllGuests();
            var created = updatedGuests.LastOrDefault(g =>
                string.Equals(g.Email, email, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase));

            if (created == null)
            {
                throw new Exception("Guest record could not be retrieved after saving.");
            }

            return created;
        }

        private void ClearForm()
        {
            _isResetting = true;
            txtGuestName.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            cmbRoomType.SelectedIndex = -1;
            cmbRoomNumber.DataSource = null;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            nudGuests.Value = 1;
            txtNotes.Clear();
            txtSearch.Clear();
            if (cmbFilterRoomType.Items.Count > 0)
            {
                cmbFilterRoomType.SelectedIndex = 0;
            }
            _isResetting = false;
            dgvRooms.ClearSelection();
        }
    }
}
