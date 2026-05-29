using InventoryAPI.Data;
using InventoryAPI.Models;
using InventoryAPI.Services.VariantMasterService;
using InventoryShared.Models.DTOs.VariantMaster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class VariantMasterController : ControllerBase
    {
        private readonly IVariantMasterService _variantMasterService;
        public VariantMasterController(IVariantMasterService variantMasterService)
        { 
            _variantMasterService = variantMasterService;
        }

        [HttpPost]
        public async Task<ActionResult> CreateVariantMaster(CreateVariantMasterDto dto, CancellationToken cancellationToken)
        {
            var result = await _variantMasterService.CreateVariantMasterAsync(dto, cancellationToken);
            if (!result) return BadRequest("Variant master with this name already exists");
            return Ok("Variant master created successfully");
        }

        [HttpGet]
        public async Task<ActionResult<List<VariantMasterDto>>> GetAllVariantMasters(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var result = await _variantMasterService.GetAllVariantMastersAsync(pageNumber, pageSize, cancellationToken);
            return Ok(result);
        }
        [HttpPatch]
        public async Task<ActionResult> UpdateVariantMaster(int id, UpdateVariantMasterDto dto, CancellationToken cancellationToken)
        {
            var result = await _variantMasterService.UpdateVariantMasterAsync(id, dto, cancellationToken);
            if (!result) return BadRequest("Variant master not Updated");
            return Ok("Variant master updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteVariantMaster(int id, CancellationToken cancellationToken)
        {
           var result = await _variantMasterService.DeleteVariantMasterAsync(id, cancellationToken);
            if (result == false) return BadRequest("Variant master not deleted");
            return Ok("Variant master deleted successfully");
        }
    }
}
