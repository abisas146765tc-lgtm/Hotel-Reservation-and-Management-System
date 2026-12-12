using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models
{
    public class Guest
    {
        private int guestId { get; set; }
        private string name { get; set; } = "";
        private string email { get; set; } = "";
        private string phone { get; set; } = "";
        private string idNumber { get; set; } = "";
        private string classification { get; set; } = "";

        public int GuestId 
        { 
            get { return guestId; }
            set { guestId = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }
        public string IdNumber
        {
            get { return idNumber; }
            set { idNumber = value; }
        }
        public string Classification
        {
            get { return classification; }
            set { classification = value; }
        }
    }
}
