using Microsoft.AspNetCore.Mvc;
using StoreInventory.Api.Models;
using StoreInventory.Api.Services;

namespace StoreInventory.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Inventory>>> GetAll(int page = 1, int pageSize = 10)
        {
            var inventories = await _inventoryService.GetAllAsync(page, pageSize);
            return Ok(inventories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Inventory>> GetById(int id)
        {
            var inventory = await _inventoryService.GetByIdAsync(id);
            return inventory == null ? NotFound() : Ok(inventory);
        }

        [HttpPost]
        public async Task<ActionResult> Create(Inventory inventory)
        {
            await _inventoryService.AddAsync(inventory);
            return CreatedAtAction(nameof(GetById), new { id = inventory.Id }, inventory);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Inventory inventory)
        {
            if (id != inventory.Id) return BadRequest();
            await _inventoryService.UpdateAsync(inventory);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _inventoryService.DeleteAsync(id);
            return NoContent();
        }

        // Optional: Update stock endpoint
        [HttpPatch("{productId}/stock")]
        public async Task<ActionResult> UpdateStock(int productId, [FromQuery] int quantity)
        {
            await _inventoryService.UpdateStockAsync(productId, quantity);
            return NoContent();
        }
    }
}
