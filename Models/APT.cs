using System;

namespace MainLineSheet.Models
{
    public class APT
    {
        public int Id { get; set; }
        public string WorkOrder { get; set; }
        public string PBACode { get; set; }
        public string PCBCode { get; set; }
        public string NameMain { get; set; }
        public string SONameSub { get; set; }
        public string SM1NameSub { get; set; }
        public string SM2NameSub { get; set; }
        public string NameTcom { get; set; }
        public string FWName {  get; set; }
        public string StoreDemo { get; set; }
        public string PanelType { get; set; }
        public string LocalSet { get; set; }
        public string SWName { get; set; }
        public string BomModel { get; set; }
        public string ChanelTab { get; set; }
        public string Tuner {  get; set; }
        public string CellAuto { get; set; }
        public string FrontColor { get; set; }
        public string Spec {  get; set; }
        public string ProgramVision { get; set; }
        public int AccountId { get; set; }
        public string Status { get; set; }
        public DateTime CreateAt { get; set; }

        public Account Account { get; set; }
    }
}