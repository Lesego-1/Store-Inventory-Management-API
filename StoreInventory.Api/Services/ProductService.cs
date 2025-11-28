using StoreInventory.Api.Models;
using StoreInventory.Api.Repositories;

namespace StoreInventory.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _productRepository;

        public ProductService(IRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task AddAsync(Product product)
        {
            await _productRepository.AddAsync(product);
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
                await _productRepository.DeleteAsync(product);
        }

        public async Task<IEnumerable<Product>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _productRepository.GetAllAsync(page, pageSize);
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Product>> SearchAsync(string term)
        {
            return await _productRepository.FindAsync(p =>
                p.Name.Contains(term) || (p.Description != null && p.Description.Contains(term)));
        }

        public async Task UpdateAsync(Product product)
        {
            await _productRepository.UpdateAsync(product);
        }

        public async Task<PagedResult<Product>> GetFilteredAsync(
            int? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string? searchTerm = null,
            int page = 1,
            int pageSize = 10)
        {
            // Ensure valid page and pageSize
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;

            // Fetch all products from repository (without pagination)
            var allProducts = (await _productRepository.GetAllAsync(1, int.MaxValue)).AsQueryable();

            // Apply filters
            if (categoryId.HasValue) allProducts = allProducts.Where(p => p.CategoryId == categoryId.Value);
            if (minPrice.HasValue) allProducts = allProducts.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue) allProducts = allProducts.Where(p => p.Price <= maxPrice.Value);
            if (!string.IsNullOrWhiteSpace(searchTerm))
                allProducts = allProducts.Where(p => p.Name.Contains(searchTerm) ||
                                                    (p.Description != null && p.Description.Contains(searchTerm)));

            // Total count
            var totalCount = allProducts.Count();

            // Pagination
            var items = allProducts
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<Product>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
