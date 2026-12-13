using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System.Interface
{
    public interface IReservationRepository
    {

        List<Reservation> GetAllReservation();
        Reservation GetbyID(int id);
        List<Reservation> Search(string keyword);
        void Add(Reservation reservation);
        void Update(Reservation reservation);
        void Cancel(int id);
    }
}
