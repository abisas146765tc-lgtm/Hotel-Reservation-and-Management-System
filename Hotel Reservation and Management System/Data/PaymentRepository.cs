using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;
using Hotel_Reservation_and_Management_System.Models.payment;
using Microsoft.Data.SqlClient;
using System.Data;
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
            var amountParameter =
                 command.Parameters.Add("@amount", SqlDbType.Decimal);
            amountParameter.Precision = 10;
            amountParameter.Scale = 2;
            amountParameter.Value = amount;
            command.Parameters.Add(
                "@method", SqlDbType.NVarChar, 50).Value =
                paymentMethod.Trim();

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

        // RECORD BILL AND PAYMENT TOGETHER
        public void RecordPayment(Bill bill, decimal amount, string paymentMethod)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction(
                IsolationLevel.Serializable);

            try
            {
                // Check whether a bill already exists for this reservation
                string billQuery = @"
            SELECT BillId
            FROM Bills
            WHERE ReservationId = @reservationId";

                int billId;

                using (var command = new SqlCommand(
                    billQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue(
                        "@reservationId", bill.ReservationId);

                    object? result = command.ExecuteScalar();

                    if (result != null)
                    {
                        // Update existing bill
                        billId = Convert.ToInt32(result);

                        string updateBill = @"
                        UPDATE Bills
                        SET BillDate = @billDate,
                            Subtotal = @subtotal,
                            Discount = @discount,
                            Tax = @tax,
                            TotalAmount = @totalAmount
                        WHERE BillId = @billId";

                        using var updateCommand = new SqlCommand(
                            updateBill, connection, transaction);

                        updateCommand.Parameters.AddWithValue("@billDate", bill.BillDate);
                        updateCommand.Parameters.AddWithValue("@subtotal", bill.Subtotal);
                        updateCommand.Parameters.AddWithValue("@discount", bill.Discount);
                        updateCommand.Parameters.AddWithValue("@tax", bill.Tax);
                        updateCommand.Parameters.AddWithValue("@totalAmount", bill.TotalAmount);
                        updateCommand.Parameters.AddWithValue("@billId", billId);

                        updateCommand.ExecuteNonQuery();
                    }
                    else
                    {
                        // Create new bill
                        string insertBill = @"
                            INSERT INTO Bills
                            (ReservationId, BillDate, Subtotal, Discount, Tax, TotalAmount)
                            OUTPUT INSERTED.BillId
                            VALUES
                            (@reservationId, @billDate, @subtotal, @discount, @tax, @totalAmount)";

                        using var insertCommand = new SqlCommand(
                            insertBill, connection, transaction);

                        insertCommand.Parameters.AddWithValue("@reservationId", bill.ReservationId);
                        insertCommand.Parameters.AddWithValue("@billDate", bill.BillDate);
                        insertCommand.Parameters.AddWithValue("@subtotal", bill.Subtotal);
                        insertCommand.Parameters.AddWithValue("@discount", bill.Discount);
                        insertCommand.Parameters.AddWithValue("@tax", bill.Tax);
                        insertCommand.Parameters.AddWithValue("@totalAmount", bill.TotalAmount);

                        billId = Convert.ToInt32(insertCommand.ExecuteScalar());
                    }
                }

                // Check how much has already been paid
                string paidQuery = @"
            SELECT ISNULL(SUM(Amount), 0)
            FROM Payments
            WHERE ReservationId = @reservationId";

                decimal totalPaid;

                using (var command = new SqlCommand(
                    paidQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue(
                        "@reservationId", bill.ReservationId);

                    totalPaid = Convert.ToDecimal(command.ExecuteScalar());
                }

                decimal balance = bill.TotalAmount - totalPaid;

                if (amount <= 0 || amount > balance)
                {
                    throw new Exception(
                        $"Invalid payment amount. Outstanding balance: {balance:C}");
                }

                // Insert payment record
                string paymentQuery = @"
            INSERT INTO Payments
            (ReservationId, Amount, PaymentMethod, PaymentDate)
            VALUES
            (@reservationId, @amount, @paymentMethod, GETDATE())";

                using (var command = new SqlCommand(
                    paymentQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@reservationId", bill.ReservationId);
                    command.Parameters.AddWithValue("@amount", amount);
                    command.Parameters.AddWithValue("@paymentMethod", paymentMethod);

                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
