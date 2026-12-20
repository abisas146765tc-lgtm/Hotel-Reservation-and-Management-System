using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel_Reservation_and_Management_System.Models.payment;

namespace Hotel_Reservation_and_Management_System.Interface
{
    public interface IPaymentRepository
    {
        void AddPayment(int reservationId, decimal amount, string paymentMethod);

        decimal GetTotalPaid(int reservationId);

        List<PaymentRecord> GetAllPayments();
    }
}
