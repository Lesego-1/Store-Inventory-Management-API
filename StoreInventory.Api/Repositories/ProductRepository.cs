using Microsoft.EntityFrameworkCore;
using StoreInventory.Api.Data;
using StoreInventory.Api.Models;
using System.Linq.Expressions;

namespace StoreInventory.Api.Repositories
{
    public class ProductRepository : IRepository<Product>
    {
        private readonly StoreContext _context;

        public ProductRepository(StoreContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Product entity)
        {
            await _context.Products.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Product entity)
        {
            _context.Products.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Product>> FindAsync(Expression<Func<Product, bool>> predicate)
        {
            return await _context.Products.Where(predicate).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize)
        {
            // Ensure page and pageSize are valid
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;

            // Calculate skip
            var skip = (page - 1) * pageSize;

            // Fetch items
            var products = await _context.Products
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            // Return as IEnumerable<Product> to match interface
            return products.AsEnumerable();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task UpdateAsync(Product entity)
        {
            _context.Products.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
