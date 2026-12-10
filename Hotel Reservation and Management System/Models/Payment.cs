using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models
{
    public enum PaymentStatus
    {
        Pending,
        Completed,
        Failed
    }
    public class Payment
    {
        int PaymentId { get; set; }
        int BillId { get; set; }
        decimal Amount { get; set; }
        DateTime PaymentDate { get; set; }
        string PaymentMethod { get; set; } = "";
        PaymentStatus status { get; set; }
    }
}
