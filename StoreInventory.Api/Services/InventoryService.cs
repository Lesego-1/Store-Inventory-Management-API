using StoreInventory.Api.Models;
using StoreInventory.Api.Repositories;

namespace StoreInventory.Api.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IRepository<Inventory> _inventoryRepository;

        public InventoryService(IRepository<Inventory> inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        public async Task AddAsync(Inventory inventory)
        {
            await _inventoryRepository.AddAsync(inventory);
        }

        public async Task DeleteAsync(int id)
        {
            var inventory = await _inventoryRepository.GetByIdAsync(id);
            if (inventory != null)
                await _inventoryRepository.DeleteAsync(inventory);
        }

        public async Task<IEnumerable<Inventory>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _inventoryRepository.GetAllAsync(page, pageSize);
        }

        public async Task<Inventory?> GetByIdAsync(int id)
        {
            return await _inventoryRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Inventory inventory)
        {
            await _inventoryRepository.UpdateAsync(inventory);
        }

        public async Task UpdateStockAsync(int productId, int quantity)
        {
            var inventory = (await _inventoryRepository.FindAsync(i => i.ProductId == productId)).FirstOrDefault();
            if (inventory != null)
            {
                inventory.Quantity = quantity;
                await _inventoryRepository.UpdateAsync(inventory);
            }
        }
    }
}
