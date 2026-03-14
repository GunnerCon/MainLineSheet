using System.Threading.Tasks;
using MainLineSheet.Data;
using MainLineSheet.Services;
using Microsoft.AspNetCore.Mvc;


namespace MainLineSheet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InspectionOrderInfoController : ControllerBase
    {
        private readonly InspectionOrderInfoService _service;
        public InspectionOrderInfoController(InspectionOrderInfoService service)
        {
            _service = service;
        }

        [HttpGet("{barcode}")] 
        public async Task<IActionResult> GetByBarcode(string barcode) 
        {
            var record = await _service.GetByBarcodeAsync(barcode); 
            if (record == null) 
            { 
                return NotFound(new { message = $"Không tìm thấy dữ liệu với BAR_CODE = {barcode}" }); 
            }
            return Ok(record);
        }
    }
}