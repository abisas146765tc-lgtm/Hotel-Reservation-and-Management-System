using Hotel_Reservation_and_Management_System.Models.Report;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel_Reservation_and_Management_System.Interface;

namespace Hotel_Reservation_and_Management_System.Data
{
    // The "kitchen": runs the SQL for the reports.
    public class ReportRepository : IReportRepository
    {
        // ---------------------------------------------------------------
        // Numbers for the four cards
        // ---------------------------------------------------------------
        public ReportSummary GetSummary(DateTime fromDate, DateTime toDate)
        {
            DateTime start = fromDate.Date;
            DateTime end = toDate.Date.AddDays(1);   // so the whole "To" day is included

            ReportSummary summary = new ReportSummary();

            using var connection = Database.GetConnection();
            connection.Open();

            // 1. Total revenue = all payments in the date range
            using (var command = new SqlCommand(
                "SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE PaymentDate >= @start AND PaymentDate < @end",
                connection))
            {
                command.Parameters.AddWithValue("@start", start);
                command.Parameters.AddWithValue("@end", end);
                summary.TotalRevenue = Convert.ToDecimal(command.ExecuteScalar());
            }

            // 2. Total bookings = reservations that check in during the range (not cancelled)
            using (var command = new SqlCommand(
                @"SELECT COUNT(*) FROM Reservations
                  WHERE CheckInDate >= @start AND CheckInDate < @end AND Status <> 'Cancelled'",
                connection))
            {
                command.Parameters.AddWithValue("@start", start);
                command.Parameters.AddWithValue("@end", end);
                summary.TotalBookings = Convert.ToInt32(command.ExecuteScalar());
            }

            // 3. Rooms right now: total, occupied, available
            using (var command = new SqlCommand(
                @"SELECT COUNT(*),
                         ISNULL(SUM(CASE WHEN RoomStatus = 'Occupied' THEN 1 ELSE 0 END), 0),
                         ISNULL(SUM(CASE WHEN RoomStatus = 'Available' THEN 1 ELSE 0 END), 0)
                  FROM Rooms",
                connection))
            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    summary.TotalRooms = reader.GetInt32(0);
                    summary.OccupiedRooms = reader.GetInt32(1);
                    summary.AvailableRooms = reader.GetInt32(2);
                }
            }

