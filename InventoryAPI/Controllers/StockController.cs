using InventoryAPI.Services.StockRepo;
using InventoryShared.Models.DTOs.Stock;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class StockController : ControllerBase
    {
        private readonly IStockService _stockService;
        public StockController(IStockService stockService)
        {
            _stockService = stockService;
        }
        [HttpPost]
        public async Task<ActionResult> AddStock(AddStockDto dto, CancellationToken cancellationToken)
        {
            var result = await _stockService.AddStockAsync(dto, cancellationToken);
            if (!result) return NotFound("SubVariant not found");
            return Ok("Stock added successfully");
        }
        [HttpGet]
        public async Task<ActionResult> GetStock(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var result = await _stockService.GetStockAsync(pageNumber, pageSize, cancellationToken);
            return Ok(result);
        }
        [HttpPatch]
        public async Task<ActionResult> UpdateStock(RemoveStockDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _stockService.RemoveStockAsync(dto, cancellationToken);
                if (!result) return NotFound("Stock not found");
                return Ok("Stock removed successfully");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
