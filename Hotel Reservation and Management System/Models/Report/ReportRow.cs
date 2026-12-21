using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models.Report
{
    public class ReportRow
    {
        private DateTime date;
        private string refNo = "";
        private string category = "";
        private string guestOrRoom = "";
        private string details = "";
        private decimal? amount;
        private string status = "";

        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        public string RefNo
        {
            get { return refNo; }
            set { refNo = value; }
        }

        public string Category
        {
            get { return category; }
            set { category = value; }
        }

        public string GuestOrRoom
        {
            get { return guestOrRoom; }
            set { guestOrRoom = value; }
        }

        public string Details
        {
            get { return details; }
            set { details = value; }
        }

        public decimal? Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }
    }
}
