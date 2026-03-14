using DocumentFormat.OpenXml.Office2021.Excel.RichDataWebImage;
using MainLineSheet.Data;
using MainLineSheet.DTOs;
using MainLineSheet.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace MainLineSheet.Services
{
    public class APTService
    {
        private readonly AppDBContext _context;
        private readonly InspectionOrderInfoService _inspectionOrderInfoService;
        private readonly HistoryStatusService _historyStatusService;

        public APTService(AppDBContext context, 
                          InspectionOrderInfoService inspectionOrderInfoService,
                          HistoryStatusService historyStatusService)
        {
            _context = context;
            _inspectionOrderInfoService = inspectionOrderInfoService;
            _historyStatusService = historyStatusService;
        }

        public async Task<List<APT>> GetAllAsync()
        {
            return await _context.APTs.ToListAsync();
        }

        public async Task<APT?> GetByIdAsync(int id)
        {
            return await _context.APTs.FindAsync(id);
        }

        public async Task<APT> CreateAsync(APTCreateDto dto, int accountId) 
        {
            var result = await _inspectionOrderInfoService.GetByBarcodeAsync(dto.Barcode);
            if (result == null)
            {
                return null;
            }
            var apt = new APT
            {
                WorkOrder = "",
                PBACode = result.SEC_PN,
                PCBCode = result.PCB,
                NameMain = result.MAIN_VERSION,
                SONameSub = result.SUB_VERSION3,
                SM1NameSub = result.SUB_VERSION1,
                SM2NameSub = "",
                NameTcom = result.TCONDATA_VERSION,
                FWName = result.EMANUAL_VERSION,
                StoreDemo = result.SUB_VERSION2,
                PanelType = result.PANEL_TYPE,
                LocalSet = result.LOCAL_SET,
                SWName = result.BASIC_MODEL,
                BomModel = "",
                ChanelTab = result.CHANNEL_TABLE,
                Tuner = result.TUNER,
                CellAuto = "",
                FrontColor = result.FRONT_COLOR,
                Spec = result.SPEC,
                ProgramVision = result.PROGRAM_VERSION,
                Status = "pending",
                CreateAt = TimeHelper.NowVietnam(),
                AccountId = accountId
            }; 
            
            _context.APTs.Add(apt); 
            await _context.SaveChangesAsync();
            
            return apt;
        }

        public async Task<APT?> UpdateStatusAsync(int id, string status)
        {
            var apt = await _context.APTs.FindAsync(id);
            if (apt == null) return null;

            apt.Status = status;
            await _context.SaveChangesAsync();
            return apt;
        }

        public async Task<APT?> UpdateAsync(int id, APT apt)
        {
            var existing = await _context.APTs.FindAsync(id);
            if (existing == null) return null;

            existing.WorkOrder = apt.WorkOrder;
            existing.PBACode = apt.PBACode;
            existing.PCBCode = apt.PCBCode;
            existing.NameMain = apt.NameMain;
            existing.SONameSub = apt.SONameSub;
            existing.SM1NameSub = apt.SM1NameSub;
            existing.SM2NameSub = apt.SM2NameSub;
            existing.NameTcom = apt.NameTcom;
            existing.FWName = apt.FWName;
            existing.StoreDemo = apt.StoreDemo;
            existing.PanelType = apt.PanelType;
            existing.LocalSet = apt.LocalSet;
            existing.SWName = apt.SWName;
            existing.BomModel = apt.BomModel;
            existing.ChanelTab = apt.ChanelTab;
            existing.Tuner = apt.Tuner;
            existing.CellAuto = apt.CellAuto;
            existing.FrontColor = apt.FrontColor;
            existing.Spec = apt.Spec;
            existing.ProgramVision = apt.ProgramVision;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.APTs.FindAsync(id);
            if (existing == null) return false;

            var historyStatus = await _historyStatusService.DeleteBySheetAsync("APT", id);
            if (historyStatus ==false) return false;

            _context.APTs.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
