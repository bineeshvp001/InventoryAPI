using InventoryAPI.Services.VariantService;
using InventoryShared.Models.DTOs.Variant;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class VariantController : ControllerBase
    {
        private readonly IVariantService _variantService;
        public VariantController(IVariantService variantService)
        {
            _variantService = variantService;
        }
        [HttpPost]
        public async Task<ActionResult> CreateVariant(CreateVariantDto dto, CancellationToken cancellationToken)
        {
            var result = await _variantService.CreateVariantAsync(dto, cancellationToken);
            if (!result) return BadRequest("Variant already exists for this product");
            return Ok("Variant created successfully");
        }
        [HttpPatch]
        public async Task<ActionResult> UpdateVariant(int id, UpdateVariantDto dto, CancellationToken cancellationToken)
        {
            var result = await _variantService.UpdateVariantAsync(id, dto, cancellationToken);
            if (!result) return BadRequest("Variant Updated failed");
            return Ok("Variant Updated successfully");
        }
        [HttpDelete]
        public async Task<ActionResult> DeleteVariant(int id, CancellationToken cancellationToken)
        {
            var result = await _variantService.DeleteVariantAsync(id, cancellationToken);
            if (!result) return BadRequest("Variant Delete failed");
            return Ok("Variant Deleted successfully");
        }
        [HttpGet]
        public async Task<ActionResult> Variant(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var result = await _variantService.GetAllVariantsAsync(pageNumber, pageSize, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult> GetSubVariants(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var result = await _variantService.GetSubVariantsAsync(pageNumber, pageSize, cancellationToken);
            return Ok(result);
        }
    }
}
