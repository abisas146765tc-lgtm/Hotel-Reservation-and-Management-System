using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models
{
    public enum RoomStatus
    {
        Available,
        Occupied,
        Reserved,
        Maintenance
    }
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = "";
        public string RoomType { get; set; } = "";
        public RoomStatus Status { get; set; }
        public int MaxOccupancy { get; set; }
        public string? Description { get; set; } //nullable

    }
}
