using System;
using System.IO;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace Hotel_Reservation_and_Management_System.Data
{
    public static class Database
    {
        private static string GetConfigPath()
        {
            string? dir = AppDomain.CurrentDomain.BaseDirectory;
            while (dir != null)
            {
                string configPath = Path.Combine(dir, "dbconfig.txt");
                if (File.Exists(configPath))
                    return configPath;

                dir = Directory.GetParent(dir)?.FullName;
            }

            throw new FileNotFoundException(
                "Missing dbconfig.txt! Copy dbconfig.example.txt to dbconfig.txt and configure your database.");
        }

        public static SqlConnection GetConnection()
        {
            string firstLine = File.ReadLines(GetConfigPath()).First().Trim();
            return new SqlConnection(firstLine);
        }

        public static (string Username, string Password) GetInitialAdminCredentials()
        {
            var lines = File.ReadAllLines(GetConfigPath());
            string user = lines.FirstOrDefault(l => l.StartsWith("AdminUser="))?.Split('=', 2)[1].Trim() ?? "admin";
            string pass = lines.FirstOrDefault(l => l.StartsWith("AdminPass="))?.Split('=', 2)[1].Trim()
                ?? throw new InvalidOperationException("Missing AdminPass= in dbconfig.txt");

            return (user, pass);
        }
    }
}
