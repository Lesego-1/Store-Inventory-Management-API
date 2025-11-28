using Xunit;
using StoreInventory.Api.Services;
using StoreInventory.Api.Repositories;
using StoreInventory.Api.Data;
using Microsoft.EntityFrameworkCore;
using StoreInventory.Api.Models;
using System.Linq;
using System.Threading.Tasks;

namespace StoreInventory.Api.Tests.Services
{
    public class InventoryServiceTests
    {
        private StoreContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<StoreContext>()
                .UseInMemoryDatabase(System.Guid.NewGuid().ToString())
                .Options;

            var context = new StoreContext(options);
            DbInitializer.Seed(context);
            return context;
        }

        [Fact]
        public async Task GetAllInventories_ReturnsInventories()
        {
            var context = GetInMemoryContext();
            var repo = new InventoryRepository(context);
            var service = new InventoryService(repo);

            var inventories = await service.GetAllAsync();

            Assert.NotNull(inventories);
            Assert.True(inventories.Any());
        }
    }
}
