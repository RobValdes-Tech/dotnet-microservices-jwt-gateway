using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var secretKey = builder.Configuration["JwtSettings:Secret"]
                ?? throw new InvalidOperationException("JWT Secret no configurado");
var keyBytes = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireJwt", policy => policy.RequireAuthenticatedUser());
});

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Endpoint simulado del Auth Service (Paso 3 del diagrama)
app.MapPost("/api/auth/login", (LoginRequest request) =>
{
    if (request.Username == "alex" && request.Password == "password123")
    {
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var keyBytes = System.Text.Encoding.UTF8.GetBytes("3cfa76ef8a9b6c4d5e1f2a3b4c5d6e7f8a9b0c1d2e3f4a5b6c7d8e9f0a1b2c3d");

        var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
        {
            Subject = new System.Security.Claims.ClaimsIdentity(new[] {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, request.Username)
            }),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(keyBytes),
                Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return Results.Ok(new { token = tokenHandler.WriteToken(token) });
    }
    return Results.Unauthorized();
});

// Endpoint simulado del Order Service (Destino final tras el Gateway)
app.MapGet("/api/internal/orders", () =>
{
    return Results.Ok(new[] {
        new { Id = 101, Item = "Laptop Dell", Price = 1200.00 },
        new { Id = 102, Item = "Mouse Ergonomico", Price = 45.00 }
    });
}).AllowAnonymous();

// --- LÍNEAS DE EJECUCIÓN AL FINAL DE LA LÓGICA ---
app.MapReverseProxy();
var port = Environment.GetEnvironmentVariable("PORT") ?? "5001";
app.Run($"http://+:{port}");

// --- DECLARACIÓN DE TIPOS AL FINAL ABSOLUTO DEL ARCHIVO ---
public record LoginRequest(string Username, string Password);
