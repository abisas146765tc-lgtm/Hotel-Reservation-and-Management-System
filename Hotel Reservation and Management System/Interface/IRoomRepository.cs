using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System.Interface
{
    public interface IRoomRepository
    {
        List<Room> GetAllRooms();
        Room? GetById(int roomId);
        List<Room> Search(string keyword);
        List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut);

        void AddRoom(Room room);
        void UpdateRoom(Room room);
        void DeleteRoom(int roomId);



    }
}
