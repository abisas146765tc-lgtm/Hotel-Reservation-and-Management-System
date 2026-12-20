using System;
using System.Collections.Generic;
using Hotel_Reservation_and_Management_System.Interface;
using Hotel_Reservation_and_Management_System.Models;
using Microsoft.Data.SqlClient;

namespace Hotel_Reservation_and_Management_System.Data
{
    public class BillRepository : IBillRepository
    {
        // GET ALL BILLS
        public List<Bill> GetAllBill()
        {
            List<Bill> bills = new();

            using var connection = Database.GetConnection();
            string query = "SELECT * FROM Bills";
            using var command = new SqlCommand(query, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                bills.Add(MapBill(reader));
            }

            return bills;
        }

        // GET BILL BY ID
        public Bill GetById(int id)
        {
            using var connection = Database.GetConnection();
            string query = "SELECT * FROM Bills WHERE BillId = @id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapBill(reader);
            }

            return null!;
        }

        // GET BILL BY RESERVATION ID
        public Bill GetByReservationId(int reservationId)
        {
            using var connection = Database.GetConnection();
            string query = "SELECT * FROM Bills WHERE ReservationId = @reservationId";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@reservationId", reservationId);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapBill(reader);
            }

            return null!;
        }

        // CREATE BILL
        public void CreateBill(Bill bill)
        {
            using var connection = Database.GetConnection();
            string query = @"
                INSERT INTO Bills (ReservationId, BillDate, Subtotal, Tax, TotalAmount)
                VALUES (@reservationId, @billDate, @subtotal, @tax, @totalAmount)";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@reservationId", bill.ReservationId);
            command.Parameters.AddWithValue("@billDate", bill.BillDate);
            command.Parameters.AddWithValue("@subtotal", bill.Subtotal);
            command.Parameters.AddWithValue("@tax", bill.Tax);
            command.Parameters.AddWithValue("@totalAmount", bill.TotalAmount);

            connection.Open();
            command.ExecuteNonQuery();
        }

        // UPDATE BILL
        public void UpdateBill(Bill bill)
        {
            using var connection = Database.GetConnection();
            string query = @"
                UPDATE Bills
                SET ReservationId = @reservationId,
                    BillDate = @billDate,
                    Subtotal = @subtotal,
                    Tax = @tax,
                    TotalAmount = @totalAmount
                WHERE BillId = @id";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@reservationId", bill.ReservationId);
            command.Parameters.AddWithValue("@billDate", bill.BillDate);
            command.Parameters.AddWithValue("@subtotal", bill.Subtotal);
            command.Parameters.AddWithValue("@tax", bill.Tax);
            command.Parameters.AddWithValue("@totalAmount", bill.TotalAmount);
            command.Parameters.AddWithValue("@id", bill.BillId);

            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                throw new Exception("Bill was not found.");
            }
        }

        // MAP DATABASE RECORD TO BILL OBJECT
        private Bill MapBill(SqlDataReader reader)
        {
            return new Bill
            {
                BillId = Convert.ToInt32(reader["BillId"]),
                ReservationId = Convert.ToInt32(reader["ReservationId"]),
                BillDate = Convert.ToDateTime(reader["BillDate"]),
                Subtotal = Convert.ToDecimal(reader["Subtotal"]),
                Discount = reader.GetDecimal(reader.GetOrdinal("Discount")),
                Tax = Convert.ToDecimal(reader["Tax"]),
                TotalAmount = Convert.ToDecimal(reader["TotalAmount"])
            };
        }
    }
}
