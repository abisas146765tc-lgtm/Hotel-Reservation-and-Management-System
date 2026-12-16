using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models
{
    public enum RateStatus
    {
        Active,
        Inactive,
        Expired
    }
    public class RatePlan
    {
        // Private fields
        private int rateId;
        private string roomType = "";
        private string season = "";
        private decimal baseRate;
        private decimal weekendSurcharge;
        private DateTime effectiveFrom;
        private DateTime effectiveTo;
        private RateStatus status = RateStatus.Active;
        private string description = "";

        // Rate ID
        public int RateId
        {
            get { return rateId; }
            set { rateId = value; }
        }

        // Room Type
        public string RoomType
        {
            get { return roomType; }
            set { roomType = value; }
        }

        // Rate Tier / Season
        public string Season
        {
            get { return season; }
            set { season = value; }
        }

        // Base Nightly Rate
        public decimal BaseRate
        {
            get { return baseRate; }
            set { baseRate = value; }
        }

        // Weekend Surcharge Percentage
        public decimal WeekendSurcharge
        {
            get { return weekendSurcharge; }
            set { weekendSurcharge = value; }
        }

        // Effective From
        public DateTime EffectiveFrom
        {
            get { return effectiveFrom; }
            set { effectiveFrom = value; }
        }

        // Effective To
        public DateTime EffectiveTo
        {
            get { return effectiveTo; }
            set { effectiveTo = value; }
        }

        // Rate Status
        public RateStatus Status
        {
            get { return status; }
            set { status = value; }
        }

        // Description
        public string Description
        {
            get { return description; }
            set { description = value; }
        }
    }
}
    

