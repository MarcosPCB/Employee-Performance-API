using EPAPI.Models.DTOs;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace EPAPI.IntegrationTests
{
    public class PerformanceControllerTests : IClassFixture<CustomWebApplicationFactory> // Changed
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory _factory; // Changed

        public PerformanceControllerTests(CustomWebApplicationFactory factory) // Changed
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        private async Task<string> GetAuthTokenAsync(string email, string password)
        {
            var response = await _client.PostAsJsonAsync("/api/Auth/Login", new LoginRequest { Email = email, Password = password });
            response.EnsureSuccessStatusCode();
            var loginResponse = await response.Content.ReadFromJsonAsync<JsonElement>();
            return loginResponse.GetProperty("token").GetString();
        }

        [Fact]
        public async Task GetEmployeePerformanceHistory_ShouldReturnOk()
        {
            // Arrange
            var token = await GetAuthTokenAsync("manager@example.com", "password");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/Performance/employee/1/history");

            // Assert
            response.EnsureSuccessStatusCode();
            var jsonElement = await response.Content.ReadFromJsonAsync<JsonElement>();
            var historyJson = jsonElement.GetProperty("$values").GetRawText();
            var history = JsonSerializer.Deserialize<List<PerformanceReviewHistoryDto>>(historyJson);
            Assert.NotNull(history);
        }

        [Fact]
        public async Task GetEmployeeCurrentScore_ShouldReturnOk()
        {
            // Arrange
            var token = await GetAuthTokenAsync("manager@example.com", "password");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/Performance/employee/1/current-score");

            // Assert
            response.EnsureSuccessStatusCode();
            var score = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(score.TryGetProperty("currentAverageScore", out _));
        }
    }
}
