using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class InspectionTeresaController : ControllerBase
{
    private readonly InspectionTeresaService _service;

    public InspectionTeresaController(InspectionTeresaService service)
    {
        _service = service;
    }

    [HttpGet("{barcode}")]
    public async Task<IActionResult> GetByBarcode(string barcode)
    {
        var record = await _service.GetByBarcodeAsync(barcode);
        if (record == null)
            return NotFound(new { message = $"Không tìm thấy dữ liệu với barcode = {barcode}" });

        return Ok(record);
    }
}
