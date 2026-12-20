using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models.payment;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Hotel_Reservation_and_Management_System.Data
{
    public class PaymentRepository : IPaymentRepository
    {
        // ADD PAYMENT
        public void AddPayment(int reservationId, decimal amount, string paymentMethod)
        {
            using var connection = Database.GetConnection();

            using var command = new SqlCommand(
                @"INSERT INTO Payments (ReservationId, Amount, PaymentMethod, PaymentDate)
                  VALUES (@resId, @amount, @method, GETDATE())", connection);

            command.Parameters.AddWithValue("@resId", reservationId);
            command.Parameters.AddWithValue("@amount", amount);
            command.Parameters.AddWithValue("@method", paymentMethod);

            connection.Open();
            command.ExecuteNonQuery();
        }

        // GET TOTAL PAID
        public decimal GetTotalPaid(int reservationId)
        {
            using var connection = Database.GetConnection();

            using var command = new SqlCommand(
                "SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE ReservationId = @resId",
                connection);

            command.Parameters.AddWithValue("@resId", reservationId);

            connection.Open();
            return Convert.ToDecimal(command.ExecuteScalar());
        }

        // GET ALL PAYMENTS
        public List<PaymentRecord> GetAllPayments()
        {
            var payments = new List<PaymentRecord>();

            using var connection = Database.GetConnection();

            using var command = new SqlCommand(
                @"SELECT p.PaymentId, p.ReservationId, g.Name AS GuestName,
                         p.Amount, p.PaymentMethod, p.PaymentDate
                  FROM Payments p
                  JOIN Reservations r ON p.ReservationId = r.ReservationId
                  JOIN Guests g ON r.GuestId = g.GuestId
                  ORDER BY p.PaymentDate DESC", connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                payments.Add(new PaymentRecord
                {
                    PaymentId = reader.GetInt32(0),
                    ReservationId = reader.GetInt32(1),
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
