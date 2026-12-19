using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel_Reservation_and_Management_System.Models.User;

namespace Hotel_Reservation_and_Management_System.Interface
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();

        User? GetById(int userId);
        List<User> Search(string keyyword);
        User? Authenticate(string username, string password);
        void Add(User user, string password);
        void Update(User user);
        void Deactivate(int userId);
    }
}
    