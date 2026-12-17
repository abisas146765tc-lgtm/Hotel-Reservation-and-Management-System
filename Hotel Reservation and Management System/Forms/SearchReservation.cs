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
    public partial class SearchReservation : Form
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IRoomRepository _roomRepository;
        private Reservation? _selectedReservation;
        private bool _isResetting = false;

        public SearchReservation()
        {
            InitializeComponent();
            ConfigureReservationGrid();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            _reservationRepository = RepositoryFactory.CreateReservationRepository();
            _roomRepository = RepositoryFactory.CreateRoomRepository();

            cmbFilterStatus.SelectedIndexChanged += cmbFilterStatus_SelectedIndexChanged;
        }

        private void SearchReservation_Load(object sender, EventArgs e)
        {
            if (!cmbStatus.Items.Contains("Pending"))
                cmbStatus.Items.Insert(0, "Pending");
            if (!cmbFilterStatus.Items.Contains("Pending"))
                cmbFilterStatus.Items.Insert(1, "Pending");

            LoadRoomDropdown();
            ClearForm();
            LoadReservations();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedReservation == null)
            {
                MessageBox.Show("Please select a reservation from the list first.");
                return;
            }

            if (cmbRoomNumber.SelectedItem is not Room selectedRoom)
            {
                MessageBox.Show("Please select a valid room.");
                return;
            }

            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;
            if (checkOut <= checkIn)
            {
                MessageBox.Show("Check-Out Date must be after Check-In Date.");
                return;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a reservation status.");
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
                _selectedReservation.RoomID = selectedRoom.RoomId;
                _selectedReservation.CheckInDate = checkIn;
                _selectedReservation.CheckOutDate = checkOut;
                _selectedReservation.NumberOfGuests = guestCount;
                _selectedReservation.Status = ParseStatusText(cmbStatus.SelectedItem.ToString()!);

                _reservationRepository.Update(_selectedReservation);
                MessageBox.Show("Reservation updated successfully!");

                ClearForm();
                LoadReservations();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not update reservation. {ex.Message}");
            }
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (_selectedReservation == null)
            {
                MessageBox.Show("Please select a reservation to cancel.");
                return;
            }

            if (_selectedReservation.Status == ReservationStatus.Cancelled)
            {
                MessageBox.Show("This reservation is already cancelled.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                $"Are you sure you want to cancel Reservation #{_selectedReservation.ReservationID}?",
                "Confirm Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) return;

            try
            {
                _reservationRepository.Cancel(_selectedReservation.ReservationID);
                MessageBox.Show("Reservation cancelled successfully!");

                ClearForm();
                LoadReservations();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not cancel reservation. {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvReservations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvReservations.Rows[e.RowIndex].DataBoundItem is Reservation res)
            {
                _selectedReservation = res;
                txtReservationId.Text = res.ReservationID.ToString();
                txtGuestName.Text = res.GuestName;
                cmbRoomNumber.SelectedValue = res.RoomID;
                dtpCheckIn.Value = res.CheckInDate;
                dtpCheckOut.Value = res.CheckOutDate;
                nudGuests.Value = Math.Clamp(res.NumberOfGuests, 1, (int)nudGuests.Maximum);
                cmbStatus.SelectedItem = FormatStatusForDropdown(res.Status);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_isResetting) return;
            LoadReservations();
        }

        private void cmbFilterStatus_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isResetting) return;
            LoadReservations();
        }

        private void ConfigureReservationGrid()
        {
            dgvReservations.AutoGenerateColumns = false;

            colResId.DataPropertyName = nameof(Reservation.ReservationID);
            colGuestName.DataPropertyName = nameof(Reservation.GuestName);
            colRoomNumber.DataPropertyName = nameof(Reservation.RoomNumber);
            colRoomType.DataPropertyName = nameof(Reservation.RoomType);
            colCheckIn.DataPropertyName = nameof(Reservation.CheckInDate);
            colCheckIn.DefaultCellStyle.Format = "MM/dd/yyyy";
            colCheckOut.DataPropertyName = nameof(Reservation.CheckOutDate);
            colCheckOut.DefaultCellStyle.Format = "MM/dd/yyyy";
            colGuests.DataPropertyName = nameof(Reservation.NumberOfGuests);
            colStatus.DataPropertyName = nameof(Reservation.Status);
        }

        private void LoadRoomDropdown()
        {
            try
            {
                var rooms = _roomRepository.GetAllRooms();
                cmbRoomNumber.DataSource = null;
                cmbRoomNumber.DisplayMember = nameof(Room.RoomNumber);
                cmbRoomNumber.ValueMember = nameof(Room.RoomId);
                cmbRoomNumber.DataSource = rooms;
                cmbRoomNumber.SelectedIndex = -1;
            }
            catch
            {
                cmbRoomNumber.DataSource = null;
            }
        }

        private void LoadReservations()
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                List<Reservation> reservations = string.IsNullOrEmpty(keyword)
                    ? _reservationRepository.GetAllReservation()
                    : _reservationRepository.Search(keyword);

                string statusFilter = cmbFilterStatus.SelectedItem?.ToString() ?? "All Statuses";
                if (statusFilter != "All Statuses")
                {
                    ReservationStatus targetStatus = ParseStatusText(statusFilter);
                    reservations = reservations.Where(r => r.Status == targetStatus).ToList();
                }

                dgvReservations.DataSource = reservations;
            }
            catch
            {
                dgvReservations.DataSource = null;
            }
        }

        private void ClearForm()
        {
            _isResetting = true;
            _selectedReservation = null;
            txtReservationId.Clear();
            txtGuestName.Clear();
            txtGuestName.ReadOnly = true;
            txtGuestName.BackColor = Color.FromArgb(245, 245, 245);
            cmbRoomNumber.SelectedIndex = -1;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            nudGuests.Value = 1;
            cmbStatus.SelectedIndex = -1;
            txtNotes.Clear();
            if (cmbFilterStatus.SelectedIndex < 0 && cmbFilterStatus.Items.Count > 0)
            {
                cmbFilterStatus.SelectedIndex = 0;
            }
            _isResetting = false;
            dgvReservations.ClearSelection();
        }

        private static ReservationStatus ParseStatusText(string text)
        {
            return text switch
            {
                "Checked-In" => ReservationStatus.CheckedIn,
                "Checked-Out" => ReservationStatus.CheckedOut,
                _ => Enum.TryParse<ReservationStatus>(text, true, out var status)
                    ? status
                    : ReservationStatus.Pending
            };
        }

        private static string FormatStatusForDropdown(ReservationStatus status)
        {
            return status switch
            {
                ReservationStatus.CheckedIn => "Checked-In",
                ReservationStatus.CheckedOut => "Checked-Out",
                _ => status.ToString()
            };
        }
    }
}
