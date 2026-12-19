using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System
{
    public partial class SearchReservation : Form
    {
        private readonly ReservationRepository _resRepo = new();
        private readonly RoomRepository _roomRepo = new();
        private List<Reservation> _allReservations = new();
        private List<Room> _allRooms = new();

        public SearchReservation()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            txtSearch.TextChanged += (s, e) => RefreshGrid();
            cmbFilterStatus.SelectedIndexChanged += (s, e) => RefreshGrid();
            dgvReservations.CellClick += dgvReservations_CellClick;

            LoadInitialData();
        }

        private void LoadInitialData()
        {
            txtReservationId.ReadOnly = true;
            _allRooms = _roomRepo.GetAllRooms();

            cmbRoomNumber.Items.Clear();
            foreach (var r in _allRooms)
                cmbRoomNumber.Items.Add(r.RoomNumber);

            cmbStatus.Items.Clear();
            cmbFilterStatus.Items.Clear();
            cmbFilterStatus.Items.Add("All Status");

            foreach (var status in Enum.GetNames(typeof(ReservationStatus)))
            {
                cmbStatus.Items.Add(status);
                cmbFilterStatus.Items.Add(status);
            }

            cmbFilterStatus.SelectedIndex = 0;
            LoadReservations();
        }

        private void LoadReservations()
        {
            _allReservations = _resRepo.GetAllReservation();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvReservations.Rows.Clear();
            string keyword = txtSearch.Text.Trim();
            if (keyword.StartsWith("Search", StringComparison.OrdinalIgnoreCase)) keyword = "";

            string filterStatus = cmbFilterStatus.SelectedItem?.ToString() ?? "All Status";

            var filtered = _allReservations.Where(r =>
                (filterStatus == "All Status" || r.Status.ToString() == filterStatus) &&
                (string.IsNullOrEmpty(keyword) ||
                 r.ReservationID.ToString().Contains(keyword) ||
                 r.GuestName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                 r.RoomNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase)));

            foreach (var res in filtered)
            {
                dgvReservations.Rows.Add(
                    res.ReservationID,
                    res.GuestName,
                    res.RoomNumber,
                    res.RoomType,
                    res.CheckInDate.ToString("MMM dd, yyyy"),
                    res.CheckOutDate.ToString("MMM dd, yyyy"),
                    res.NumberOfGuests,
                    res.Status.ToString());
            }
        }

        private void dgvReservations_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!int.TryParse(dgvReservations.Rows[e.RowIndex].Cells[0].Value?.ToString(), out int id)) return;

            var res = _allReservations.FirstOrDefault(r => r.ReservationID == id);
            if (res == null) return;

            txtReservationId.Text = res.ReservationID.ToString();
            txtGuestName.Text = res.GuestName;
            cmbRoomNumber.SelectedItem = res.RoomNumber;
            dtpCheckIn.Value = res.CheckInDate;
            dtpCheckOut.Value = res.CheckOutDate;
            nudGuests.Value = Math.Max(1, res.NumberOfGuests);
            cmbStatus.SelectedItem = res.Status.ToString();
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtReservationId.Text, out int id))
            {
                MessageBox.Show("Select a reservation from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbStatus.SelectedItem == null) return;
            var newStatus = Enum.Parse<ReservationStatus>(cmbStatus.SelectedItem.ToString()!);

            _resRepo.Update(new Reservation
            {
                ReservationID = id,
                Status = newStatus
            });

            MessageBox.Show($"Reservation #{id} updated to {newStatus}.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadReservations();
        }

        private void btnCancelBooking_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtReservationId.Text, out int id))
            {
                MessageBox.Show("Select a reservation from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Cancel Reservation #{id}?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            _resRepo.Cancel(id);
            MessageBox.Show($"Reservation #{id} has been cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
            LoadReservations();
        }

        private void btnClear_Click(object? sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            txtReservationId.Clear();
            txtGuestName.Clear();
            txtNotes.Clear();
            cmbRoomNumber.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            nudGuests.Value = 1;
        }
        private void btnBack_Click(object? sender, EventArgs e) => this.Close();
        private void dgvReservations_CellContentClick(object? sender, DataGridViewCellEventArgs e) => dgvReservations_CellClick(sender, e);
        private void txtSearch_TextChanged(object? sender, EventArgs e) => RefreshGrid();
        private void SearchReservation_Load(object? sender, EventArgs e) => LoadReservations();

    }
}
