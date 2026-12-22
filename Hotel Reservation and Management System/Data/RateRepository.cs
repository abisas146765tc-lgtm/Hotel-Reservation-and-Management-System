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

        // SEARCH RATE PLANS (partial match)
        public List<RatePlan> Search(string keyword)
        {
            List<RatePlan> ratePlans = new();

            using var connection = Database.GetConnection();

            string query = @"
                SELECT * FROM RatePlans
                WHERE RoomType LIKE @keyword
                   OR Season LIKE @keyword
                   OR Status LIKE @keyword
                   OR Description LIKE @keyword";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                ratePlans.Add(MapRatePlan(reader));
            }

            return ratePlans;
        }

        // GET ACTIVE RATE PLAN FOR A ROOM TYPE ON A SPECIFIC DATE
        // Seasonal/non-Regular plans take priority over Regular; newest RateId wins ties.
        public RatePlan? GetActiveRate(string roomType, DateTime date)
        {
            using var connection = Database.GetConnection();

            string query = @"
                SELECT TOP 1 * FROM RatePlans
                WHERE RoomType = @roomType
                  AND Status = 'Active'
                  AND CAST(@date AS DATE) BETWEEN CAST(EffectiveFrom AS DATE) AND CAST(EffectiveTo AS DATE)
                ORDER BY
                    CASE WHEN Season = 'Regular' THEN 1 ELSE 0 END,
                    RateId DESC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@roomType", roomType);
            command.Parameters.AddWithValue("@date", date.Date);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapRatePlan(reader);
            }

            return null;
        }

        // CALCULATE TOTAL ROOM CHARGE ACROSS A STAY USING ACTIVE RATE PLANS
        // Applies WeekendSurcharge (%) on Saturday and Sunday nights.
        // Returns null if any night has no active rate plan configured.
        public decimal? CalculateStayTotal(string roomType, DateTime checkIn, DateTime checkOut)
        {
            DateTime start = checkIn.Date;
            DateTime end = checkOut.Date <= start ? start.AddDays(1) : checkOut.Date;

            var activePlans = GetByRoomType(roomType)
                .Where(p => p.Status == RateStatus.Active)
                .ToList();

            decimal total = 0m;
            for (DateTime night = start; night < end; night = night.AddDays(1))
            {
                var plan = activePlans
                    .Where(p => night >= p.EffectiveFrom.Date && night <= p.EffectiveTo.Date)
                    .OrderBy(p => string.Equals(p.Season, "Regular", StringComparison.OrdinalIgnoreCase) ? 1 : 0)
                    .ThenByDescending(p => p.RateId)
                    .FirstOrDefault();

                if (plan == null)
                    return null;

                total += GetNightlyRate(plan, night);
            }

            return total;
        }

        // Compute the effective rate for a single night from a RatePlan.
        public static decimal GetNightlyRate(RatePlan plan, DateTime night)
        {
            bool isWeekend = night.DayOfWeek == DayOfWeek.Saturday || night.DayOfWeek == DayOfWeek.Sunday;
            decimal rate = isWeekend
                ? plan.BaseRate * (1m + plan.WeekendSurcharge / 100m)
                : plan.BaseRate;

            return Math.Round(rate, 2, MidpointRounding.AwayFromZero);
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