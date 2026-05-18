using System.Text.Json;

namespace GLMS.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;

        public CurrencyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> GetExchangeRate()
        {
            string url =
                "https://open.er-api.com/v6/latest/USD";

            var response =
                await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var json =
                await response.Content.ReadAsStringAsync();

            using JsonDocument doc =
                JsonDocument.Parse(json);

            decimal zarRate =
                doc.RootElement
                   .GetProperty("rates")
                   .GetProperty("ZAR")
                   .GetDecimal();

            return zarRate;
        }
    }
}