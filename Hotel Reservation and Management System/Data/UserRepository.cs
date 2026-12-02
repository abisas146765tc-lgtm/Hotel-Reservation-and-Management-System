using System;
using Hotel_Reservation_and_Management_System.Models.User;
using Microsoft.Data.SqlClient;

namespace Hotel_Reservation_and_Management_System.Data
{
    public static class UserRepository
    {
        public static User? Authenticate(string username, string password)
        {
            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                @"SELECT UserId, EmployeeId, PasswordHash, FirstName, MiddleName, LastName, Email, Birthday, Role, IsActive 
                  FROM Users WHERE Username = @u AND IsActive = 1", connection);
            command.Parameters.AddWithValue("@u", username);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (!reader.Read()) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, reader.GetString(2))) return null;

            var user = new User
            {
                UserId = reader.GetInt32(0),
                EmployeeId = reader.GetString(1),
                Username = username,
                FirstName = reader.GetString(3),
                MiddleName = reader.IsDBNull(4) ? null : reader.GetString(4),
                LastName = reader.GetString(5),
                Email = reader.IsDBNull(6) ? null : reader.GetString(6),
                Birthday = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
                Role = reader.GetString(8),
                IsActive = reader.GetBoolean(9)
            };
            reader.Close();

            // Record login timestamp in LastActive
            using var updateCmd = new SqlCommand(
                "UPDATE Users SET LastActive = GETDATE() WHERE UserId = @id", connection);
            updateCmd.Parameters.AddWithValue("@id", user.UserId);
            updateCmd.ExecuteNonQuery();

            return user;
        }

        // Full CreateUser method for User Management
        public static void CreateUser(
            string employeeId,
            string username,
            string password,
            string firstName,
            string lastName,
            string role,
            string? middleName = null,
            string? email = null,
            DateTime? birthday = null)
        {
            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                @"INSERT INTO Users (EmployeeId, Username, FirstName, MiddleName, LastName, Email, PasswordHash, Birthday, Role) 
                  VALUES (@empId, @u, @fn, @mn, @ln, @email, @p, @bday, @r)", connection);

            command.Parameters.AddWithValue("@empId", employeeId);
            command.Parameters.AddWithValue("@u", username);
            command.Parameters.AddWithValue("@fn", firstName);
            command.Parameters.AddWithValue("@mn", (object?)middleName ?? DBNull.Value);
            command.Parameters.AddWithValue("@ln", lastName);
            command.Parameters.AddWithValue("@email", (object?)email ?? DBNull.Value);
            command.Parameters.AddWithValue("@p", BCrypt.Net.BCrypt.HashPassword(password));
            command.Parameters.AddWithValue("@bday", (object?)birthday ?? DBNull.Value);
            command.Parameters.AddWithValue("@r", role);

            connection.Open();
            command.ExecuteNonQuery();  
        }

        // Overload kept so any existing 3-argument calls still compile without errors
        public static void CreateUser(string username, string password, string role)
        {
            string autoEmpId = "EMP-" + DateTime.Now.ToString("mmssff");
            CreateUser(autoEmpId, username, password, username, "Staff", role);
        }

        public static void EnsureDefaultAdmin()
        {
            using var connection = Database.GetConnection();
            connection.Open();
            using var check = new SqlCommand("SELECT COUNT(*) FROM Users", connection);
            if ((int)check.ExecuteScalar()! > 0) return;

            CreateUser("EMP-001", "admin", "admin123", "System", "Admin", "Super Admin");
            CreateUser("EMP-002", "frontdesk", "frontdesk123", "Front", "Desk", "Front Desk");
        }
    }
}
