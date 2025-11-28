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
    public class CategoryServiceTests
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
        public async Task GetAllCategories_ReturnsCategories()
        {
            var context = GetInMemoryContext();
            var repo = new CategoryRepository(context);
            var service = new CategoryService(repo);

            var categories = await service.GetAllAsync();

            Assert.NotNull(categories);
            Assert.True(categories.Any());
        }
    }
}
