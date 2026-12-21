using Hotel_Reservation_and_Management_System.Configuration;
using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;
using Hotel_Reservation_and_Management_System.Models.Report;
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
        private readonly IReportRepository _reportRepository;

        // The rows currently shown in the grid
        private List<ReportRow> _currentRows = new();

        public Reports()
        {
            InitializeComponent();
            ConfigureReportGrid();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1050, 650);

            _reportRepository = RepositoryFactory.CreateReportRepository();
        }

        // Runs once when the form opens.
        private void Reports_Load(object? sender, EventArgs e)
        {
            try
            {
                LoadFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the report filters.\n\n" + ex.Message);
                return;
            }

            // Connect these AFTER the filters are filled, so filling them
            // does not run the report again and again.
            cmbReportType.SelectedIndexChanged += ReportTypeChanged;
            cmbRoomType.SelectedIndexChanged += FilterChanged;
            cmbStatus.SelectedIndexChanged += FilterChanged;
            dtpFrom.ValueChanged += FilterChanged;
            dtpTo.ValueChanged += FilterChanged;
            btnExport.Click += btnExport_Click;
            btnPrint.Click += btnPrint_Click;

            UpdateFilterStates();
            GenerateReport();
        }

        // ---------------------------------------------------------------
        // Buttons and filters
        // ---------------------------------------------------------------
        private void btnGenerate_Click(object? sender, EventArgs e)
        {
            GenerateReport();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            GenerateReport();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            GenerateReport();
        }

        private void ReportTypeChanged(object? sender, EventArgs e)
        {
            UpdateFilterStates();
            GenerateReport();
        }

        // ---------------------------------------------------------------
        // The main job: ask the repository, show the answer
        // ---------------------------------------------------------------
        private void GenerateReport()
        {
            int reportType = cmbReportType.SelectedIndex;   // 0 = Revenue, 1 = Reservations, 2 = Occupancy

            if (reportType != 2 && dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The 'From' date cannot be later than the 'To' date.");
                return;
            }

            try
            {
                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDate = dtpTo.Value.Date;

                // "" means "no filter"
                string roomType = cmbRoomType.SelectedIndex <= 0 ? "" : cmbRoomType.Text;
                string status = cmbStatus.SelectedIndex <= 0 ? "" : cmbStatus.Text;
                string keyword = txtSearch.Text.Trim();

                ShowSummary(_reportRepository.GetSummary(fromDate, toDate));

                List<ReportRow> rows;

                if (reportType == 0)
                {
                    lblGridTitle.Text = "Revenue & Payment Transactions";
                    rows = _reportRepository.GetRevenueReport(fromDate, toDate, roomType, keyword);
                }
                else if (reportType == 1)
                {
                    lblGridTitle.Text = "Reservations Summary";
                    rows = _reportRepository.GetReservationReport(fromDate, toDate, roomType, status, keyword);
                }
                else
                {
                    lblGridTitle.Text = "Room Inventory & Occupancy";
                    rows = _reportRepository.GetOccupancyReport(roomType, keyword);
                }

                _currentRows = rows;
                dgvReport.DataSource = rows;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not generate the report.\n\n" + ex.Message);
            }
        }

        private void ShowSummary(ReportSummary summary)
        {
            lblCardRevenueValue.Text = "₱" + summary.TotalRevenue.ToString("N2");
            lblCardBookingsValue.Text = summary.TotalBookings.ToString();
            lblCardOccupancyValue.Text = summary.OccupancyRate.ToString("F1") + "%";
            lblCardAvailableValue.Text = summary.AvailableRooms + " / " + summary.TotalRooms;
        }

        // ---------------------------------------------------------------
        // Export to CSV (opens in Excel)
        // ---------------------------------------------------------------
        private void btnExport_Click(object? sender, EventArgs e)
        {
            if (_currentRows.Count == 0)
            {
                MessageBox.Show("There are no report rows to export.");
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV file (*.csv)|*.csv";
            dialog.FileName = "StaySync_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                StringBuilder csv = new StringBuilder();
                csv.AppendLine("Date,Reference,Category,Guest / Room,Details,Amount,Status");

                foreach (ReportRow row in _currentRows)
                {
                    string amount = row.Amount.HasValue ? row.Amount.Value.ToString("0.00") : "";

                    csv.AppendLine(
                        Quote(row.Date.ToString("yyyy-MM-dd")) + "," +
                        Quote(row.RefNo) + "," +
                        Quote(row.Category) + "," +
                        Quote(row.GuestOrRoom) + "," +
                        Quote(row.Details) + "," +
                        Quote(amount) + "," +
                        Quote(row.Status));
                }

                File.WriteAllText(dialog.FileName, csv.ToString(), Encoding.UTF8);
                MessageBox.Show("Report exported successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not export the report.\n\n" + ex.Message);
            }
        }

        // Puts quotes around a value so commas inside it do not break the CSV columns.
        private string Quote(string text)
        {
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        // Print is still only a message (same as before).
        private void btnPrint_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Report summary is ready for printing.", "Print Report");
        }

        // ---------------------------------------------------------------
        // Small helpers
        // ---------------------------------------------------------------
        private void ConfigureReportGrid()
        {
            dgvReport.AutoGenerateColumns = false;
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;

            colDate.DataPropertyName = nameof(ReportRow.Date);
            colRefNo.DataPropertyName = nameof(ReportRow.RefNo);
            colCategory.DataPropertyName = nameof(ReportRow.Category);
            colGuestOrRoom.DataPropertyName = nameof(ReportRow.GuestOrRoom);
            colDetails.DataPropertyName = nameof(ReportRow.Details);
            colAmount.DataPropertyName = nameof(ReportRow.Amount);
            colStatus.DataPropertyName = nameof(ReportRow.Status);

            colDate.DefaultCellStyle.Format = "MMM dd, yyyy";
            colAmount.DefaultCellStyle.Format = "₱#,##0.00";
            colAmount.DefaultCellStyle.NullValue = "-";
            colAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void LoadFilters()
        {
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;

            cmbReportType.Items.Clear();
            cmbReportType.Items.Add("Revenue & Payments");
            cmbReportType.Items.Add("Reservations Summary");
            cmbReportType.Items.Add("Room Occupancy");
            cmbReportType.SelectedIndex = 0;

            cmbRoomType.Items.Clear();
            cmbRoomType.Items.Add("All Room Types");
            foreach (string type in _reportRepository.GetRoomTypes())
            {
                cmbRoomType.Items.Add(type);
            }
            cmbRoomType.SelectedIndex = 0;

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("All Status");
            foreach (string status in Enum.GetNames(typeof(ReservationStatus)))
            {
                cmbStatus.Items.Add(status);
            }
            cmbStatus.SelectedIndex = 0;
        }

        // Turns off the filters that do not apply to the chosen report.
        private void UpdateFilterStates()
        {
            int reportType = cmbReportType.SelectedIndex;

            cmbStatus.Enabled = (reportType == 1);    // status only applies to reservations
            dtpFrom.Enabled = (reportType != 2);      // occupancy shows "right now", so no dates
            dtpTo.Enabled = (reportType != 2);
        }
    }
}
