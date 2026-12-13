using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models
{
    public class Bill
    {
        int BillId { get; set; }
        int ReservationId { get; set; }
        DateTime BillDate { get; set; }
        decimal Subtotal { get; set; }
        decimal Tax { get; set; }
        decimal TotalAmount { get; set; }
    }
}
