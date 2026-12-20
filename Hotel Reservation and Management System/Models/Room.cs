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
        private int roomId;
        private string roomNumber = "";
        private string roomType = "";
        private RoomStatus status;
        private int maxOccupancy;
        private string? description; 


        public int RoomId
        {
            get { return roomId; }
            set { roomId = value; }
        }
        public string RoomNumber
        {
            get { return roomNumber; }
            set { roomNumber = value; }
        }
        public string RoomType
        {
            get { return roomType; }
            set { roomType = value; }
        }
        public RoomStatus Status
        {
            get { return status; }
            set { status = value; }
        }
        public int MaxOccupancy
        {
            get { return maxOccupancy; }
            set { maxOccupancy = value; }
        }

        public string? Description
        {
            get { return description; }
            set { description = value; }
        }

    }
}
