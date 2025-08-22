using EPAPI.Models;
using EPAPI.Services;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using Xunit;

namespace EPAPI.Tests
{
    public class JwtServiceTests
    {
        private readonly JwtService _jwtService;

        public JwtServiceTests()
        {
            var inMemorySettings = new Dictionary<string, string> {
                {"JwtSettings:SecretKey", "a_super_secret_key_that_is_long_enough"},
                {"JwtSettings:Issuer", "test_issuer"},
                {"JwtSettings:Audience", "test_audience"},
                {"JwtSettings:ExpiryMinutes", "60"}
            };

            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _jwtService = new JwtService(configuration);
        }

        [Fact]
        public void GenerateToken_ShouldCreateValidToken_WithCorrectClaims()
        {
            // Arrange
            var user = new User
            {
                Id = 1,
                Username = "testuser",
                Email = "test@example.com",
                Role = "Collaborator",
                EmployeeId = 123,
                PasswordHash = new byte[] { 0x01, 0x02, 0x03 },
                PasswordSalt = new byte[] { 0x04, 0x05, 0x06 }
            };

            // Act
            var tokenString = _jwtService.GenerateToken(user);
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(tokenString);

            // Assert
            Assert.NotNull(token);
            Assert.Equal("test_issuer", token.Issuer);
            Assert.Equal("test_audience", token.Audiences.First());
            Assert.Equal("1", token.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value);
            Assert.Equal("testuser", token.Claims.First(c => c.Type == JwtRegisteredClaimNames.UniqueName).Value);
            Assert.Equal("Collaborator", token.Claims.First(c => c.Type == ClaimTypes.Role).Value);
            Assert.Equal("123", token.Claims.First(c => c.Type == "employeeId").Value);
        }
    }
}
