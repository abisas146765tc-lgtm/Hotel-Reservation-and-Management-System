using Hotel_Reservation_and_Management_System.Models.payment;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Data
{
    public static class PaymentRepository
    {
        public static void SavePayment(string reservationId, decimal amount, string paymentMethod)
        {
            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                @"INSERT INTO Payments (ReservationID, Amount, PaymentMethod, PaymentDate) 
                  VALUES (@resId, @amount, @method, @date)", connection);

            command.Parameters.AddWithValue("@resId", reservationId);
            command.Parameters.AddWithValue("@amount", amount);
            command.Parameters.AddWithValue("@method", paymentMethod);
            command.Parameters.AddWithValue("@date", DateTime.Now);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public static List<PaymentRecord> GetAllPayments()
        {
            var payments = new List<PaymentRecord>();

            using var connection = Database.GetConnection();
            using var command = new SqlCommand(
                @"SELECT p.PaymentID, p.ReservationID, 
                         g.FirstName + ' ' + g.LastName AS GuestName,
                         p.Amount, p.PaymentMethod, p.PaymentDate
                  FROM Payments p
                  JOIN Reservations r ON p.ReservationID = r.ReservationID
                  JOIN Guests g ON r.GuestID = g.GuestID
                  ORDER BY p.PaymentDate DESC", connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                payments.Add(new PaymentRecord
                {
                    PaymentId = reader.GetInt32(0),
                    ReservationId = reader.GetString(1),
                    GuestName = reader.GetString(2),
                    Amount = reader.GetDecimal(3),
                    PaymentMethod = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    PaymentDate = reader.GetDateTime(5)
                });
            }

            return payments;
        }
    }
}