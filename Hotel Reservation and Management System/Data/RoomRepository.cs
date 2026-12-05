using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;
using Microsoft.Data.SqlClient;

namespace Hotel_Reservation_and_Management_System.Data
{
    public class RoomRepository : IRoomRepository
    {
        // GET ALL ROOMS
        public List<Room> GetAllRooms()
        {
            List<Room> rooms = new();

            using var connection = Database.GetConnection();

            string query = "SELECT * FROM Rooms";

            using var command = new SqlCommand(query, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                rooms.Add(MapRoom(reader));
            }

            return rooms;
        }

        // GET ROOM BY ID
        public Room? GetById(int roomId)
        {
            using var connection = Database.GetConnection();

            string query = "SELECT * FROM Rooms WHERE RoomId = @id";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", roomId);

            connection.Open();

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapRoom(reader);
            }

            return null;
        }

        // SEARCH ROOMS
        public List<Room> Search(string keyword)
        {
            List<Room> rooms = new();

            using var connection = Database.GetConnection();

                string query = @"
            SELECT * FROM Rooms
            WHERE RoomNumber LIKE @keyword
            OR RoomType LIKE @keyword
            OR RoomStatus LIKE @keyword";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@keyword", "%" + keyword + "%");

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                rooms.Add(MapRoom(reader));
            }

            return rooms;
        }

        // GET AVAILABLE ROOMS
        public List<Room> GetAvailableRooms(
            DateTime checkIn,
            DateTime checkOut)
        {
            List<Room> rooms = new();

            using var connection = Database.GetConnection();

            // Temporary: retrieves rooms marked Available.
            // Reservation date checking will be added later.

                string query = @"
            SELECT * FROM Rooms
            WHERE RoomStatus = 'Available'";

            using var command = new SqlCommand(query, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                rooms.Add(MapRoom(reader));
            }

            return rooms;
        }

        // ADD ROOM
        public void AddRoom(Room room)
        {
            using var connection = Database.GetConnection();

                string query = @"
            INSERT INTO Rooms
            (RoomNumber, RoomType, RoomStatus,
             MaxOccupancy, Description)
            VALUES
            (@number, @type, @status,
             @occupancy, @description)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@number", room.RoomNumber);

            command.Parameters.AddWithValue(
                "@type", room.RoomType);

             command.Parameters.AddWithValue(
                "@status", room.Status.ToString());

             command.Parameters.AddWithValue(
                "@occupancy", room.MaxOccupancy);

             command.Parameters.AddWithValue(
                "@description",
                 (object?)room.Description ?? DBNull.Value);

             connection.Open();

             command.ExecuteNonQuery();
        }

        // UPDATE ROOM
        public void UpdateRoom(Room room)
        {
            using var connection = Database.GetConnection();

                string query = @"
            UPDATE Rooms
            SET RoomNumber = @number,
                RoomType = @type,
                RoomStatus = @status,
                MaxOccupancy = @occupancy,
                Description = @description
            WHERE RoomId = @id";

             using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@number", room.RoomNumber);

            command.Parameters.AddWithValue(
                "@type", room.RoomType);

            command.Parameters.AddWithValue(
                "@status", room.Status.ToString());

            command.Parameters.AddWithValue(
                "@occupancy", room.MaxOccupancy);

            command.Parameters.AddWithValue(
                "@description",
                (object?)room.Description ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@id", room.RoomId);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
               throw new Exception("Room was not found.");
            }
        }

        // DELETE ROOM
        public void DeleteRoom(int roomId)
        {
            using var connection = Database.GetConnection();

            string query = "DELETE FROM Rooms WHERE RoomId = @id";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", roomId);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                throw new Exception("Room was not found.");
            }
        }

        // CONVERT DATABASE RECORD TO ROOM OBJECT
        private Room MapRoom(SqlDataReader reader)
        {
            return new Room
        {
            RoomId = reader.GetInt32(
                reader.GetOrdinal("RoomId")),
                RoomNumber = reader.GetString(
                        reader.GetOrdinal("RoomNumber")),

                RoomType = reader.GetString(
                        reader.GetOrdinal("RoomType")),

                Status = Enum.Parse<RoomStatus>(
                        reader.GetString(
                            reader.GetOrdinal("RoomStatus"))),

                MaxOccupancy = reader.GetInt32(
                        reader.GetOrdinal("MaxOccupancy")),

                Description = reader.IsDBNull(
                        reader.GetOrdinal("Description"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("Description"))
            };
        }

    }
}

