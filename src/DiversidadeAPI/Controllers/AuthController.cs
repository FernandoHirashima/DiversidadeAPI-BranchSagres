using DiversidadeAPI.Auth;
using DiversidadeAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtSettings _jwt;

    private readonly Dictionary<string, (string Pwd, string Role)> _users =
        new()
        {
            ["admin"] = ("admin123", "RHAdmin"),  // acesso total
            ["rh"] = ("senha123", "RHColab")   // sem indicadores
        };

    public AuthController(IOptions<JwtSettings> jwt)
    {
        _jwt = jwt.Value;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDTO dto)
    {
        if (!_users.TryGetValue(dto.Username, out var user) ||
            user.Pwd != dto.Password)
            return Unauthorized("Credenciais inválidas");

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, dto.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: null,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(6),
            signingCredentials: creds);

        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token),
            role = user.Role,
            expires = token.ValidTo
        });
    }
}
