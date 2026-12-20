using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models.payment
{
    public class PaymentRecord
    {
        // Private fields
        private int paymentId;
        private int reservationId;
        private string guestName = string.Empty;
        private decimal amount;
        private DateTime paymentDate;
        private string paymentMethod = string.Empty;

        // Public properties
        public int PaymentId
        {
            get { return paymentId; }
            set { paymentId = value; }
        }

        public int ReservationId
        {
            get { return reservationId; }
            set { reservationId = value; }
        }

        public string GuestName
        {
            get { return guestName; }
            set { guestName = value; }
        }

        public decimal Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        public DateTime PaymentDate
        {
            get { return paymentDate; }
            set { paymentDate = value; }
        }

        public string PaymentMethod
        {
            get { return paymentMethod; }
            set { paymentMethod = value; }
        }
    }
}
