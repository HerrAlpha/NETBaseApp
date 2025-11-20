using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using mindra.Models;
using mindra.Data; // Pastikan namespace ini sesuai dengan letak ApplicationDbContext

namespace mindra.Controllers.Library
{
    public class PersonalAccessTokenController
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context; // DbContext Anda

        public PersonalAccessTokenController(IConfiguration configuration, ApplicationDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public string CreatePersonalAccessToken(Guid idUser, string name, string abilities)
        {
            // Mengambil secret key dari konfigurasi
            var key = _configuration["Jwt:Key"];
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, idUser.ToString()),
                new Claim("name", name),
                new Claim("abilities", abilities),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            var personalAccessToken = new PersonalAccessToken
            {
                TokenableType = "User",
                TokenableId = idUser,
                Name = name,
                Token = tokenString,
                Abilities = abilities,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };

            // Menyimpan token ke database
            // Menyimpan token ke database
            _context.PersonalAccessTokens.Add(personalAccessToken);
            _context.SaveChanges();  // Pastikan memanggil SaveChanges untuk menyimpan perubahan

            return tokenString;
        }
    }
}
