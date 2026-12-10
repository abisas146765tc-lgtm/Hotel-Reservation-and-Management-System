using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System.Interface
{
    public interface IPaymentRepository
    {
        List<Payment> GetPaymentByBill(int billId);
        void AddPayment(Payment payment);
        decimal GetTotalPayments(int billId);
    }
}
