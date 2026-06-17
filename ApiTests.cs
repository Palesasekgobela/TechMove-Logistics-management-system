using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Xunit;

namespace GLMS.Testing
{
    public class ApiTests
    {
        private readonly HttpClient _client;

        public ApiTests()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5077/")
            };
        }

        [Fact]
        public async Task GetContracts_ReturnsOk_WithToken()
        {
            // 1. LOGIN FIRST
            var loginResponse = await _client.PostAsJsonAsync("api/auth/login", new
            {
                Username = "admin",
                Password = "1234"
            });

            Assert.True(loginResponse.IsSuccessStatusCode, "Login failed");

            var loginData = await loginResponse.Content.ReadFromJsonAsync<LoginResult>();

            Assert.NotNull(loginData);
            Assert.False(string.IsNullOrEmpty(loginData.Token), "Token is null");

            // 2. ADD TOKEN
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", loginData.Token);

            // 3. CALL SECURED API
            var response = await _client.GetAsync("api/contracts");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }

    // IMPORTANT: must exist in SAME project
    public class LoginResult
    {
        public string Token { get; set; }
    }
}