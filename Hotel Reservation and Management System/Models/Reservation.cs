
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
        private int reservationID;
        private int guestID;
        private int roomID;
        private DateTime checkInDate;
        private DateTime checkOutDate;
        private int numberOfGuests;
        private decimal totalAmount;
        private string? promoCode;
        private decimal discountAmount;
        private ReservationStatus status;
        private string guestName = string.Empty;
        private string roomNumber = string.Empty;
        private string roomType = string.Empty;

        public int ReservationID
        {
            get { return reservationID; }
            set { reservationID = value; }
        }

        public int GuestID
        {
            get { return guestID; }
            set { guestID = value; }
        }

        public int RoomID
        {
            get { return roomID; }
            set { roomID = value; }
        }

        public DateTime CheckInDate
        {
            get { return checkInDate; }
            set { checkInDate = value; }
        }

        public DateTime CheckOutDate
        {
            get { return checkOutDate; }
            set { checkOutDate = value; }
        }

        public int NumberOfGuests
        {
            get { return numberOfGuests; }
            set { numberOfGuests = value; }
        }

        public decimal TotalAmount
        {
            get { return totalAmount; }
            set { totalAmount = value; }
        }

        public string? PromoCode
        {
            get { return promoCode; }
            set { promoCode = value; }
        }

        public decimal DiscountAmount
        {
            get { return discountAmount; }
            set { discountAmount = value; }
        }

        public ReservationStatus Status
        {
            get { return status; }
            set { status = value; }
        }

        public string GuestName
        {
            get { return guestName; }
            set { guestName = value; }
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
    }
}
