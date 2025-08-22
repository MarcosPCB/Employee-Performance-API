using EPAPI.Models;
using EPAPI.Services.Interfaces; // Added
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EPAPI.Services
{
    public class JwtService : IJwtService // Implements interface
    {
        private readonly IConfiguration _config;
        public JwtService(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateToken(User user)
        {
            var secretKey = _config["JwtSettings:SecretKey"];
            var issuer = _config["JwtSettings:Issuer"];
            var audience = _config["JwtSettings:Audience"];
            var expMinutes = Convert.ToDouble(_config["JwtSettings:ExpiryMinutes"]);
            
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            if (user.EmployeeId.HasValue)
            {
                claims.Add(new Claim("employeeId", user.EmployeeId.Value.ToString()));
            }

            var token = new JwtSecurityToken
                (
                    issuer : issuer,
                    audience : audience,
                    claims : claims,
                    expires : DateTime.UtcNow.AddMinutes(expMinutes),
                    signingCredentials :creds
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}