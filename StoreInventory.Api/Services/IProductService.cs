using StoreInventory.Api.Models;

namespace StoreInventory.Api.Services
{
    public interface IProductService
    {
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync(int page = 1, int pageSize = 10);

        Task<PagedResult<Product>> GetFilteredAsync(
            int? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string? searchTerm = null,
            int page = 1,
            int pageSize = 10);
        Task<IEnumerable<Product>> SearchAsync(string term);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
