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
    public class RoomRepository : IRoomRepository //Implements IRoomRepository and performs Database operations
    {
        // GET ALL ROOMS
        public List<Room> GetAllRooms() //retrieves a list of rooms from the database
        {
            List<Room> rooms = new(); //Creates a new list that will hold room objects

            using var connection = Database.GetConnection(); //request connection to the database
                                                             //var dispose object when no longer needed

            string query = "SELECT * FROM Rooms"; //tells sql to retrieve all records from the Rooms table

            using var command = new SqlCommand(query, connection); //Prepares sql command using database connection

            connection.Open(); //Open connection to the database

            using var reader = command.ExecuteReader(); //executes the query and gives reader that can read the returned records

            while (reader.Read()) //read database records at a time.
            {
                rooms.Add(MapRoom(reader)); //convert current database record into C# Room object and puts it inside the list
            }

            return rooms;
        }

        // GET ROOM BY ID
        public Room? GetById(int roomId)
        {
            using var connection = Database.GetConnection(); //request connection to the database

            string query = "SELECT * FROM Rooms WHERE RoomId = @id"; //Why @id instead of roomId directly?
                                                                     //Because we are using parameterized queries to prevent SQL injection attacks.
                                                                     //The @id is a placeholder for the actual value that will be provided later.

            using var command = new SqlCommand(query, connection); //prepares sql command to be executed using the database connection

            command.Parameters.AddWithValue("@id", roomId);//supplies actual value for @id. If roomId is 2,
                                                           //parameter @id will be replaced with 2 when the query is executed.

            connection.Open();//opens the connection to the database

            using var reader = command.ExecuteReader(); //executes the query and gives reader that can read the returned records

            if (reader.Read()) //if a record is found, read it and convert it into a Room object
            {
                return MapRoom(reader);//convert current database record into C# Room object and return it
            }

            return null; //if no record is found, return null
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
            List<Room> rooms = new(); //Creates a new list that will hold room objects

            using var connection = Database.GetConnection(); //request connection to the database

            string query = @"
            SELECT * FROM Rooms 
            WHERE RoomStatus = 'Available'
              AND RoomId NOT IN (
                  SELECT RoomId FROM Reservations
                  WHERE Status IN ('Pending', 'Confirmed', 'CheckedIn')
                    AND CheckInDate < @checkOut
                    AND CheckOutDate > @checkIn
              )";

            using var command = new SqlCommand(query, connection); //prepares the sql command to be executed using the database connection
            command.Parameters.AddWithValue("@checkIn", checkIn);
            command.Parameters.AddWithValue("@checkOut", checkOut);

            connection.Open(); //opens the connection to the database

            using var reader = command.ExecuteReader(); //executes the query and gives reader that can read the returned records

            while (reader.Read()) //read database records at a time.
            {
                rooms.Add(MapRoom(reader)); //convert current database into C# Room object and puts it inside the list
            }

            return rooms; //sends the list of rooms back to the caller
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

