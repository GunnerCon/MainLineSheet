using MainLineSheet.Data;
using Microsoft.EntityFrameworkCore;
using MainLineSheet.Models;

public class InspectionService
{
    private readonly MySqlDbContext2 _context;

    public InspectionService(MySqlDbContext2 context)
    {
        _context = context;
    }

    public async Task<Inspection?> GetByIdAsync(int id)
    {
        return await _context.Inspections.FirstOrDefaultAsync(x => x.id == id);
    }

    public async Task<Inspection> GetByBarcodeAsync(string epass)
    {
        return await _context.Inspections
            .FirstOrDefaultAsync(x => x.epass == epass);
    }
}
