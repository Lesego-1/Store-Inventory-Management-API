using StoreInventory.Api.Models;

namespace StoreInventory.Api.Services
{
    public interface IInventoryService
    {
        Task<Inventory?> GetByIdAsync(int id);
        Task<IEnumerable<Inventory>> GetAllAsync(int page = 1, int pageSize = 10);
        Task AddAsync(Inventory inventory);
        Task UpdateAsync(Inventory inventory);
        Task DeleteAsync(int id);
        Task UpdateStockAsync(int productId, int quantity);
    }
}
