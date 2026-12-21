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
    public class GuestRepository : IGuestRepository //Implements IGuestRepository and performs Database operations
    {
        // get all guests
       public List<Guest> GetAllGuests()
        {
            List<Guest> guests = new(); //Creates a new list that holds guest objects

            using var connection = Database.GetConnection(); //Establishes a connection to the database

            string query = "SELECT * FROM Guests"; //SQL query to retrieve all guests from the Guests table

            using var command = new SqlCommand(query, connection);

            connection.Open(); //Opens the connection to the database

            using var reader = command.ExecuteReader(); //Executes the query and returns a SqlDataReader to read the results

            while (reader.Read())
            {
                guests.Add(MapGuest(reader)); //Converts the current database record into a C# Guest object and adds it to the list
            }

            return guests;
        }

        // get guest by id
        public Guest? GetById(int guestId)
        {
            using var connection = Database.GetConnection();
            string query = "SELECT * FROM Guests WHERE GuestId = @id";
            var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", guestId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapGuest(reader);
            }
            else
            {
                return null;
            }    
        }

        // search
        public List<Guest> Search(string keyword)
        {
            List<Guest> guests = new();

            using var connection = Database.GetConnection();

            string query = @"SELECT * FROM Guests WHERE name
                            LIKE @keyword OR email LIKE @keyword
                            OR phone LIKE @keyword OR idNumber LIKE @keyword";
            var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                guests.Add(MapGuest(reader));
            }
            
            return guests;
        }

        public void Add(Guest guest)
        {
            using var connection = Database.GetConnection();
            string query = @"INSERT INTO Guests
                 (name, email, phone, idNumber, classification)
                VALUES (@name, @email, 
                @phone, @idNumber, @classification)";

            var command = new SqlCommand(query, connection);
            
            command.Parameters.AddWithValue("@name", guest.Name);
            
            command.Parameters.AddWithValue("@email", guest.Email);
            
            command.Parameters.AddWithValue("@phone", guest.Phone);
            
            command.Parameters.AddWithValue("@idNumber", guest.IdNumber);
            
            command.Parameters.AddWithValue("@classification", guest.Classification.ToString());
            
            connection.Open();
            
            command.ExecuteNonQuery();
        }
        public int AddAndReturnId(Guest guest)
        {
            using var connection = Database.GetConnection();
            string query = @"INSERT INTO Guests (name, email, phone, idNumber, classification)
                     OUTPUT INSERTED.GuestId
                     VALUES (@name, @email, @phone, @idNumber, @classification)";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", guest.Name);
            command.Parameters.AddWithValue("@email", guest.Email);
            command.Parameters.AddWithValue("@phone", guest.Phone);
            command.Parameters.AddWithValue("@idNumber", guest.IdNumber);
            command.Parameters.AddWithValue("@classification", guest.Classification.ToString());
            connection.Open();
            return (int)command.ExecuteScalar()!;
        }

        public void Update(Guest guest)
        {
            using var connection = Database.GetConnection();
            string query = @"UPDATE Guests
                SET name = @name,
                    email = @email,
                    phone = @phone,
                    idNumber = @idNumber,
                    classification = @classification
                WHERE GuestId = @id";
            var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@name", guest.Name);

            command.Parameters.AddWithValue("@email", guest.Email);

            command.Parameters.AddWithValue("@phone", guest.Phone);

            command.Parameters.AddWithValue("@idNumber", guest.IdNumber);

            command.Parameters.AddWithValue("@classification", guest.Classification.ToString());

            command.Parameters.AddWithValue("@id", guest.GuestId);

            connection.Open();

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            try
            {
                using var connection = Database.GetConnection();
                string query = "DELETE FROM Guests WHERE GuestId = @id";
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);
                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException(
                    "Cannot delete this guest because they have existing reservations or billing records.");
            }
        }
 

        private Guest MapGuest(SqlDataReader reader)
        {
            return new Guest
            {
                GuestId = Convert.ToInt32(reader["GuestId"]),
                Name = reader["name"].ToString() ?? string.Empty,
                Email = reader["email"].ToString() ?? string.Empty,
                Phone = reader["phone"].ToString() ?? string.Empty,
                IdNumber = reader["idNumber"].ToString() ?? string.Empty,
                Classification = Enum.Parse<GuestClassification>(
                    reader.GetString(reader.GetOrdinal("Classification")))  
            };
        }
    }
}
