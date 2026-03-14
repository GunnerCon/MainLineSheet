using MainLineSheet.Data;
using MainLineSheet.Models;
using Microsoft.EntityFrameworkCore;
using MainLineSheet.DTOs;

namespace MainLineSheet.Services
{
    public class KaraMonitorLineService
    {
        private readonly AppDBContext _context;
        private readonly HistoryStatusService _historyStatusService;
        private readonly InspectionTeresaService _inspectionTeresaService;

        public KaraMonitorLineService(AppDBContext context, 
                                      HistoryStatusService historyStatusService,
                                      InspectionTeresaService inspectionTeresaService)
        {
            _context = context;
            _historyStatusService = historyStatusService;
            _inspectionTeresaService = inspectionTeresaService;
        }

        public async Task<List<KaraMonitorLine>> GetAllAsync()
        {
            return await _context.KaraMonitorLines.ToListAsync();
        }

        public async Task<KaraMonitorLine?> GetByIdAsync(int id)
        {
            return await _context.KaraMonitorLines.FindAsync(id);
        }

        public async Task<KaraMonitorLine> CreateAsync(KaraMonitorLineCreateDto dto, int accountId) 
        {
            var result = await _inspectionTeresaService.GetByBarcodeAsync(dto.Barcode);

            var line = new KaraMonitorLine 
            { 
                WorkOrder = "",
                ProgramVision ="" , 
                PBACode ="",
                PCBCode = "",
                NameMain = result.version,
                DRMK1 = "",
                DRMK2 = "", 
                JIG1 = "", 
                JIG2 ="", 
                Status = "pending",
                CreateAt = TimeHelper.NowVietnam(),
                AccountId = accountId };
            
            _context.KaraMonitorLines.Add(line); 
            await _context.SaveChangesAsync();
            return line; 
        }

        public async Task<KaraMonitorLine?> UpdateAsync(int id, KaraMonitorLine line)
        {
            var existing = await _context.KaraMonitorLines.FindAsync(id);
            if (existing == null) return null;

            existing.WorkOrder = line.WorkOrder;
            existing.ProgramVision = line.ProgramVision;
            existing.PBACode = line.PBACode;
            existing.PCBCode = line.PCBCode;
            existing.NameMain = line.NameMain;
            existing.DRMK1 = line.DRMK1;
            existing.DRMK2 = line.DRMK2;
            existing.JIG1 = line.JIG1;
            existing.JIG2 = line.JIG2;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<KaraMonitorLine?> UpdateStatusAsync(int id, string status)
        {
            var kara = await _context.KaraMonitorLines.FindAsync(id);
            if (kara == null) return null;

            kara.Status = status;
            await _context.SaveChangesAsync();
            return kara;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.KaraMonitorLines.FindAsync(id);
            if (existing == null) return false;

            var historyStatus = await _historyStatusService.DeleteBySheetAsync("KaraMonitorLine", id);
            if (historyStatus == false) return false;

            _context.KaraMonitorLines.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
