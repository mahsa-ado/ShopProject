using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShopProject.Application.Contracts;
using ShopProject.Domain.Entities.Users;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ShopProject.Infrastructure.Security
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly IConfiguration _configuration;

        public int ExpiresInMinutes { get; }

        public JwtTokenGenerator(IConfiguration configuration)
        {
            _configuration = configuration;

            ExpiresInMinutes = _configuration
                .GetValue<int>("Jwt:ExpirationMinutes", 60);
        }

        public string GenerateToken(User user)
        {
            //jwt settings
            var secretKey = _configuration["Jwt:SecretKey"]
                ?? throw new InvalidOperationException(
                    "JWT SecretKey is not configured.");

            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "JWT Issuer or Audience is missing.");
            }

            //تبدیل به بایت=>تبدیل  به کلید امنیتی
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);
            //information
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.Name),   

                new Claim(
                    ClaimTypes.Email,
                    user.Email),

                new Claim(
                    ClaimTypes.Role,
                    user.Role)
            };
            //Generate Jwt
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    ExpiresInMinutes),
                signingCredentials: credentials
            );
            //convert token to string
            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
