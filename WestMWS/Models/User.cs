using System;

namespace WestMWS.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string UserRole { get; set; } // ADMIN or TECHNICIAN
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}