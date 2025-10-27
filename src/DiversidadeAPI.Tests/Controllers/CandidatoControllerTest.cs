using DiversidadeAPI.DTOs;
using DiversidadeAPI.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace DiversidadeAPI.Tests.Controllers
{
    public class CandidatosControllerTest : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public CandidatosControllerTest(CustomWebApplicationFactory factory)
            => _client = factory.CreateClient();

        private async Task AutenticarComoRhAsync()
        {
            var loginPayload = new { Username = "rh", Password = "senha123" };
            var content = new StringContent(JsonSerializer.Serialize(loginPayload), Encoding.UTF8, "application/json");
            var loginResponse = await _client.PostAsync("/api/auth/login", content);
            loginResponse.EnsureSuccessStatusCode();
            var loginJson = await loginResponse.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(loginJson);
            var token = doc.RootElement.GetProperty("token").GetString();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        [Fact]
        public async Task Get_ReturnsHttpStatusCode200()
        {
            await AutenticarComoRhAsync();
            var response = await _client.GetAsync("/api/candidatos");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Post_InvalidBody_ReturnsBadRequest()
        {
            await AutenticarComoRhAsync();
            // Nome é obrigatório, envia vazio
            var dto = new CreateCandidatoDTO
            {
                Nome = "",
                VagaId = 1,
                Genero = 0,
                Etnia = 0,
                Sexualidade = 0,
                Geracao = 0,
                PCD = false
            };

            var response = await _client.PostAsJsonAsync("/api/candidatos", dto);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
