using System;
using System.Collections.Generic;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;
using Microsoft.Data.SqlClient;

namespace Hotel_Reservation_and_Management_System.Data
{
    public class ReservationRepository : IReservationRepository
    {
        private const string BaseSelectQuery = @"
            SELECT r.ReservationId,
                   r.GuestId,
                   r.RoomId,
                   r.CheckInDate,
                   r.CheckOutDate,
                   r.NumberOfGuests,
                   r.Status,
                   ISNULL(g.Name, '') AS GuestName,
                   ISNULL(rm.RoomNumber, '') AS RoomNumber,
                   ISNULL(rm.RoomType, '') AS RoomType
            FROM Reservations r
            LEFT JOIN Guests g ON r.GuestId = g.GuestId
            LEFT JOIN Rooms rm ON r.RoomId = rm.RoomId";

        // GET ALL RESERVATIONS
        public List<Reservation> GetAllReservation()
        {
            List<Reservation> reservations = new();

            using var connection = Database.GetConnection();
            string query = BaseSelectQuery + " ORDER BY r.ReservationId DESC";
            using var command = new SqlCommand(query, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                reservations.Add(MapReservation(reader));
            }

            return reservations;
        }

        // GET RESERVATION BY ID
        public Reservation GetbyID(int id)
        {
            using var connection = Database.GetConnection();
            string query = BaseSelectQuery + " WHERE r.ReservationId = @id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapReservation(reader);
            }

            return null!;
        }

        // SEARCH RESERVATIONS
        public List<Reservation> Search(string keyword)
        {
            List<Reservation> reservations = new();

            using var connection = Database.GetConnection();
            string query = BaseSelectQuery + @"
                WHERE CAST(r.ReservationId AS NVARCHAR(20)) LIKE @keyword
                   OR g.Name LIKE @keyword
                   OR rm.RoomNumber LIKE @keyword
                   OR rm.RoomType LIKE @keyword
                   OR r.Status LIKE @keyword
                ORDER BY r.ReservationId DESC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                reservations.Add(MapReservation(reader));
            }

            return reservations;
        }

        // ADD RESERVATION
        public void Add(Reservation reservation)
        {
            using var connection = Database.GetConnection();
            string query = @"
                INSERT INTO Reservations
                (GuestId, RoomId, CheckInDate, CheckOutDate, NumberOfGuests, Status)
                VALUES
                (@guestId, @roomId, @checkIn, @checkOut, @guests, @status)";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@guestId", reservation.GuestID);
            command.Parameters.AddWithValue("@roomId", reservation.RoomID);
            command.Parameters.AddWithValue("@checkIn", reservation.CheckInDate);
            command.Parameters.AddWithValue("@checkOut", reservation.CheckOutDate);
            command.Parameters.AddWithValue("@guests", reservation.NumberOfGuests);
            command.Parameters.AddWithValue("@status", reservation.Status.ToString());

            connection.Open();
            command.ExecuteNonQuery();
        }

        // UPDATE RESERVATION
        public void Update(Reservation reservation)
        {
            using var connection = Database.GetConnection();
            string query = @"
                UPDATE Reservations
                SET GuestId = @guestId,
                    RoomId = @roomId,
                    CheckInDate = @checkIn,
                    CheckOutDate = @checkOut,
                    NumberOfGuests = @guests,
                    Status = @status
                WHERE ReservationId = @id";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@guestId", reservation.GuestID);
            command.Parameters.AddWithValue("@roomId", reservation.RoomID);
            command.Parameters.AddWithValue("@checkIn", reservation.CheckInDate);
            command.Parameters.AddWithValue("@checkOut", reservation.CheckOutDate);
            command.Parameters.AddWithValue("@guests", reservation.NumberOfGuests);
            command.Parameters.AddWithValue("@status", reservation.Status.ToString());
            command.Parameters.AddWithValue("@id", reservation.ReservationID);

            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                throw new Exception("Reservation was not found.");
            }
        }

        // CANCEL RESERVATION
        public void Cancel(int id)
        {
            using var connection = Database.GetConnection();
            string query = @"
                UPDATE Reservations
                SET Status = @status
                WHERE ReservationId = @id";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@status", ReservationStatus.Cancelled.ToString());
            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                throw new Exception("Reservation was not found.");
            }
        }

        // MAP DATABASE RECORD TO RESERVATION OBJECT
        private Reservation MapReservation(SqlDataReader reader)
        {
            string rawStatus = reader["Status"]?.ToString()?.Replace("-", "") ?? "Pending";
            if (!Enum.TryParse<ReservationStatus>(rawStatus, true, out var status))
            {
                status = ReservationStatus.Pending;
            }

            return new Reservation
            {
                ReservationID = Convert.ToInt32(reader["ReservationId"]),
                GuestID = Convert.ToInt32(reader["GuestId"]),
                RoomID = Convert.ToInt32(reader["RoomId"]),
                CheckInDate = Convert.ToDateTime(reader["CheckInDate"]),
                CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]),
                NumberOfGuests = Convert.ToInt32(reader["NumberOfGuests"]),
                Status = status,
                GuestName = reader["GuestName"]?.ToString() ?? string.Empty,
                RoomNumber = reader["RoomNumber"]?.ToString() ?? string.Empty,
                RoomType = reader["RoomType"]?.ToString() ?? string.Empty
            };
        }
    }
}
