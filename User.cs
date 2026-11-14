using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public bool UserRole { get; set; }
        //UserRole = true;  // Admin
        //UserRole = false; // Normal User
        public bool IsBanned { get; set; }
    }
}
