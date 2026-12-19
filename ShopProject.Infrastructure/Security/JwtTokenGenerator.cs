using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShopProject.Application.Contracts;
using ShopProject.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ShopProject.Infrastructure.Security
{
    public class JwtTokenGenerator:IJwtTokenGenerator 
    {
        private readonly IConfiguration _configuration;
        public int ExpiresInMinutes { get; }
        public JwtTokenGenerator(IConfiguration configuration)
        {
            _configuration = configuration;
            ExpiresInMinutes=int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60");

        }

        public string GenerateToken(User user)
        {
            var secretkey = _configuration["Jwt:SecretKey"];
            if (secretkey == null)
            {
                throw new InvalidOperationException("JWT SecretKey is not configured.");

            }

            var issuer = _configuration["Jwt:Issuer"];
            if (issuer == null)
            {
                throw new InvalidOperationException("JWT Issuer is not configured.");

            }

            var audience = _configuration["Jwt:Audience"];
            if (audience == null)
            {
                throw new InvalidOperationException("JWT Audience is not configured.");

            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretkey));

            var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
