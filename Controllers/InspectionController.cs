using System.Threading.Tasks;
using MainLineSheet.Data;
using MainLineSheet.Services;
using Microsoft.AspNetCore.Mvc;

namespace MainLineSheet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InspectionController : ControllerBase
    {
        private readonly InspectionService _service;

        public InspectionController(InspectionService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _service.GetByIdAsync(id);
            if (record == null)
                return NotFound(new { message = $"Không tìm thấy dữ liệu với id = {id}" });

            return Ok(record);
        }

        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByEpass(string barcode)
        {
            var records = await _service.GetByBarcodeAsync(barcode);

            if (records == null)
                return NotFound(new { message = $"Không tìm thấy dữ liệu với epass = {barcode}" });

            return Ok(records);
        }

    }
}