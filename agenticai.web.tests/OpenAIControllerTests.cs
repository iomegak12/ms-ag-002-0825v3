using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using agenticai.web;

namespace agenticai.web.tests
{
    public class OpenAIControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public OpenAIControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task RunAsync_ReturnsOk_ForValidInput()
        {
            var client = _factory.CreateClient();
            var request = new { input = "test input" };
            var response = await client.PostAsJsonAsync("/api/OpenAI/run", request);
            response.EnsureSuccessStatusCode();
        }
    }
}
