using System;
using MainLineSheet.Models;

namespace MainLineSheet.Models
{
    public class UserSession
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string Token { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string? DeviceInfo { get; set; } // nếu muốn phân biệt thiết bị
        public Account Account { get; set; } // navigation property
    }
}
