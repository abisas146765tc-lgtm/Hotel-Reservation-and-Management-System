using System;
using System.Collections.Generic;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;
using Microsoft.Data.SqlClient;

namespace Hotel_Reservation_and_Management_System.Data
{
    public class ReservationRepository : IReservationRepository
    {
        // Two stays overlap when each one starts before the other one ends.
        public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut)
        {
            using var conn = Database.GetConnection();
            using var cmd = new SqlCommand(
                @"SELECT COUNT(*) FROM Reservations
                  WHERE RoomId = @roomId
                    AND Status IN ('Confirmed', 'CheckedIn', 'Pending')
                    AND @checkIn < CheckOutDate
                    AND @checkOut > CheckInDate", conn);
            cmd.Parameters.AddWithValue("@roomId", roomId);
            cmd.Parameters.AddWithValue("@checkIn", checkIn.Date);
            cmd.Parameters.AddWithValue("@checkOut", checkOut.Date);
            conn.Open();
            return (int)cmd.ExecuteScalar()! == 0;
        }

        // NEW: ids of every room that already has a booking overlapping the given dates.
        public HashSet<int> GetUnavailableRoomIds(DateTime checkIn, DateTime checkOut)
        {
            var ids = new HashSet<int>();
            using var conn = Database.GetConnection();
            using var cmd = new SqlCommand(
                @"SELECT DISTINCT RoomId FROM Reservations
                  WHERE Status IN ('Confirmed', 'CheckedIn', 'Pending')
                    AND @checkIn < CheckOutDate
                    AND @checkOut > CheckInDate", conn);
            cmd.Parameters.AddWithValue("@checkIn", checkIn.Date);
            cmd.Parameters.AddWithValue("@checkOut", checkOut.Date);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                ids.Add(reader.GetInt32(0));
            return ids;
        }

        public void Add(Reservation res)
        {
            using var conn = Database.GetConnection();
            using var cmd = new SqlCommand(
                @"INSERT INTO Reservations (GuestId, RoomId, CheckInDate, CheckOutDate, NumGuests, TotalAmount, Status)
                  VALUES (@guestId, @roomId, @checkIn, @checkOut, @guests, @total, @status)", conn);
            cmd.Parameters.AddWithValue("@guestId", res.GuestID);
            cmd.Parameters.AddWithValue("@roomId", res.RoomID);
            cmd.Parameters.AddWithValue("@checkIn", res.CheckInDate.Date);
            cmd.Parameters.AddWithValue("@checkOut", res.CheckOutDate.Date);
            cmd.Parameters.AddWithValue("@guests", res.NumberOfGuests);
            cmd.Parameters.AddWithValue("@total", res.TotalAmount);
            cmd.Parameters.AddWithValue("@status", res.Status.ToString());
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Reservation> GetAllReservation()
        {
            var list = new List<Reservation>();
            using var conn = Database.GetConnection();
            using var cmd = new SqlCommand(
                @"SELECT r.ReservationId, r.GuestId, r.RoomId, r.CheckInDate, r.CheckOutDate,
                         r.NumGuests, r.TotalAmount, r.Status, g.Name AS GuestName, rm.RoomNumber, rm.RoomType
                  FROM Reservations r
                  JOIN Guests g ON r.GuestId = g.GuestId
                  JOIN Rooms rm ON r.RoomId = rm.RoomId
                  ORDER BY r.CheckInDate DESC", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Reservation
                {
                    ReservationID = reader.GetInt32(0),
                    GuestID = reader.GetInt32(1),
                    RoomID = reader.GetInt32(2),
                    CheckInDate = reader.GetDateTime(3),
                    CheckOutDate = reader.GetDateTime(4),
                    NumberOfGuests = reader.GetInt32(5),
                    TotalAmount = reader.GetDecimal(6),
                    Status = Enum.Parse<ReservationStatus>(reader.GetString(7)),
                    GuestName = reader.GetString(8),
                    RoomNumber = reader.GetString(9),
                    RoomType = reader.GetString(10)
                });
            }
            return list;
        }

        public Reservation GetbyID(int id) => GetAllReservation().Find(r => r.ReservationID == id)!;

        public List<Reservation> Search(string keyword) =>
            GetAllReservation().FindAll(r =>
                r.GuestName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                r.RoomNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase));

        // CHANGED: only Pending <-> Confirmed (or Cancelled) can be set here.
        // Check-in / check-out must go through CheckIn() / CheckOut() so the room status stays in sync.
        public void Update(Reservation res)
        {
            if (res.Status == ReservationStatus.CheckedIn || res.Status == ReservationStatus.CheckedOut)
                throw new InvalidOperationException(
                    "Use the Check-In / Check-Out screens to change a stay to CheckedIn or CheckedOut.");

            using var conn = Database.GetConnection();
            using var cmd = new SqlCommand(
                @"UPDATE Reservations SET Status = @status
                  WHERE ReservationId = @id AND Status IN ('Pending', 'Confirmed')", conn);
            cmd.Parameters.AddWithValue("@status", res.Status.ToString());
            cmd.Parameters.AddWithValue("@id", res.ReservationID);
            conn.Open();
            if (cmd.ExecuteNonQuery() == 0)
                throw new InvalidOperationException(
                    "Only Pending or Confirmed reservations can be changed here.");
        }

        // CHANGED: a stay that is already checked in / out / cancelled can no longer be cancelled.
        public void Cancel(int id)
        {
            using var conn = Database.GetConnection();
            using var cmd = new SqlCommand(
                @"UPDATE Reservations SET Status = 'Cancelled'
                  WHERE ReservationId = @id AND Status IN ('Pending', 'Confirmed')", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            if (cmd.ExecuteNonQuery() == 0)
                throw new InvalidOperationException(
                    "Only Pending or Confirmed reservations can be cancelled. " +
                    "A guest who is already checked in must be checked out instead.");
        }

        // NEW: check-in as ONE transaction -> reservation status, room status and optional deposit
        // either all succeed or none do.
        public void CheckIn(int reservationId, int roomId, decimal deposit)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                using (var cmd = new SqlCommand(
                    @"UPDATE Reservations SET Status = 'CheckedIn', RoomId = @roomId
                      WHERE ReservationId = @id AND Status IN ('Pending', 'Confirmed')", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@roomId", roomId);
                    cmd.Parameters.AddWithValue("@id", reservationId);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException(
                            "This reservation can no longer be checked in (its status has changed).");
                }

                using (var cmd = new SqlCommand(
                    @"UPDATE Rooms SET RoomStatus = 'Occupied'
                      WHERE RoomId = @roomId AND RoomStatus IN ('Available', 'Reserved')", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@roomId", roomId);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException(
                            "That room is not available for check-in (occupied or under maintenance).");
                }

                if (deposit > 0)
                {
                    using var cmd = new SqlCommand(
                        @"INSERT INTO Payments (ReservationId, Amount, PaymentMethod, PaymentDate)
                          VALUES (@id, @amount, 'Cash (Deposit)', GETDATE())", conn, tx);
                    cmd.Parameters.AddWithValue("@id", reservationId);
                    cmd.Parameters.AddWithValue("@amount", deposit);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        // NEW: check-out as ONE transaction -> reservation status, final bill, payment, room status.
        public void CheckOut(int reservationId, int roomId, string roomStatusAfter,
                             Bill bill, decimal paymentAmount, string paymentMethod)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                using (var cmd = new SqlCommand(
                    @"UPDATE Reservations SET Status = 'CheckedOut'
                      WHERE ReservationId = @id AND Status = 'CheckedIn'", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", reservationId);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException(
                            "This reservation is no longer checked in.");
                }

                // Save the final bill (update the existing one, or create it).
                using (var cmd = new SqlCommand(
                    @"UPDATE Bills
                         SET BillDate = GETDATE(), Subtotal = @sub, Tax = @tax, TotalAmount = @total
                       WHERE ReservationId = @id;
                      IF @@ROWCOUNT = 0
                          INSERT INTO Bills (ReservationId, BillDate, Subtotal, Tax, TotalAmount)
                          VALUES (@id, GETDATE(), @sub, @tax, @total);", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", reservationId);
                    cmd.Parameters.AddWithValue("@sub", bill.Subtotal);
                    cmd.Parameters.AddWithValue("@tax", bill.Tax);
                    cmd.Parameters.AddWithValue("@total", bill.TotalAmount);
                    cmd.ExecuteNonQuery();
                }

                if (paymentAmount > 0)
                {
                    using var cmd = new SqlCommand(
                        @"INSERT INTO Payments (ReservationId, Amount, PaymentMethod, PaymentDate)
                          VALUES (@id, @amount, @method, GETDATE())", conn, tx);
                    cmd.Parameters.AddWithValue("@id", reservationId);
                    cmd.Parameters.AddWithValue("@amount", paymentAmount);
                    cmd.Parameters.AddWithValue("@method", paymentMethod);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SqlCommand(
                    "UPDATE Rooms SET RoomStatus = @status WHERE RoomId = @roomId", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@status", roomStatusAfter);
                    cmd.Parameters.AddWithValue("@roomId", roomId);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}