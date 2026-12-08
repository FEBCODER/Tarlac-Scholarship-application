using System;
using System.ComponentModel;
using scholarship_Application.Enums;

namespace scholarship_Application.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string StudentNumber { get; set; } = "";
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; }

        [Browsable(false)]
        public string Password { get; set; } = "";

        [Browsable(false)]
        public UserRole Role { get; set; }
    }
}
