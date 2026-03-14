using System;

namespace MainLineSheet.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // {Worker, QC, ENG, Manager, Korea_Manager}
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; } // Trạng thái hoạt động của tài khoản
        public DateTime CreatedAt { get; set; }
    }
}