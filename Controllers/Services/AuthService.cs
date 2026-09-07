using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace AuthService.Services
{
    public class AuthService
    {
        // La misma clave secreta que configuramos en el API Gateway de .NET
        private const string SecretKey = "3cfa76ef8a9b6c4d5e1f2a3b4c5d6e7f8a9b0c1d2e3f4a5b6c7d8e9f0a1b2c3d";

        public string Login(string username, string password)
        {
            // Validación simulada (Paso 2 del diagrama)
            if (username == "alex" && password == "password123")
            {
                return GenerateToken(username);
            }
            throw new UnauthorizedAccessException("Credenciales incorrectas");
        }

        private string GenerateToken(string username)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyBytes = Encoding.UTF8.GetBytes(SecretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, "ADMIN") // Claims o datos del usuario
                }),
                Expires = DateTime.UtcNow.AddHours(1), // Expiración
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(keyBytes), 
                    SecurityAlgorithms.HmacSha256Signature // Algoritmo de firma
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token); // Retorna el string JWT listo (Paso 3)
        }
    }
}
