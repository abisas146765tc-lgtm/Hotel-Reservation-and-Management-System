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
        // Peso sign written as an escape so a file-encoding problem can never turn it into "?"
        private const string Peso = "\u20B1";
        private const decimal TaxRate = 0.12m;

        private readonly ReservationRepository _resRepo = new();
        private readonly RoomRepository _roomRepo = new();
        private readonly BillRepository _billRepo = new();
        private readonly IPaymentRepository _paymentRepo = RepositoryFactory.CreatePaymentRepository();
        private List<Reservation> _checkedInReservations = new();
        private List<Room> _allRooms = new();

        public CheckOut()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            txtExtraCharges.TextChanged += (s, e) => RecalculateBalance();
            txtSearch.TextChanged += (s, e) => RefreshGrid();

            // "-=" first so the handler can never end up attached twice if the Designer also wires it.
            dgvCheckedIn.CellClick -= dgvCheckedIn_CellClick;
            dgvCheckedIn.CellClick += dgvCheckedIn_CellClick;
            btnCheckOut.Click -= btnCheckOut_Click;
            btnCheckOut.Click += btnCheckOut_Click;

            // NOTE: the old SelectionChanged handler was removed. DataGridView auto-selects the first row
            // every time the grid is refilled, which silently loaded ANOTHER guest into the form
            // right after a check-out (easy to check out the wrong person with one more click).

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
            dtpCheckOutDate.Enabled = false; // the actual check-out date is not stored; it is always "today"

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

        // Charges for a stay. If a saved bill exists and the extra charges were not changed,
        // the saved bill is used as-is (so a discount saved in Billing is not lost).
        private (decimal Subtotal, decimal Tax, decimal Total) ComputeCharges(Reservation res, decimal extra, Bill? bill)
        {
            decimal originalExtra = bill != null ? Math.Max(0, bill.Subtotal - res.TotalAmount) : 0m;
            if (bill != null && extra == originalExtra)
                return (bill.Subtotal, bill.Tax, bill.TotalAmount);

            decimal subtotal = res.TotalAmount + extra;
            decimal tax = Math.Round(subtotal * TaxRate, 2);
            return (subtotal, tax, subtotal + tax);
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

               decimal originalExtra = bill != null
                ? Math.Max(0, bill.Subtotal + bill.Discount - res.TotalAmount)
                : 0m;

               decimal total = ComputeCharges(res, originalExtra, bill).Total;

               decimal paid = _paymentRepo.GetTotalPaid(res.ReservationID);

               decimal balance = Math.Max(0, total - paid);

                dgvCheckedIn.Rows.Add(
                    res.ReservationID,
                    res.GuestName,
                    res.RoomNumber,
                    res.RoomType,
                    res.CheckInDate.ToString("MMM dd, yyyy"),
                    res.CheckOutDate.ToString("MMM dd, yyyy"),
                    $"{Peso}{balance:N2}",
                    res.Status.ToString());
            }

            // Nothing is selected until the receptionist clicks a row on purpose.
            dgvCheckedIn.ClearSelection();
            dgvCheckedIn.CurrentCell = null;
        }

        private void dgvCheckedIn_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!int.TryParse(dgvCheckedIn.Rows[e.RowIndex].Cells[0].Value?.ToString(), out int id)) return;

            var res = _checkedInReservations.FirstOrDefault(r => r.ReservationID == id);
            if (res == null) return;

            var bill = _billRepo.GetByReservationId(id);

            // Set the id first: RecalculateBalance() (fired by txtExtraCharges.Text) needs it.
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
            var res = _checkedInReservations.FirstOrDefault(r => r.ReservationID == resId);
            if (res == null) return;

            decimal.TryParse(txtExtraCharges.Text, out decimal extra);
            if (extra < 0) extra = 0;

            var bill = _billRepo.GetByReservationId(resId);
            var charges = ComputeCharges(res, extra, bill);
            decimal paid = _paymentRepo.GetTotalPaid(resId);
            decimal due = Math.Max(0, charges.Total - paid);
            txtTotalDue.Text = due.ToString("F2");
        }

        private void btnCheckOut_Click(object? sender, EventArgs e)
        {
            // No more "grab whatever row is current" fallback: that is how the wrong guest got checked out.
            if (!int.TryParse(txtReservationId.Text, out int resId))
            {
                MessageBox.Show("Select a checked-in guest from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = _checkedInReservations.FirstOrDefault(r => r.ReservationID == resId);
            if (res == null)
            {
                MessageBox.Show("That guest is no longer checked in. The list will be refreshed.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCheckedInGuests();
                return;
            }

            // Extra charges (minibar, damages, extra nights...) must be a valid, non-negative amount.
            decimal extra = 0;
            string extraText = txtExtraCharges.Text.Trim();
            if (extraText != "" && (!decimal.TryParse(extraText, out extra) || extra < 0))
            {
                MessageBox.Show("Please enter a valid amount for Extra Charges (0 or more).", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DateTime.Today > res.CheckOutDate.Date)
            {
                var late = MessageBox.Show(
                    $"The booked check-out date was {res.CheckOutDate:MMM dd, yyyy}. Extra nights are NOT charged automatically.\n" +
                    "Add them to Extra Charges first if needed.\n\nContinue with check-out?",
                    "Late Check-Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (late != DialogResult.Yes) return;
            }

            var existingBill = _billRepo.GetByReservationId(resId);
            var charges = ComputeCharges(res, extra, existingBill);
            decimal paid = _paymentRepo.GetTotalPaid(resId);
            decimal balanceDue = Math.Max(0, charges.Total - paid);

            decimal paymentAmount = 0;
            if (balanceDue > 0)
            {
                var settle = MessageBox.Show(
                    $"Guest still has an unpaid balance of {Peso}{balanceDue:N2}.\nRecord Cash payment now and complete check-out?\n\n(For other payment methods, use the Billing screen first.)",
                    "Settle Balance & Check Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (settle != DialogResult.Yes) return;
                paymentAmount = balanceDue;
            }

            string condition = cmbRoomCondition.SelectedItem?.ToString() ?? "";
            RoomStatus roomStatusAfter = condition.StartsWith("Maintenance")
                ? RoomStatus.Maintenance
                : RoomStatus.Available;

            var finalBill = new Bill
            {
                ReservationId = resId,
                BillDate = DateTime.Now,
                Subtotal = charges.Subtotal,
                Tax = charges.Tax,
                TotalAmount = charges.Total
            };

            // One transaction: reservation -> CheckedOut, final bill saved, payment recorded, room status updated.
            try
            {
                _resRepo.CheckOut(resId, res.RoomID, roomStatusAfter.ToString(), finalBill, paymentAmount, "Cash");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Check-Out Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearFields();
                LoadCheckedInGuests();
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Check-out failed. Nothing was changed.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                $"Guest {res.GuestName} has checked out of Room {res.RoomNumber}!\nRoom status is now {roomStatusAfter}.",
                "Check-Out Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            LoadCheckedInGuests();
        }

        private void ClearFields()
        {
            txtReservationId.Clear(); // cleared first so RecalculateBalance() returns immediately
            txtGuestName.Clear();
            txtRoomNumber.Clear();
            txtCheckInDate.Clear();
            txtRoomCharges.Clear();
            txtExtraCharges.Clear();
            txtTotalDue.Clear();
        }

        // Designer event hooks (kept so the Designer file still compiles)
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