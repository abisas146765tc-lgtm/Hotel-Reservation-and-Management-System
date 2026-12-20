using Hotel_Reservation_and_Management_System.Configuration;
using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Reservation_and_Management_System
{
    public partial class Reports : Form
    {
        private readonly IPaymentRepository _paymentRepo =
        RepositoryFactory.CreatePaymentRepository();
        private readonly ReservationRepository _resRepo = new();
        private readonly RoomRepository _roomRepo = new();

        public Reports()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            btnGenerate.Click += (s, e) => GenerateReport();
            btnExport.Click += (s, e) => ExportCsv();
            btnPrint.Click += (s, e) => MessageBox.Show("Report summary is ready for printing.", "Print Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnBack.Click += (s, e) => this.Close();
            txtSearch.TextChanged += (s, e) => GenerateReport();
            cmbReportType.SelectedIndexChanged += (s, e) => GenerateReport();
            cmbRoomType.SelectedIndexChanged += (s, e) => GenerateReport();
            cmbStatus.SelectedIndexChanged += (s, e) => GenerateReport();

            LoadFilters();
            GenerateReport();
        }

        private void LoadFilters()
        {
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today.AddDays(1);

            cmbReportType.Items.Clear();
            cmbReportType.Items.AddRange(new object[]
            {
                "Revenue & Payments",
                "Reservations Summary",
                "Room Occupancy"
            });
            cmbReportType.SelectedIndex = 0;

            var roomTypes = _roomRepo.GetAllRooms().Select(r => r.RoomType).Distinct().OrderBy(t => t).ToList();
            cmbRoomType.Items.Clear();
            cmbRoomType.Items.Add("All Room Types");
            foreach (var t in roomTypes) cmbRoomType.Items.Add(t);
            cmbRoomType.SelectedIndex = 0;

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("All Status");
            foreach (var st in Enum.GetNames(typeof(ReservationStatus))) cmbStatus.Items.Add(st);
            cmbStatus.SelectedIndex = 0;
        }

        private void GenerateReport()
        {
            var rooms = _roomRepo.GetAllRooms();
            var reservations = _resRepo.GetAllReservation();
            var payments = _paymentRepo.GetAllPayments();

            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date.AddDays(1).AddTicks(-1);

            // 1. Update Top 4 KPI Cards
            decimal totalRevenue = payments
                .Where(p => p.PaymentDate >= from && p.PaymentDate <= to)
                .Sum(p => p.Amount);

            int totalBookings = reservations
                .Count(r => r.CheckInDate.Date >= from && r.CheckInDate.Date <= to && r.Status != ReservationStatus.Cancelled);

            int occupiedRooms = rooms.Count(r => r.Status == RoomStatus.Occupied);
            int availableRooms = rooms.Count(r => r.Status == RoomStatus.Available);
            double occupancyRate = rooms.Count > 0 ? (occupiedRooms * 100.0 / rooms.Count) : 0;

            lblCardRevenueValue.Text = $"₱{totalRevenue:N2}";
            lblCardBookingsValue.Text = totalBookings.ToString();
            lblCardOccupancyValue.Text = $"{occupancyRate:F1}%";
            lblCardAvailableValue.Text = $"{availableRooms} / {rooms.Count}";

            // 2. Populate Report DataGridView
            dgvReport.Rows.Clear();
            string reportType = cmbReportType.SelectedItem?.ToString() ?? "Revenue & Payments";
            string roomFilter = cmbRoomType.SelectedItem?.ToString() ?? "All Room Types";
            string statusFilter = cmbStatus.SelectedItem?.ToString() ?? "All Status";
            string keyword = txtSearch.Text.Trim();
            if (keyword.StartsWith("Search", StringComparison.OrdinalIgnoreCase)) keyword = "";

            if (reportType == "Revenue & Payments")
            {
                lblGridTitle.Text = "Revenue & Payment Transactions";
                foreach (var p in payments.Where(p => p.PaymentDate >= from && p.PaymentDate <= to))
                {
                    var res = reservations.FirstOrDefault(r => r.ReservationID == p.ReservationId);
                    if (roomFilter != "All Room Types" && res?.RoomType != roomFilter) continue;
                    if (!string.IsNullOrEmpty(keyword) &&
                        !p.GuestName.Contains(keyword, StringComparison.OrdinalIgnoreCase) &&
                        !p.PaymentId.ToString().Contains(keyword)) continue;

                    dgvReport.Rows.Add(
                        p.PaymentDate.ToString("MMM dd, yyyy"),
                        $"PAY-{p.PaymentId:D4}",
                        "Payment",
                        $"{p.GuestName} (Room {res?.RoomNumber ?? "-"})",
                        $"Method: {p.PaymentMethod} | Res #{p.ReservationId}",
                        $"₱{p.Amount:N2}",
                        "Paid");
                }
            }
            else if (reportType == "Reservations Summary")
            {
                lblGridTitle.Text = "Reservations Summary";
                foreach (var r in reservations.Where(r => r.CheckInDate.Date >= from && r.CheckInDate.Date <= to))
                {
                    if (roomFilter != "All Room Types" && r.RoomType != roomFilter) continue;
                    if (statusFilter != "All Status" && r.Status.ToString() != statusFilter) continue;
                    if (!string.IsNullOrEmpty(keyword) &&
                        !r.GuestName.Contains(keyword, StringComparison.OrdinalIgnoreCase) &&
                        !r.RoomNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase)) continue;

                    dgvReport.Rows.Add(
                        r.CheckInDate.ToString("MMM dd, yyyy"),
                        $"RES-{r.ReservationID:D4}",
                        r.RoomType,
                        $"{r.GuestName} (Room {r.RoomNumber})",
                        $"{r.CheckInDate:MMM dd} - {r.CheckOutDate:MMM dd} ({r.NumberOfGuests} guests)",
                        $"₱{r.TotalAmount:N2}",
                        r.Status.ToString());
                }
            }
            else
            {
                lblGridTitle.Text = "Room Inventory & Occupancy";
                foreach (var rm in rooms)
                {
                    if (roomFilter != "All Room Types" && rm.RoomType != roomFilter) continue;
                    if (!string.IsNullOrEmpty(keyword) &&
                        !rm.RoomNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase) &&
                        !rm.RoomType.Contains(keyword, StringComparison.OrdinalIgnoreCase)) continue;

                    dgvReport.Rows.Add(
                        DateTime.Today.ToString("MMM dd, yyyy"),
                        $"RM-{rm.RoomNumber}",
                        rm.RoomType,
                        $"Room {rm.RoomNumber} (Max {rm.MaxOccupancy} pax)",
                        rm.Description ?? "Standard room",
                        "-",
                        rm.Status.ToString());
                }
            }
        }

        private void ExportCsv()
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No report rows to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog sfd = new()
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"StaySync_Report_{DateTime.Now:yyyyMMdd}.csv"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine("Date,Reference,Category,Guest / Room,Details,Amount,Status");
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.IsNewRow) continue;
                var cells = row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{c.Value}\"");
                sb.AppendLine(string.Join(",", cells));
            }
            File.WriteAllText(sfd.FileName, sb.ToString());
            MessageBox.Show("Report exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Designer event hooks (if wired)
        private void Reports_Load(object? sender, EventArgs e) => GenerateReport();
        private void btnBack_Click(object? sender, EventArgs e) => this.Close();
        private void btnGenerate_Click(object? sender, EventArgs e) => GenerateReport();
        private void txtSearch_TextChanged(object? sender, EventArgs e) => GenerateReport();
        private void dgvReport_CellContentClick(object? sender, DataGridViewCellEventArgs e) { }
        private void btnExport_Click(object? sender, EventArgs e) => ExportCsv();
        private void btnPrint_Click(object? sender, EventArgs e) => MessageBox.Show("Report summary is ready for printing.", "Print Report", MessageBoxButtons.OK, MessageBoxIcon.Information);

    }
}
