using MainLineSheet.Data;
using MainLineSheet.DTOs;
using MainLineSheet.Models;
using Microsoft.EntityFrameworkCore;

namespace MainLineSheet.Services
{
    public class MonitorLineService
    {
        private readonly AppDBContext _context;
        private readonly InspectionService _inspectionService;
        private readonly HistoryStatusService _historyStatusService;

        public MonitorLineService(AppDBContext context, 
                                  InspectionService inspectionService, 
                                  HistoryStatusService historyStatusService)
        {
            _context = context;
            _inspectionService = inspectionService;
            _historyStatusService = historyStatusService;
        }

        // Lấy tất cả MonitorLine kèm thông tin Account
        public async Task<List<MonitorLine>> GetAllAsync()
        {
            return await _context.MonitorLines
                .Include(m => m.Account)
                .ToListAsync();
        }

        // Lấy MonitorLine theo Id
        public async Task<MonitorLine?> GetByIdAsync(int id)
        {
            return await _context.MonitorLines
                .Include(m => m.Account)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        // Tạo mới MonitorLine
        public async Task<MonitorLine> CreateAsync(MonitorLineCreateDto dto, int accountId)
        {
            var result = await _inspectionService.GetByBarcodeAsync(dto.Barcode);

            var line = new MonitorLine
            {
                WorkOrder = "",
                ProgramVision = "",
                PBACode = "",
                PCBCode = "",
                NameMain = result.sw_version,
                NameMain2 =result.sw_version2,
                DRM1 = "",
                DRM2 = "",
                Digital1 = "",
                Digital2 = "",
                JIG1 = "",
                JIG2 = "",
                Status = "pending",
                CreateAt = TimeHelper.NowVietnam(),
                AccountId = accountId
            };

            _context.MonitorLines.Add(line);
            await _context.SaveChangesAsync();
            return line;
        }

        public async Task<MonitorLine?> UpdateStatusAsync(int id, string status)
        {
            var monitor = await _context.MonitorLines.FindAsync(id);
            if (monitor == null) return null;

            monitor.Status = status;
            await _context.SaveChangesAsync();
            return monitor;
        }

        // Cập nhật MonitorLine
        public async Task<MonitorLine?> UpdateAsync(int id, MonitorLine line)
        {
            var existing = await _context.MonitorLines.FindAsync(id);
            if (existing == null) return null;

            existing.WorkOrder = line.WorkOrder;
            existing.ProgramVision = line.ProgramVision;
            existing.PBACode = line.PBACode;
            existing.PCBCode = line.PCBCode;
            existing.NameMain = line.NameMain;
            existing.NameMain2 = line.NameMain2;
            existing.DRM1 = line.DRM1;
            existing.DRM2 = line.DRM2;
            existing.Digital1 = line.Digital1;
            existing.Digital2 = line.Digital2;
            existing.JIG1 = line.JIG1;
            existing.JIG2 = line.JIG2;

            // mới thêm
            existing.AccountId = line.AccountId;
            existing.Status = line.Status;

            await _context.SaveChangesAsync();
            return existing;
        }

        // Xóa MonitorLine
        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.MonitorLines.FindAsync(id);
            if (existing == null) return false;

            _context.MonitorLines.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
