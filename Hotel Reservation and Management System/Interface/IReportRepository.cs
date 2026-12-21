using Hotel_Reservation_and_Management_System.Models.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Interface
{
    public interface IReportRepository
    {
        ReportSummary GetSummary(DateTime fromDate, DateTime toDate);

        List<ReportRow> GetRevenueReport(DateTime fromDate, DateTime toDate, string roomType, string keyword);

        List<ReportRow> GetReservationReport(DateTime fromDate, DateTime toDate, string roomType, string status, string keyword);

        List<ReportRow> GetOccupancyReport(string roomType, string keyword);

        List<string> GetRoomTypes();
    }
}