            return summary;
        }

        // ---------------------------------------------------------------
        // Report 1: Revenue & Payments
        // ---------------------------------------------------------------
        public List<ReportRow> GetRevenueReport(DateTime fromDate, DateTime toDate, string roomType, string keyword)
        {
            List<ReportRow> rows = new();

            using var connection = Database.GetConnection();

            string query = @"SELECT p.PaymentId, p.PaymentDate, p.ReservationId, p.PaymentMethod, p.Amount,
                                    g.Name, ro.RoomNumber
                             FROM Payments p
                             JOIN Reservations r ON p.ReservationId = r.ReservationId
                             JOIN Guests g ON r.GuestId = g.GuestId
                             JOIN Rooms ro ON r.RoomId = ro.RoomId
                             WHERE p.PaymentDate >= @start AND p.PaymentDate < @end
                               AND (@roomType = '' OR ro.RoomType = @roomType)
                               AND (@keyword = '' OR g.Name LIKE @like OR ro.RoomNumber LIKE @like)
                             ORDER BY p.PaymentDate DESC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@start", fromDate.Date);
            command.Parameters.AddWithValue("@end", toDate.Date.AddDays(1));
            command.Parameters.AddWithValue("@roomType", roomType ?? "");
            command.Parameters.AddWithValue("@keyword", keyword ?? "");
            command.Parameters.AddWithValue("@like", "%" + keyword + "%");

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReportRow row = new ReportRow();
                row.Date = reader.GetDateTime(1);
                row.RefNo = "PAY-" + reader.GetInt32(0).ToString("D4");
                row.Category = "Payment";
                row.GuestOrRoom = reader.GetString(5) + " (Room " + reader.GetString(6) + ")";
                row.Details = "Method: " + reader.GetString(3) + " | Res #" + reader.GetInt32(2);
                row.Amount = reader.GetDecimal(4);
                row.Status = "Paid";
                rows.Add(row);
            }

            return rows;
        }

        // ---------------------------------------------------------------
        // Report 2: Reservations Summary
        // ---------------------------------------------------------------
        public List<ReportRow> GetReservationReport(DateTime fromDate, DateTime toDate, string roomType, string status, string keyword)
        {
            List<ReportRow> rows = new();

            using var connection = Database.GetConnection();

            string query = @"SELECT r.ReservationId, r.CheckInDate, r.CheckOutDate, r.NumGuests,
                                    r.TotalAmount, r.Status, g.Name, ro.RoomNumber, ro.RoomType
                             FROM Reservations r
                             JOIN Guests g ON r.GuestId = g.GuestId
                             JOIN Rooms ro ON r.RoomId = ro.RoomId
                             WHERE r.CheckInDate >= @start AND r.CheckInDate < @end
                               AND (@roomType = '' OR ro.RoomType = @roomType)
                               AND (@status = '' OR r.Status = @status)
                               AND (@keyword = '' OR g.Name LIKE @like OR ro.RoomNumber LIKE @like)
                             ORDER BY r.CheckInDate DESC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@start", fromDate.Date);
            command.Parameters.AddWithValue("@end", toDate.Date.AddDays(1));
            command.Parameters.AddWithValue("@roomType", roomType ?? "");
            command.Parameters.AddWithValue("@status", status ?? "");
            command.Parameters.AddWithValue("@keyword", keyword ?? "");
            command.Parameters.AddWithValue("@like", "%" + keyword + "%");

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                DateTime checkIn = reader.GetDateTime(1);
                DateTime checkOut = reader.GetDateTime(2);

                ReportRow row = new ReportRow();
                row.Date = checkIn;
                row.RefNo = "RES-" + reader.GetInt32(0).ToString("D4");
                row.Category = reader.GetString(8);
                row.GuestOrRoom = reader.GetString(6) + " (Room " + reader.GetString(7) + ")";
                row.Details = checkIn.ToString("MMM dd") + " - " + checkOut.ToString("MMM dd")
                              + " (" + reader.GetInt32(3) + " guests)";
                row.Amount = reader.GetDecimal(4);
                row.Status = reader.GetString(5);
                rows.Add(row);
            }

            return rows;
        }

        // ---------------------------------------------------------------
        // Report 3: Room Occupancy (how every room is right now)
        // ---------------------------------------------------------------
        public List<ReportRow> GetOccupancyReport(string roomType, string keyword)
        {
            List<ReportRow> rows = new();

            using var connection = Database.GetConnection();

            string query = @"SELECT RoomNumber, RoomType, RoomStatus, MaxOccupancy, Description
                             FROM Rooms
                             WHERE (@roomType = '' OR RoomType = @roomType)
                               AND (@keyword = '' OR RoomNumber LIKE @like OR RoomType LIKE @like)
                             ORDER BY RoomNumber";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@roomType", roomType ?? "");
            command.Parameters.AddWithValue("@keyword", keyword ?? "");
            command.Parameters.AddWithValue("@like", "%" + keyword + "%");

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReportRow row = new ReportRow();
                row.Date = DateTime.Today;
                row.RefNo = "RM-" + reader.GetString(0);
                row.Category = reader.GetString(1);
                row.GuestOrRoom = "Room " + reader.GetString(0) + " (Max " + reader.GetInt32(3) + " pax)";
                row.Details = reader.IsDBNull(4) ? "-" : reader.GetString(4);
                row.Amount = null;
                row.Status = reader.GetString(2);
                rows.Add(row);
            }

            return rows;
        }

        // ---------------------------------------------------------------
        // Fills the "Room Type" dropdown
        // ---------------------------------------------------------------
        public List<string> GetRoomTypes()
        {
            List<string> types = new();

            using var connection = Database.GetConnection();
            using var command = new SqlCommand("SELECT DISTINCT RoomType FROM Rooms ORDER BY RoomType", connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                types.Add(reader.GetString(0));
            }

            return types;
        }
    }
}
