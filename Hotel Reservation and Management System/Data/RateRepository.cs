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
    public class RateRepository : IRateRepository
    {
        // GET ALL RATE PLANS
        public List<RatePlan> GetRatePlans()
        {
            List<RatePlan> ratePlans = new();

            using var connection = Database.GetConnection();

            string query = "SELECT * FROM RatePlans";

            using var command = new SqlCommand(query, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                ratePlans.Add(MapRatePlan(reader));
            }

            return ratePlans;
        }

        // GET RATE PLAN BY ID
        public RatePlan? GetById(int id)
        {
            using var connection = Database.GetConnection();

            string query = "SELECT * FROM RatePlans WHERE RateId = @id";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", id);

            connection.Open();

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapRatePlan(reader);
            }

            return null;
        }

        // GET RATE PLANS BY ROOM TYPE
        public List<RatePlan> GetByRoomType(string roomType)
        {
            List<RatePlan> ratePlans = new();

            using var connection = Database.GetConnection();

            string query = @"
                SELECT * FROM RatePlans
                WHERE RoomType = @roomType";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@roomType", roomType);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                ratePlans.Add(MapRatePlan(reader));
            }

            return ratePlans;
        }

        // ADD RATE PLAN
        public void AddRatePlan(RatePlan ratePlan)
        {
            using var connection = Database.GetConnection();

            string query = @"
                INSERT INTO RatePlans
                (RoomType, Season, BaseRate, WeekendSurcharge,
                 EffectiveFrom, EffectiveTo, Status, Description)
                VALUES
                (@roomType, @season, @baseRate, @weekendSurcharge,
                 @effectiveFrom, @effectiveTo, @status, @description)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@roomType", ratePlan.RoomType);

            command.Parameters.AddWithValue(
                "@season", ratePlan.Season);

            command.Parameters.AddWithValue(
                "@baseRate", ratePlan.BaseRate);

            command.Parameters.AddWithValue(
                "@weekendSurcharge", ratePlan.WeekendSurcharge);

            command.Parameters.AddWithValue(
                "@effectiveFrom", ratePlan.EffectiveFrom);

            command.Parameters.AddWithValue(
                "@effectiveTo", ratePlan.EffectiveTo);

            command.Parameters.AddWithValue(
                "@status", ratePlan.Status.ToString());

            command.Parameters.AddWithValue(
                "@description",
                (object?)ratePlan.Description ?? DBNull.Value);

            connection.Open();

            command.ExecuteNonQuery();
        }

        // UPDATE RATE PLAN
        public void UpdateRatePlan(RatePlan ratePlan)
        {
            using var connection = Database.GetConnection();

            string query = @"
                UPDATE RatePlans
                SET RoomType = @roomType,
                    Season = @season,
                    BaseRate = @baseRate,
                    WeekendSurcharge = @weekendSurcharge,
                    EffectiveFrom = @effectiveFrom,
                    EffectiveTo = @effectiveTo,
                    Status = @status,
                    Description = @description
                WHERE RateId = @rateId";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@roomType", ratePlan.RoomType);

            command.Parameters.AddWithValue(
                "@season", ratePlan.Season);

            command.Parameters.AddWithValue(
                "@baseRate", ratePlan.BaseRate);

            command.Parameters.AddWithValue(
                "@weekendSurcharge", ratePlan.WeekendSurcharge);

            command.Parameters.AddWithValue(
                "@effectiveFrom", ratePlan.EffectiveFrom);

            command.Parameters.AddWithValue(
                "@effectiveTo", ratePlan.EffectiveTo);

            command.Parameters.AddWithValue(
                "@status", ratePlan.Status.ToString());

            command.Parameters.AddWithValue(
                "@description",
                (object?)ratePlan.Description ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@rateId", ratePlan.RateId);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                throw new Exception("Rate Plan was not found.");
            }
        }

        // DELETE RATE PLAN
        public void DeleteRatePlan(int id)
        {
            using var connection = Database.GetConnection();

            string query = "DELETE FROM RatePlans WHERE RateId = @id";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", id);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                throw new Exception("Rate Plan was not found.");
            }
        }

        // CONVERT DATABASE RECORD TO RATEPLAN OBJECT
        private RatePlan MapRatePlan(SqlDataReader reader)
        {
            return new RatePlan
            {
                RateId = reader.GetInt32(
                    reader.GetOrdinal("RateId")),

                RoomType = reader.GetString(
                    reader.GetOrdinal("RoomType")),

                Season = reader.GetString(
                    reader.GetOrdinal("Season")),

                BaseRate = reader.GetDecimal(
                    reader.GetOrdinal("BaseRate")),

                WeekendSurcharge = reader.GetDecimal(
                    reader.GetOrdinal("WeekendSurcharge")),

                EffectiveFrom = reader.GetDateTime(
                    reader.GetOrdinal("EffectiveFrom")),

                EffectiveTo = reader.GetDateTime(
                    reader.GetOrdinal("EffectiveTo")),

                Status = Enum.Parse<RateStatus>(
                    reader.GetString(
                        reader.GetOrdinal("Status"))),

                Description = reader.IsDBNull(
                    reader.GetOrdinal("Description"))
                    ? ""
                    : reader.GetString(
                        reader.GetOrdinal("Description"))
            };
        }
    }
}