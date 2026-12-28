using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskAPI;
using TaskRepository.Entities;

namespace TaskTest
{
    /// <summary>Starts the real API and calls it the way the Angular app does.</summary>
    [TestClass]
    public class ApiTests
    {
        private const string ProductsAddress = "/Product/GetProducts";

        [TestMethod]
        public async Task GetProducts_ReturnsTheProductsFromTheDataFile()
        {
            using var factory = new WebApplicationFactory<Program>();
            using var client = factory.CreateClient();

            var products = await client.GetFromJsonAsync<List<Product>>(ProductsAddress);

            Assert.HasCount(8, products!);
            Assert.AreEqual("Product 1", products![0].Name);
        }

        [TestMethod]
        [DataRow("http://localhost:4200", true)]
        [DataRow("http://example.com", false)]
        public async Task GetProducts_IsOpenToTheFrontendOnly(string origin, bool allowed)
        {
            using var factory = new WebApplicationFactory<Program>();
            using var client = factory.CreateClient();
            using var request = new HttpRequestMessage(HttpMethod.Get, ProductsAddress);
            request.Headers.Add("Origin", origin);

            using var response = await client.SendAsync(request);

            Assert.AreEqual(allowed, response.Headers.Contains("Access-Control-Allow-Origin"));
        }
    }
}
