using System;
using Hotel_Reservation_and_Management_System.Models.User;
using Hotel_Reservation_and_Management_System.Interface;
using Microsoft.Data.SqlClient;

namespace Hotel_Reservation_and_Management_System.Data
{
    public class UserRepository : IUserRepository
    {
        // GET ALL USERS
        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                @"SELECT UserId, EmployeeId, Username, FirstName,
                         MiddleName, LastName, Email, Birthday, Role, IsActive
                  FROM Users", connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                users.Add(MapUser(reader));
            }

            return users;
        }

        // GET USER BY ID
        public User? GetById(int userId)
        {
            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                @"SELECT UserId, EmployeeId, Username, FirstName,
                         MiddleName, LastName, Email, Birthday, Role, IsActive
                  FROM Users WHERE UserId = @id", connection);

            command.Parameters.AddWithValue("@id", userId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return MapUser(reader);
        }

        // SEARCH USERS
        public List<User> Search(string keyword)
        {
            List<User> users = new List<User>();

            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                @"SELECT UserId, EmployeeId, Username, FirstName,
                         MiddleName, LastName, Email, Birthday, Role, IsActive
                  FROM Users
                  WHERE Username LIKE @keyword
                     OR FirstName LIKE @keyword
                     OR MiddleName LIKE @keyword
                     OR LastName LIKE @keyword
                     OR Email LIKE @keyword", connection);

            command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                users.Add(MapUser(reader));
            }

            return users;
        }

        // AUTHENTICATE USER
        public User? Authenticate(string username, string password)
        {
            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                @"SELECT UserId, EmployeeId, Username, PasswordHash,
                         FirstName, MiddleName, LastName, Email,
                         Birthday, Role, IsActive
                  FROM Users
                  WHERE Username = @username AND IsActive = 1",
                connection);

            command.Parameters.AddWithValue("@username", username);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            string passwordHash = reader.GetString(3);

            if (!BCrypt.Net.BCrypt.Verify(password, passwordHash))
                return null;

            string role = reader.GetString(9);

            User user = CreateUserByRole(role);

            user.UserId = reader.GetInt32(0);
            user.EmployeeId = reader.GetString(1);
            user.Username = reader.GetString(2);
            user.FirstName = reader.GetString(4);
            user.MiddleName = reader.IsDBNull(5) ? null : reader.GetString(5);
            user.LastName = reader.GetString(6);
            user.Email = reader.IsDBNull(7) ? null : reader.GetString(7);
            user.Birthday = reader.IsDBNull(8) ? null : reader.GetDateTime(8);
            user.Role = role;
            user.IsActive = reader.GetBoolean(10);

            reader.Close();

            // UPDATE LAST ACTIVE
            using var updateCommand = new SqlCommand(
                "UPDATE Users SET LastActive = GETDATE() WHERE UserId = @id",
                connection);

            updateCommand.Parameters.AddWithValue("@id", user.UserId);
            updateCommand.ExecuteNonQuery();

            return user;
        }

        // ADD USER
        public void Add(User user, string password)
        {
            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                @"INSERT INTO Users
                  (EmployeeId, Username, FirstName, MiddleName, LastName,
                   Email, PasswordHash, Birthday, Role, IsActive)
                  VALUES
                  (@empId, @username, @firstName, @middleName, @lastName,
                   @email, @password, @birthday, @role, 1)",
                connection);

            command.Parameters.AddWithValue("@empId", user.EmployeeId);
            command.Parameters.AddWithValue("@username", user.Username);
            command.Parameters.AddWithValue("@firstName", user.FirstName);
            command.Parameters.AddWithValue("@middleName",
                (object?)user.MiddleName ?? DBNull.Value);
            command.Parameters.AddWithValue("@lastName", user.LastName);
            command.Parameters.AddWithValue("@email",
                (object?)user.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@password",
                BCrypt.Net.BCrypt.HashPassword(password));
            command.Parameters.AddWithValue("@birthday",
                (object?)user.Birthday ?? DBNull.Value);
            command.Parameters.AddWithValue("@role", user.Role);

            connection.Open();
            command.ExecuteNonQuery();
        }

        // UPDATE USER
        public void Update(User user)
        {
            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                @"UPDATE Users SET
                    EmployeeId = @empId,
                    Username = @username,
                    FirstName = @firstName,
                    MiddleName = @middleName,
                    LastName = @lastName,
                    Email = @email,
                    Birthday = @birthday,
                    Role = @role,
                    IsActive = @active
                  WHERE UserId = @id", connection);

            command.Parameters.AddWithValue("@id", user.UserId);
            command.Parameters.AddWithValue("@empId", user.EmployeeId);
            command.Parameters.AddWithValue("@username", user.Username);
            command.Parameters.AddWithValue("@firstName", user.FirstName);
            command.Parameters.AddWithValue("@middleName",
                (object?)user.MiddleName ?? DBNull.Value);
            command.Parameters.AddWithValue("@lastName", user.LastName);
            command.Parameters.AddWithValue("@email",
                (object?)user.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@birthday",
                (object?)user.Birthday ?? DBNull.Value);
            command.Parameters.AddWithValue("@role", user.Role);
            command.Parameters.AddWithValue("@active", user.IsActive);

            connection.Open();
            command.ExecuteNonQuery();
        }

        // DEACTIVATE USER
        public void Deactivate(int userId)
        {
            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                "UPDATE Users SET IsActive = 0 WHERE UserId = @id",
                connection);

            command.Parameters.AddWithValue("@id", userId);

            connection.Open();
            command.ExecuteNonQuery();
        }

        // MAP USER
        private User MapUser(SqlDataReader reader)
        {
            string role = reader.GetString(8);

            User user = CreateUserByRole(role);

            user.UserId = reader.GetInt32(0);
            user.EmployeeId = reader.GetString(1);
            user.Username = reader.GetString(2);
            user.FirstName = reader.GetString(3);
            user.MiddleName = reader.IsDBNull(4) ? null : reader.GetString(4);
            user.LastName = reader.GetString(5);
            user.Email = reader.IsDBNull(6) ? null : reader.GetString(6);
            user.Birthday = reader.IsDBNull(7) ? null : reader.GetDateTime(7);
            user.Role = role;
            user.IsActive = reader.GetBoolean(9);

            return user;
        }

        // CREATE USER BASED ON ROLE
        private User CreateUserByRole(string role)
        {
            switch (role)
            {
                case "Super Admin":
                    return new Admin();

                case "Front Desk":
                    return new Receptionist();

                default:
                    throw new InvalidOperationException(
                        "Unknown user role: " + role);
            }

        }
        // SEED INITIAL ADMIN FROM LOCAL CONFIG IF USERS TABLE IS EMPTY
        public void EnsureDefaultAdmin()
        {
            using var connection = Database.GetConnection();
            connection.Open();
            using var check = new SqlCommand("SELECT COUNT(*) FROM Users", connection);
            if ((int)check.ExecuteScalar()! > 0) return;

            var (adminUser, adminPass) = Database.GetInitialAdminCredentials();
            Add(new Admin
            {
                EmployeeId = "EMP-001",
                Username = adminUser,
                FirstName = "System",
                LastName = "Admin",
                Role = "Super Admin",
                IsActive = true
            }, adminPass);

        }
    }
}


