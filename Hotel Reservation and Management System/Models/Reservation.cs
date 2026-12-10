using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models
{
    public enum ReservationStatus
    {
        Pending,
        Confirmed,
        Cancelled,
        CheckedIn,
        CheckedOut
    }
    public class Reservation
    {
        int ReservationID { get; set; }
        int GuestID { get; set; }
        int RoomID { get; set; }
        DateTime CheckInDate { get; set; }
        DateTime CheckOutDate { get; set; }
        int NumberOfGuests { get; set; }
        ReservationStatus Status { get; set; }
    }
}
