using System;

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
        public int ReservationID { get; set; }
        public int GuestID { get; set; }
        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public decimal TotalAmount { get; set; }
        public string? PromoCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public ReservationStatus Status { get; set; }

        // Helpful display fields when joining Guests & Rooms for Check-In / Check-Out grids
        public string GuestName { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
    }
}
