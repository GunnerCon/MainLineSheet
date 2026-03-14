using System;

namespace MainLineSheet.Models
{
	public class InspectionOrderInfo
	{
		public string MAIN_PO { get; set; }
		public string BAR_CODE { get; set; }   // PK
		public string SEC_PN { get; set; }
		public string UN_CODE { get; set; }
		public string FIXTURE_ID { get; set; }
		public int EEPROM_RESULT { get; set; }
		public int INSPECTION_RESULT { get; set; }
		public string IP_ADDRESS { get; set; }
		public int MACHINE_NO { get; set; }
		public int EEOROM_TIME { get; set; }
		public int INSPECTION_TIME { get; set; }
		public int FIRST_RUNNING { get; set; }
		public int LAST_RUNNING { get; set; }
		public int TEST_MODE_TYPE { get; set; }
		public int REPORT { get; set; }
		public int LAST_DEFECT_CODE { get; set; }
		public string LAST_DEFECT_NAME { get; set; }
		public int DEFECT_CODE1 { get; set; }
		public int DEFECT_CODE2 { get; set; }
		public int DEFECT_CODE3 { get; set; }
		public string PANEL_TYPE { get; set; }
		public string LOCAL_SET { get; set; }
		public string BASIC_MODEL { get; set; }
		public string SERVICE_MODEL { get; set; }
		public string FRONT_COLOR { get; set; }
		public string CHANNEL_TABLE { get; set; }
		public string TUNER { get; set; }
		public string PANEL_TYPE_SPEC { get; set; }
		public string LOCAL_SET_SPEC { get; set; }
		public string BASIC_MODEL_SPEC { get; set; }
		public string SERVICE_MODEL_SPEC { get; set; }
		public string FRONT_COLOR_SPEC { get; set; }
		public string CHANNEL_TABLE_SPEC { get; set; }
		public string TUNER_SPEC { get; set; }
		public string MAIN_VERSION { get; set; }
		public string SUB_VERSION1 { get; set; }
		public string SUB_VERSION2 { get; set; }
		public string SUB_VERSION3 { get; set; }
		public string EMANUAL_VERSION { get; set; }
		public string TCONDATA_VERSION { get; set; }
		public string MAIN_VERSION_SPEC { get; set; }
		public string SUB_VERSION_SPEC { get; set; }
		public string EMANUAL_VERSION_SPEC { get; set; }
		public string TCONDATA_VERSION_SPEC { get; set; }
		public int EEPROM_MAKE_TYPE { get; set; }
		public int ORDER1 { get; set; }
		public int ORDER2 { get; set; }
		public int ORDER3 { get; set; }
		public string CHASIS_OPTION { get; set; }
		public string FIRST_CONDITION { get; set; }
		public string VALUE { get; set; }
		public string SPEC { get; set; }
		public string FANET { get; set; }
		public string PCB { get; set; }
		public string PROGRAM_VERSION { get; set; }
		public DateTime INSP_DATE { get; set; } // PK
	}
}