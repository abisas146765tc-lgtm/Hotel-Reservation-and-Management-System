using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models
{
    public class RatePlan
    {
        int RateId { get; set; }
        string PlanName { get; set; } = "";
        string RoomType { get; set; } = "";
        decimal Price { get; set; }
        string Description { get; set; } = "";

    }
}
