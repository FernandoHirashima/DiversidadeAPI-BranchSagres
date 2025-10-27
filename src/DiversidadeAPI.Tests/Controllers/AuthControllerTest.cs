using DiversidadeAPI.Auth;
using DiversidadeAPI.Controllers;
using DiversidadeAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Xunit;
using System.Text.Json;

namespace DiversidadeAPI.Tests.Controllers
{
    public class AuthControllerTest
    {
        private AuthController GetController()
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            var jwtKey = config["Jwt:Key"];
            var jwtIssuer = config["Jwt:Issuer"];

            var jwtSettings = new JwtSettings
            {
                Key = jwtKey,
                Issuer = jwtIssuer
            };
            var options = Options.Create(jwtSettings);
            return new AuthController(options);
        }

        [Fact]
        public void Login_ComCredenciaisValidas_DeveRetornarOk()
        {
            // Arrange
            var controller = GetController();
            var dto = new LoginDTO { Username = "admin", Password = "admin123" };

            // Act
            var result = controller.Login(dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var json = JsonSerializer.Serialize(okResult.Value);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            Assert.True(root.TryGetProperty("token", out var tokenProp) && tokenProp.GetString() != null);
            Assert.Equal("RHAdmin", root.GetProperty("role").GetString());
        }

        [Fact]
        public void Login_ComCredenciaisInvalidas_DeveRetornarUnauthorized()
        {
            // Arrange
            var controller = GetController();
            var dto = new LoginDTO { Username = "admin", Password = "senhaErrada" };

            // Act
            var result = controller.Login(dto);

            // Assert
            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Credenciais inválidas", unauthorized.Value);
        }
    }
}