using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using DiversidadeAPI.Tests.Infrastructure;
using Xunit;

namespace DiversidadeAPI.Tests.Controllers
{
    public class IndicadoresControllerTest : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public IndicadoresControllerTest(CustomWebApplicationFactory factory)
            => _client = factory.CreateClient();

        [Fact]
        public async Task Get_ReturnsHttpStatusCode200()
        {
            // 1. Login para obter o token
            var loginPayload = new
            {
                Username = "admin",
                Password = "admin123"
            };
            var content = new StringContent(JsonSerializer.Serialize(loginPayload), Encoding.UTF8, "application/json");
            var loginResponse = await _client.PostAsync("/api/auth/login", content);
            loginResponse.EnsureSuccessStatusCode();

            var loginJson = await loginResponse.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(loginJson);
            var token = doc.RootElement.GetProperty("token").GetString();

            // 2. Adiciona o token no header Authorization
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // 3. Faz a requisição autenticada
            var response = await _client.GetAsync("/api/indicadores");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
