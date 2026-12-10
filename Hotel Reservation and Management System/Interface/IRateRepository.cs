using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel_Reservation_and_Management_System.Models;

namespace Hotel_Reservation_and_Management_System.Interface
{
    public interface IRateRepository
    {
        List<RatePlan> GetRatePlans();
        RatePlan GetById(int id);
        List<RatePlan> GetByRoomType(string roomType);
        void AddRatePlan(RatePlan ratePlan);
        void UpdateRatePlan(RatePlan ratePlan);
        void DeleteRatePlan(int id);
    }
}
