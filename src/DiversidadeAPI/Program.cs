using DiversidadeAPI.Data;
using DiversidadeAPI.Interfaces;
using DiversidadeAPI.Services;
using DiversidadeAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using DiversidadeAPI.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{

    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "Cabeçalho de autorização JWT. Exemplo: 'Bearer {token}'",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Register other services as needed
Console.WriteLine($"Ambiente: {builder.Environment.EnvironmentName}");
Console.WriteLine($"String de conexão: {builder.Configuration.GetConnectionString("Default")}");
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var env = builder.Environment.EnvironmentName;

    if (env != "Testing")
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
    }
});

builder.Services.AddScoped<IColaboradorService, ColaboradorService>();
builder.Services.AddScoped<IIndicadorService, IndicadorService>();
builder.Services.AddScoped<ITreinamentoService, TreinamentoService>();
builder.Services.AddScoped<IVagaService, VagaService>();
builder.Services.AddScoped<ICandidatoService, CandidatoService>();
builder.Services.AddAutoMapper(typeof(Program));

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RHColab", p => p.RequireRole("RHColab", "RHAdmin"));
    options.AddPolicy("RHAdmin", p => p.RequireRole("RHAdmin"));
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var dbContext = services.GetRequiredService<AppDbContext>();

    var maxRetryCount = 10;
    var retryDelay = TimeSpan.FromSeconds(5);
    var retries = 0;

    while (retries < maxRetryCount)
    {
        try
        {
            Console.WriteLine("--> Tentando conectar ao banco de dados e aplicar migrations... Tentativa {0}", retries + 1);
            dbContext.Database.Migrate();
            Console.WriteLine("--> Migrations aplicadas com sucesso.");
            break; 
        }
        catch (Exception ex)
        {
            retries++;
            Console.WriteLine("--> Erro ao conectar ao banco de dados: {0}", ex.Message);
            Console.WriteLine("--> Tentando novamente em {0} segundos.", retryDelay.Seconds);
            Thread.Sleep(retryDelay);
        }
    }
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<DiversidadeAPI.Middleware.ExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }