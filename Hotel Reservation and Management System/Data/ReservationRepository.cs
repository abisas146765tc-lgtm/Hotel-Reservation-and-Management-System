using System;
using System.Collections.Generic;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;
using Microsoft.Data.SqlClient;

namespace Hotel_Reservation_and_Management_System.Data
{
    public class ReservationRepository : IReservationRepository
    {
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

        public void Update(Reservation res)
        {
            using var conn = Database.GetConnection();
            using var cmd = new SqlCommand(
                "UPDATE Reservations SET Status = @status WHERE ReservationId = @id", conn);
            cmd.Parameters.AddWithValue("@status", res.Status.ToString());
            cmd.Parameters.AddWithValue("@id", res.ReservationID);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Cancel(int id)
        {
            using var conn = Database.GetConnection();
            using var cmd = new SqlCommand(
                "UPDATE Reservations SET Status = 'Cancelled' WHERE ReservationId = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
