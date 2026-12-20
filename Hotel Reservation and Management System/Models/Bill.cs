using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models
{
    public class Bill
    {
        private int billId;
        private int reservationId;
        private DateTime billDate;
        private decimal subtotal;
        private decimal discount;
        private decimal tax;
        private decimal totalAmount;

        public int BillId
        {
            get { return billId; }
            set { billId = value; }
        }

        public int ReservationId
        {
            get { return reservationId; }
            set { reservationId = value; }
        }

        public DateTime BillDate
        {
            get { return billDate; }
            set { billDate = value; }
        }

        public decimal Subtotal
        {
            get { return subtotal; }
            set { subtotal = value; }
        }

        public decimal Discount
        {
            get { return discount; }
            set { discount = value; }
        }

        public decimal Tax
        {
            get { return tax; }
            set { tax = value; }
        }

        public decimal TotalAmount
        {
            get { return totalAmount; }
            set { totalAmount = value; }
        }
    }
}
