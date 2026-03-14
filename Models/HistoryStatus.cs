using System;

namespace MainLineSheet.Models
{
    public class HistoryStatus
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public int? MonitorLineId { get; set; }
        public int? KaraMonitorLineId { get; set; }
        public int? APTId { get; set; }
        public DateTime ChangeAt { get; set; }
        public int AccountId { get; set; }


        public Account Account { get; set; }
        public MonitorLine MonitorLine { get; set; }
        public KaraMonitorLine KaraMonitorLine { get; set; }
        public APT APT { get; set; }
    }
}