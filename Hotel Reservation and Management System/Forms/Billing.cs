using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System
{
    public partial class Billing : Form
    {
        private readonly ReservationRepository _resRepo = new();
        private readonly BillRepository _billRepo = new();
        private List<Reservation> _reservations = new();

        public Billing()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            txtServiceCharges.TextChanged += (s, e) => RecalculateTotals();
            txtDiscount.TextChanged += (s, e) => RecalculateTotals();
            txtSearch.TextChanged += (s, e) => RefreshGrid();
            cmbFilterStatus.SelectedIndexChanged += (s, e) => RefreshGrid();
            dgvInvoices.CellClick += dgvInvoices_CellClick;
            dgvInvoices.SelectionChanged += (s, e) =>
            {
                if (dgvInvoices.CurrentRow != null && dgvInvoices.CurrentRow.Index >= 0)
                    dgvInvoices_CellClick(s, new DataGridViewCellEventArgs(0, dgvInvoices.CurrentRow.Index));
            };
            btnPay.Click += btnPay_Click;
            btnClear.Click += (s, e) => ClearFields();
            btnBack.Click += (s, e) => this.Close();

            LoadInitialData();
        }

        private void LoadInitialData()
        {
            txtInvoiceNo.ReadOnly = true;
            txtReservationId.ReadOnly = true;
            txtGuestName.ReadOnly = true;
            txtRoomCharges.ReadOnly = true;
            txtTax.ReadOnly = true;
            txtTotalAmount.ReadOnly = true;

            if (cmbPaymentMethod.Items.Count == 0)
                cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "Credit Card", "Debit Card", "GCash / E-Wallet", "Bank Transfer" });
            cmbPaymentMethod.SelectedIndex = 0;

            if (cmbPaymentStatus.Items.Count == 0)
                cmbPaymentStatus.Items.AddRange(new object[] { "Paid", "Unpaid" });
            cmbPaymentStatus.SelectedIndex = 0;

            cmbFilterStatus.Items.Clear();
            cmbFilterStatus.Items.AddRange(new object[] { "All", "Paid", "Unpaid" });
            cmbFilterStatus.SelectedIndex = 0;

            LoadInvoices();
        }

        private void LoadInvoices()
        {
            _reservations = _resRepo.GetAllReservation()
                .Where(r => r.Status != ReservationStatus.Cancelled)
                .ToList();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvInvoices.Rows.Clear();
            string keyword = txtSearch.Text.Trim();
            if (keyword.StartsWith("Search", StringComparison.OrdinalIgnoreCase)) keyword = "";
            string filter = cmbFilterStatus.SelectedItem?.ToString() ?? "All";

            var lastMethod = PaymentRepository.GetAllPayments()
            .GroupBy(p => p.ReservationId)
            .ToDictionary(g => g.Key, g => g.First().PaymentMethod);

            foreach (var res in _reservations)
            {
                var bill = _billRepo.GetByReservationId(res.ReservationID);
                decimal paid = PaymentRepository.GetTotalPaid(res.ReservationID);
                decimal roomCharge = res.TotalAmount;
                decimal extras = bill != null ? Math.Max(0, bill.Subtotal - roomCharge) : 0m;
                decimal total = bill?.TotalAmount ?? Math.Round(roomCharge * 1.12m, 2);
                string status = paid >= total && total > 0 ? "Paid" : "Unpaid";
                string payMethod = lastMethod.TryGetValue(res.ReservationID, out var m) ? m : "-";

                if (filter != "All" && status != filter) continue;
                if (!string.IsNullOrEmpty(keyword) &&
                    !res.ReservationID.ToString().Contains(keyword) &&
                    !res.GuestName.Contains(keyword, StringComparison.OrdinalIgnoreCase) &&
                    !res.RoomNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    continue;

                dgvInvoices.Rows.Add(
                    bill != null ? $"INV-{bill.BillId:D4}" : $"RES-{res.ReservationID:D4}",
                    res.ReservationID,
                    res.GuestName,
                    res.RoomNumber,
                    $"₱{roomCharge:N2}",
                    $"₱{extras:N2}",
                    $"₱{total:N2}",
                    payMethod,
                    status);
            }
        }

        private void dgvInvoices_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!int.TryParse(dgvInvoices.Rows[e.RowIndex].Cells[1].Value?.ToString(), out int resId)) return;

            var res = _reservations.FirstOrDefault(r => r.ReservationID == resId);
            if (res == null) return;

            var bill = _billRepo.GetByReservationId(resId);
            txtInvoiceNo.Text = bill != null ? $"INV-{bill.BillId:D4}" : $"INV-{resId:D4}";
            txtReservationId.Text = res.ReservationID.ToString();
            txtGuestName.Text = res.GuestName;
            txtRoomCharges.Text = res.TotalAmount.ToString("F2");
            txtServiceCharges.Text = bill != null ? Math.Max(0, bill.Subtotal - res.TotalAmount).ToString("F2") : "0.00";
            txtDiscount.Text = "0.00";
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            decimal.TryParse(txtRoomCharges.Text, out decimal room);
            decimal.TryParse(txtServiceCharges.Text, out decimal service);
            decimal.TryParse(txtDiscount.Text, out decimal discount);

            decimal subtotal = Math.Max(0, room + service - discount);
            decimal tax = Math.Round(subtotal * 0.12m, 2);
            decimal total = subtotal + tax;

            txtTax.Text = tax.ToString("F2");
            txtTotalAmount.Text = total.ToString("F2");
        }

        private void btnPay_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReservationId.Text) && dgvInvoices.CurrentRow != null && dgvInvoices.CurrentRow.Index >= 0)
                dgvInvoices_CellClick(sender, new DataGridViewCellEventArgs(0, dgvInvoices.CurrentRow.Index));

            if (!int.TryParse(txtReservationId.Text, out int resId))
            {
                MessageBox.Show("Select a reservation invoice from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal.TryParse(txtRoomCharges.Text, out decimal room);
            decimal.TryParse(txtServiceCharges.Text, out decimal service);
            decimal.TryParse(txtDiscount.Text, out decimal discount);
            decimal.TryParse(txtTax.Text, out decimal tax);
            decimal.TryParse(txtTotalAmount.Text, out decimal total);

            decimal subtotal = Math.Max(0, room + service - discount);
            string method = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash";

            // Only the unpaid balance can be paid.
            decimal alreadyPaid = PaymentRepository.GetTotalPaid(resId);
            decimal due = Math.Max(0, total - alreadyPaid);
            if (due <= 0)
            {
                MessageBox.Show("This reservation is already fully paid.", "Nothing to Pay", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 1. Create or Update Bill record
            var existingBill = _billRepo.GetByReservationId(resId);
            if (existingBill == null)
            {
                _billRepo.CreateBill(new Bill
                {
                    ReservationId = resId,
                    BillDate = DateTime.Now,
                    Subtotal = subtotal,
                    Tax = tax,
                    TotalAmount = total
                });
            }
            else
            {
                existingBill.BillDate = DateTime.Now;
                existingBill.Subtotal = subtotal;
                existingBill.Tax = tax; 
                existingBill.TotalAmount = total;
                _billRepo.UpdateBill(existingBill);
            }

            // 2. Save Payment (balance only)
            PaymentRepository.AddPayment(resId, due, method);

            MessageBox.Show($"Payment of \u20B1{due:N2} via {method} recorded for Reservation #{resId}!", "Payment Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearFields()
        {
            txtInvoiceNo.Clear();
            txtReservationId.Clear();
            txtGuestName.Clear();
            txtRoomCharges.Clear();
            txtServiceCharges.Clear();
            txtDiscount.Clear();
            txtTax.Clear();
            txtTotalAmount.Clear();
        }

        // Designer event hooks (if wired)
        private void Billing_Load(object? sender, EventArgs e) => LoadInvoices();
        private void btnBack_Click(object? sender, EventArgs e) => this.Close();
        private void btnClear_Click(object? sender, EventArgs e) => ClearFields();
        private void btnPrint_Click(object? sender, EventArgs e) => MessageBox.Show("Invoice summary ready.", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private void txtSearch_TextChanged(object? sender, EventArgs e) => RefreshGrid();
        private void dgvInvoices_CellContentClick(object? sender, DataGridViewCellEventArgs e) => dgvInvoices_CellClick(sender, e);
    }
}
