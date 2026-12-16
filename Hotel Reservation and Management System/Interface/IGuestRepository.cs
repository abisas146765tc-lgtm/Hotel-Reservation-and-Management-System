using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System.Interface
{
    public interface IGuestRepository
    {
        List<Guest> GetAllGuests();
        Guest? GetById(int guestId);
        List<Guest> Search(string keyword);
        void Add(Guest guest);
        void Update(Guest guest);
        void Delete(int id);
    }
}
