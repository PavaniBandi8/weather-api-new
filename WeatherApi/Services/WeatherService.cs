using System.Text.Json;
using WeatherApi.Models;
using WeatherApi.Configurations;

namespace WeatherApi.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly ApiSettings _settings;

        public WeatherService(HttpClient httpClient, ApiSettings settings)
        {
            _httpClient = httpClient;
            _settings = settings;
        }

        public async Task<WeatherResponse> GetWeatherAsync(string city)
        {
            var url = $"{_settings.BaseUrl}?q={city}&appid={_settings.ApiKey}&units=metric";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Unable to fetch weather data");
            }

            var json = await response.Content.ReadAsStringAsync();

            var doc = JsonDocument.Parse(json);

            var root = doc.RootElement;

            var weatherResponse = new WeatherResponse
            {
                City = root.GetProperty("name").GetString(),
                Temperature = root.GetProperty("main").GetProperty("temp").GetDouble(),
                Humidity = root.GetProperty("main").GetProperty("humidity").GetInt32(),
                Weather = root.GetProperty("weather")[0].GetProperty("main").GetString(),
                WindSpeed = root.GetProperty("wind").GetProperty("speed").GetDouble()
            };

            return weatherResponse;
        }
    }
}
