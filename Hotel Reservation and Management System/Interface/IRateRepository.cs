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
        public List<RatePlan> GetRatePlans();
        public RatePlan? GetById(int id);
        public List<RatePlan> GetByRoomType(string roomType);
        public List<RatePlan> Search(string keyword);
        public RatePlan? GetActiveRate(string roomType, DateTime date);
        public decimal? CalculateStayTotal(string roomType, DateTime checkIn, DateTime checkOut);
        public void AddRatePlan(RatePlan ratePlan);
        public void UpdateRatePlan(RatePlan ratePlan);
        public void DeleteRatePlan(int id);
    }
}
