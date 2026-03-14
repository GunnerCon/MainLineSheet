namespace MainLineSheet.DTOs
{
	public class HistoryStatusCreateDto
	{
		public string Type { get; set; }          // loại sheet: "MonitorLine", "KaraMonitorLine", "APT"
		public string Status { get; set; }        // trạng thái mới
		public int? MonitorLineId { get; set; }   // Id của MonitorLine (nếu có)
		public int? KaraMonitorLineId { get; set; }
		public int? APTId { get; set; }
	}
}
