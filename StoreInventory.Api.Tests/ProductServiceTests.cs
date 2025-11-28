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
    public class ProductServiceTests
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
        public async Task GetFilteredAsync_ReturnsProducts()
        {
            var context = GetInMemoryContext();
            var repo = new ProductRepository(context);
            var service = new ProductService(repo);

            var result = await service.GetFilteredAsync(page: 1, pageSize: 10);

            Assert.NotNull(result);
            Assert.True(result.TotalCount > 0);
            Assert.True(result.Items.Count() <= 10);
        }

        [Fact]
        public async Task CreateProduct_AddsProduct()
        {
            var context = GetInMemoryContext();
            var repo = new ProductRepository(context);
            var service = new ProductService(repo);

            var product = new Product
            {
                Name = "New Product",
                Description = "Test Desc",
                Price = 99.9m,
                CategoryId = 1
            };

            await service.CreateAsync(product);

            var saved = await repo.GetAllAsync(1, 10);
            Assert.Contains(saved, p => p.Name == "New Product");
        }

        [Fact]
        public async Task UpdateProduct_ChangesValues()
        {
            var context = GetInMemoryContext();
            var repo = new ProductRepository(context);
            var service = new ProductService(repo);

            var product = (await repo.GetAllAsync(1, 1)).First();
            product.Price = 123.45m;

            await service.UpdateAsync(product);

            var updated = await repo.GetAllAsync(1, 1);
            Assert.Equal(123.45m, updated.First().Price);
        }

        [Fact]
        public async Task DeleteProduct_RemovesProduct()
        {
            var context = GetInMemoryContext();
            var repo = new ProductRepository(context);
            var service = new ProductService(repo);

            var product = (await repo.GetAllAsync(1, 1)).First();

            await service.DeleteAsync(product.Id);

            var remaining = await repo.GetAllAsync(1, 10);
            Assert.DoesNotContain(remaining, p => p.Id == product.Id);
        }

        [Fact]
        public async Task GetFilteredAsync_HandlesEmptyResults()
        {
            var context = GetInMemoryContext();
            var repo = new ProductRepository(context);
            var service = new ProductService(repo);

            var result = await service.GetFilteredAsync(searchTerm: "NonExistentProduct", page: 1, pageSize: 5);

            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalCount);
        }
    }
}
