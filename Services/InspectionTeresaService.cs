using MainLineSheet.Data;
using MainLineSheet.Models;
using Microsoft.EntityFrameworkCore;

public class InspectionTeresaService
{
    private readonly MySqlDbContext _context;

    public InspectionTeresaService(MySqlDbContext context)
    {
        _context = context;
    }

    // Lấy theo barcode
    public async Task<InspectionTeresa?> GetByBarcodeAsync(string barcode)
    {
        return await _context.InspectionTeresas
            .FirstOrDefaultAsync(x => x.barcode == barcode);
    }

    // Lấy tất cả
    public async Task<List<InspectionTeresa>> GetAllAsync()
    {
        return await _context.InspectionTeresas.ToListAsync();
    }
}
