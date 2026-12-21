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
    public partial class Billing : Form
    {
                private readonly IPaymentRepository _paymentRepo =
            RepositoryFactory.CreatePaymentRepository();

        private readonly ReservationRepository _resRepo = new();
        private readonly IBillRepository _billRepo =
            RepositoryFactory.CreateBillRepository();

        private List<Reservation> _reservations = new();
        private Bill? _selectedBill;

        private const decimal TaxRate = 0.12m;

        public Billing()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1050, 650);

            // These events are not already registered in the Designer.
            txtPaymentAmount.TextChanged += (s, e) => UpdatePaymentPreview();
            txtServiceCharges.TextChanged += (s, e) => RecalculateTotals();
            txtDiscount.TextChanged += (s, e) => RecalculateTotals();
            cmbFilterStatus.SelectedIndexChanged += (s, e) => RefreshGrid();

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
            {
                cmbPaymentMethod.Items.AddRange(new object[]
                {
                    "Cash",
                    "Credit Card",
                    "Debit Card",
                    "GCash / E-Wallet",
                    "Bank Transfer"
                });
            }

            cmbPaymentMethod.SelectedIndex = 0;

            // Payment status is calculated automatically.
            cmbPaymentStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbPaymentStatus.Items.Clear();
            cmbPaymentStatus.Items.AddRange(new object[]
            {
                "Unpaid",
                "Partially Paid",
                "Paid"
            });

            cmbPaymentStatus.SelectedIndex = 0;

            cmbFilterStatus.Items.Clear();
            cmbFilterStatus.Items.AddRange(new object[]
            {
                "All",
                "Unpaid",
                "Partially Paid",
                "Paid"
            });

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

            if (keyword.StartsWith(
                "Search",
                StringComparison.OrdinalIgnoreCase))
            {
                keyword = "";
            }

            string filter =
                cmbFilterStatus.SelectedItem?.ToString() ?? "All";

            try
            {
                foreach (var res in _reservations)
                {
                    var bill = _billRepo.GetByReservationId(
                        res.ReservationID);

                    decimal total = bill != null
                        ? bill.TotalAmount
                        : Math.Round(res.TotalAmount * (1 + TaxRate), 2);

                    decimal paid =
                        _paymentRepo.GetTotalPaid(res.ReservationID);

                    string status = GetPaymentStatus(total, paid);

                    if (filter != "All" && status != filter)
                        continue;

                    if (!string.IsNullOrEmpty(keyword) &&
                        !res.ReservationID.ToString().Contains(keyword) &&
                        !res.GuestName.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) &&
                        !res.RoomNumber.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    decimal roomCharge = res.TotalAmount;

                    decimal extras = bill != null
                        ? bill.Subtotal - roomCharge
                        : 0m;

                    decimal discount = bill != null
                        ? bill.Discount
                        : 0m;

                    dgvInvoices.Rows.Add(
                     bill != null
                         ? $"INV-{bill.BillId:D4}"
                         : $"INV-{res.ReservationID:D4}",

                     res.ReservationID,
                     res.GuestName,
                     res.RoomNumber,
                     $"₱{roomCharge:N2}",
                     $"₱{extras:N2}",
                     $"₱{discount:N2}", 
                     $"₱{total:N2}",
                     $"₱{paid:N2}",
                     status);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to refresh invoice records.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvInvoices_CellClick(
             object? sender,
             DataGridViewCellEventArgs e)
        {
            // 1. Check if the user selected a valid row
            if (e.RowIndex < 0)
                return;

            // 2. Get the Reservation ID from the selected row
            if (!int.TryParse(
                dgvInvoices.Rows[e.RowIndex].Cells[1].Value?.ToString(),
                out int resId))
                return;

            // 3. Find the reservation using its ID
            var res = _reservations.FirstOrDefault(
                r => r.ReservationID == resId);

            if (res == null)
                return;

            // 4. Retrieve the existing bill from the database
            var bill = _billRepo.GetByReservationId(resId);

            // 5. REMEMBER THE SELECTED BILL
            _selectedBill = bill;

            // 6. ENABLE/DISABLE EDITING BASED ON WHETHER A BILL EXISTS
            txtServiceCharges.Enabled = bill == null;
            txtDiscount.Enabled = bill == null;

            // 7. Display the invoice information
            txtInvoiceNo.Text = bill != null
                ? $"INV-{bill.BillId:D4}"
                : $"INV-{resId:D4}";

            txtReservationId.Text = res.ReservationID.ToString();
            txtGuestName.Text = res.GuestName;
            txtRoomCharges.Text = res.TotalAmount.ToString("F2");

            txtServiceCharges.Text = bill != null
                ? Math.Max(0, bill.Subtotal - res.TotalAmount).ToString("F2")
                : "0.00";

            txtDiscount.Text = bill != null
            ? bill.Discount.ToString("F2")
            : "0.00";

            // 8. Recalculate the invoice
            RecalculateTotals();

            decimal.TryParse(txtTotalAmount.Text, out decimal totalNow);
            decimal paidNow = _paymentRepo.GetTotalPaid(resId);
            txtPaymentAmount.Text = Math.Max(0, totalNow - paidNow).ToString("F2"); // default = balance
        }

        private void RecalculateTotals()
        {
            if (!decimal.TryParse(
                txtRoomCharges.Text,
                out decimal room))
            {
                room = 0;
            }

            if (!decimal.TryParse(
                txtServiceCharges.Text,
                out decimal service))
            {
                service = 0;
            }

            if (!decimal.TryParse(
                txtDiscount.Text,
                out decimal discount))
            {
                discount = 0;
            }

            if (room < 0 || service < 0 || discount < 0)
            {
                txtTax.Text = "0.00";
                txtTotalAmount.Text = "0.00";
                return;
            }

            decimal subtotal = room + service - discount;

            if (subtotal < 0)
            {
                txtTax.Text = "0.00";
                txtTotalAmount.Text = "0.00";
                return;
            }

            decimal tax = Math.Round(
                subtotal * TaxRate,
                2,
                MidpointRounding.AwayFromZero);

            decimal total = subtotal + tax;

            txtTax.Text = tax.ToString("F2");
            txtTotalAmount.Text = total.ToString("F2");
        }

        private string GetPaymentStatus(
            decimal total,
            decimal paid)
        {
            if (paid >= total && total > 0)
                return "Paid";

            if (paid > 0)
                return "Partially Paid";

            return "Unpaid";
        }

        private void btnPay_Click(object? sender, EventArgs e)
        {
            // 1. Make sure an invoice is selected
            if (!int.TryParse(txtReservationId.Text, out int resId))
            {
                MessageBox.Show(
                    "Please select an invoice first.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 2. Make sure a payment method is selected
            if (cmbPaymentMethod.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Please select a payment method.",
                    "Payment Method Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Bill billToPay;

                // 3. USE THE EXISTING BILL IF ONE IS ALREADY SAVED
                if (_selectedBill != null &&
                    _selectedBill.ReservationId == resId)
                {
                    billToPay = _selectedBill;
                }
                else
                {
                    // 4. Otherwise, create a new bill using the form values
                    if (!decimal.TryParse(txtRoomCharges.Text, out decimal room) ||
                        room < 0)
                    {
                        MessageBox.Show("Invalid room charges.");
                        return;
                    }

                    if (!decimal.TryParse(txtServiceCharges.Text, out decimal service) ||
                        service < 0)
                    {
                        MessageBox.Show("Invalid service charges.");
                        return;
                    }

                    if (!decimal.TryParse(txtDiscount.Text, out decimal discount) ||
                        discount < 0)
                    {
                        MessageBox.Show("Invalid discount.");
                        return;
                    }

                    decimal subtotal = room + service - discount;

                    if (subtotal < 0)
                    {
                        MessageBox.Show(
                            "Discount cannot exceed the subtotal.");
                        return;
                    }

                    decimal tax = Math.Round(
                        subtotal * TaxRate,
                        2,
                        MidpointRounding.AwayFromZero);

                    decimal total = subtotal + tax;

                    billToPay = new Bill
                    {
                        ReservationId = resId,
                        BillDate = DateTime.Now,
                        Discount = discount,
                        Subtotal = subtotal,
                        Tax = tax,
                        TotalAmount = total
                    };
                }

                decimal paid = _paymentRepo.GetTotalPaid(resId);
                decimal outstanding = billToPay.TotalAmount - paid;

                if (outstanding <= 0)
                {
                    MessageBox.Show("This invoice has already been fully paid.", "Payment Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadInvoices();
                    return;
                }

                // NEW: use the amount the cashier typed
                if (!decimal.TryParse(txtPaymentAmount.Text, out decimal payAmount) || payAmount <= 0)
                {
                    MessageBox.Show("Enter a valid payment amount.", "Invalid Amount",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (payAmount > outstanding)
                {
                    MessageBox.Show($"Payment cannot exceed the balance of ₱{outstanding:N2}.",
                        "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string method = cmbPaymentMethod.SelectedItem!.ToString()!;
                string newStatus = GetPaymentStatus(billToPay.TotalAmount, paid + payAmount);

                DialogResult confirmation = MessageBox.Show(
                    $"Invoice Total: ₱{billToPay.TotalAmount:N2}\n" +
                    $"Previously Paid: ₱{paid:N2}\n" +
                    $"This Payment: ₱{payAmount:N2} via {method}\n" +
                    $"Remaining After: ₱{outstanding - payAmount:N2}\n" +
                    $"New Status: {newStatus}\n\nRecord this payment?",
                    "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmation != DialogResult.Yes) return;

                _paymentRepo.RecordPayment(billToPay, payAmount, method);

                // 9. Refresh the form
                ClearFields();
                LoadInvoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Payment could not be completed.\n\n" + ex.Message,
                    "Payment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CLEAR FORM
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
            txtPaymentAmount.Clear();   

            cmbPaymentStatus.SelectedIndex = 0;
            cmbPaymentMethod.SelectedIndex = 0;

            dgvInvoices.ClearSelection();

            _selectedBill = null;
            txtServiceCharges.Enabled = true;
            txtDiscount.Enabled = true;
        }

        private void UpdatePaymentPreview()
        {
            if (!int.TryParse(txtReservationId.Text, out int resId)) return;
            if (!decimal.TryParse(txtTotalAmount.Text, out decimal total)) return;

            decimal paid = _paymentRepo.GetTotalPaid(resId);
            decimal.TryParse(txtPaymentAmount.Text, out decimal entering);

            cmbPaymentStatus.SelectedItem = GetPaymentStatus(total, paid + entering);
        }

        // Designer event hooks (if wired)
        private void Billing_Load(object? sender, EventArgs e)
        {
            LoadInvoices();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }
        private void btnPrint_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Invoice printing has not been implemented yet.",
                "Invoice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            RefreshGrid();
        }
        private void dgvInvoices_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            dgvInvoices_CellClick(sender, e);
        }
    }
}
