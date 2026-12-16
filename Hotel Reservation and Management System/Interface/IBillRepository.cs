using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System.Interface
{
    public interface IBillRepository
    {
        List<Bill> GetAllBill();
        Bill GetById(int id);
        Bill GetByReservationId(int reservationId);
        void CreateBill(Bill bill);
        void UpdateBill(Bill bill);
    }
}
