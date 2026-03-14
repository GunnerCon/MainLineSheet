using DocumentFormat.OpenXml.Office2010.Excel;
using MainLineSheet.Data;
using MainLineSheet.DTOs;
using MainLineSheet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Org.BouncyCastle.Utilities.Collections;

namespace MainLineSheet.Services
{
    public class HistoryStatusService
    {
        private readonly AppDBContext _context;

        public HistoryStatusService(AppDBContext context)
        {
            _context = context;
        }

        public async Task<HistoryStatus> CreateAsync(int accountId,int id,string newStatus,string type)
        {
                var history = new HistoryStatus
                {
                    Type = type,
                    Status = newStatus,
                    MonitorLineId = type == "MonitorLine" ? id : (int?)null,
                    KaraMonitorLineId = type == "KaraMonitorLine" ? id : (int?)null,
                    APTId = type == "APT" ? id : (int?)null,
                    ChangeAt = DateTime.UtcNow,
                    AccountId = accountId
                };

            _context.HistoryStatuses.Add(history);
            await _context.SaveChangesAsync();
            return history;
        }

        public async Task<HistoryStatus?> GetByIdAsync(int id)
        {
            return await _context.HistoryStatuses.FindAsync(id);
        }

        public async Task<bool> DeleteByIdAsync(int id)
        {
            var existing = await _context.HistoryStatuses.FindAsync(id);
            if (existing == null) return false;

            _context.HistoryStatuses.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteBySheetAsync(string type, int sheetId)
        {
            IQueryable<HistoryStatus> query = _context.HistoryStatuses;

            if (type.Equals("MonitorLine", StringComparison.OrdinalIgnoreCase))
                query = query.Where(h => h.MonitorLineId == sheetId);
            else if (type.Equals("KaraMonitorLine", StringComparison.OrdinalIgnoreCase))
                query = query.Where(h => h.KaraMonitorLineId == sheetId);
            else if (type.Equals("APT", StringComparison.OrdinalIgnoreCase))
                query = query.Where(h => h.APTId == sheetId);
            else
                return false;

            var histories = await query.ToListAsync();
            if (!histories.Any()) return false;

            _context.HistoryStatuses.RemoveRange(histories);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
