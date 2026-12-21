using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models.Report
{
    public class ReportSummary
    {
        private decimal totalRevenue;
        private int totalBookings;
        private int totalRooms;
        private int occupiedRooms;
        private int availableRooms;

        public decimal TotalRevenue
        {
            get { return totalRevenue; }
            set { totalRevenue = value; }
        }

        public int TotalBookings
        {
            get { return totalBookings; }
            set { totalBookings = value; }
        }

        public int TotalRooms
        {
            get { return totalRooms; }
            set { totalRooms = value; }
        }

        public int OccupiedRooms
        {
            get { return occupiedRooms; }
            set { occupiedRooms = value; }
        }

        public int AvailableRooms
        {
            get { return availableRooms; }
            set { availableRooms = value; }
        }

        // Calculated property (not stored in the database).
        public double OccupancyRate
        {
            get
            {
                if (TotalRooms == 0)
                    return 0;

                return OccupiedRooms * 100.0 / TotalRooms;
            }
        }
    }
}
