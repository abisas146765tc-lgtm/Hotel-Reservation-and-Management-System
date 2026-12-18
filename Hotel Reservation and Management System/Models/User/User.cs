using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Reservation_and_Management_System.Models.User
{
    public abstract class User
    {
        public int UserId { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime? Birthday { get; set; }
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public string FullName
        {
            get
            {
                return string.Join(" ",
                    new[] { FirstName, MiddleName, LastName }
                    .Where(name => !string.IsNullOrWhiteSpace(name)));
            }
        }
    }
}
