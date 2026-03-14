using System;
using DocumentFormat.OpenXml.Drawing;

namespace MainLineSheet.Models
{
    public class MonitorLine
    {
        public int Id { get; set; }
        public string WorkOrder { get; set; }
        public string ProgramVision { get; set; }
        public string PBACode { get; set; }
        public string PCBCode { get; set; }
        public string NameMain { get; set; }
        public string NameMain2 { get; set; }
        public string DRM1 { get; set; }
        public string DRM2 { get; set; }
        public string Digital1 { get; set; }
        public string Digital2 { get; set; }
        public string JIG1 { get; set; }
        public string JIG2 { get; set; }
        public int AccountId { get; set; }
        public string Status { get; set; }
        public DateTime CreateAt { get; set; }

        public Account Account { get; set; }
    }
}