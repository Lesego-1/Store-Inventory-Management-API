using Microsoft.EntityFrameworkCore;
using StoreInventory.Api.Data;
using StoreInventory.Api.Models;
using System.Linq.Expressions;

namespace StoreInventory.Api.Repositories
{
    public class InventoryRepository : IRepository<Inventory>
    {
        private readonly StoreContext _context;

        public InventoryRepository(StoreContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Inventory entity)
        {
            await _context.Inventories.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Inventory entity)
        {
            _context.Inventories.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Inventory>> FindAsync(Expression<Func<Inventory, bool>> predicate)
        {
            return await _context.Inventories.Where(predicate).ToListAsync();
        }

        public async Task<IEnumerable<Inventory>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _context.Inventories
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Inventory?> GetByIdAsync(int id)
        {
            return await _context.Inventories.FindAsync(id);
        }

        public async Task UpdateAsync(Inventory entity)
        {
            _context.Inventories.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
