using Hotel_Reservation_and_Management_System.Data;
using Hotel_Reservation_and_Management_System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Configuration
{
    public class RepositoryFactory
    {
        public static IRoomRepository CreateRoomRepository()
        {
            return new RoomRepository(); //Creates a RoomRepository object and returns it as an IRoomRepository interface
        }

        public static IGuestRepository CreateGuestRepository()
        {
            return new GuestRepository();
        }

        public static IBillRepository CreateBillRepository()
        {
            return new BillRepository();
        }
        public static IRateRepository CreateRateRepository()
        {
            return new RateRepository();
        }
        public static IUserRepository CreateUserRepository()
        {
            return new UserRepository();
        }
        public static IPaymentRepository CreatePaymentRepository()
        {
            return new PaymentRepository();
        }
        public static IReportRepository CreateReportRepository()
        {
            return new ReportRepository();
        }
    }
}
