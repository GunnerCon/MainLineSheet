using Microsoft.EntityFrameworkCore;
using MainLineSheet.Data;
using MainLineSheet.Models;


namespace MainLineSheet.Services
{
    public class InspectionOrderInfoService
    {
        private readonly MySqlDbContext _context;

        public InspectionOrderInfoService(MySqlDbContext context)
        {
            _context = context;
        }

        // Lấy dữ liệu theo Barcode
        public async Task<InspectionOrderInfo?> GetByBarcodeAsync(string barcode)
        {
            var result = await _context.InspectionOrderInfos
                .FirstOrDefaultAsync(x => x.BAR_CODE == barcode && x.INSPECTION_RESULT == 1);

            return result;
        }
    }
}