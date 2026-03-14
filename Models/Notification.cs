using System;

namespace MainLineSheet.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Message { get; set; }
        public string TypeSheet { get; set; }   // "APT", "MonitorLine", "KaraMonitorLine"
        public int SheetId { get; set; }
        public int AccountId { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; }

        public Account Account { get; set; }
    }
}