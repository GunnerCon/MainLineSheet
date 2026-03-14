using System;

namespace MainLineSheet.Models
{
    public class Inspection
    {
        public int id { get; set; }

        public string source_file { get; set; }
        public string ip { get; set; }
        public string epass { get; set; }
        public string sw_version { get; set; }
        public string? sw_version2 { get; set; }
        public string insp_result { get; set; } // enum('OK','NG','UNKNOWN') ánh xạ thành string
        public DateTime insp_datetime { get; set; }
        public DateTime inserted_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}