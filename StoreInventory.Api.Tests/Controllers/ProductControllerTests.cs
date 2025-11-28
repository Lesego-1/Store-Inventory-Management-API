using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net;

namespace StoreInventory.Api.Tests.Controllers
{
    public class ProductControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ProductControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetWeatherForecast_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/weatherforecast");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task GetProducts_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/product");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task FilterProducts_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/product/filter?page=1&pageSize=5");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task PostProduct_ReturnsCreated()
        {
            var product = new
            {
                Name = "Integration Product",
                Description = "Test",
                Price = 10.5,
                CategoryId = 1
            };

            var response = await _client.PostAsJsonAsync("/api/product", product);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }
    }
}
