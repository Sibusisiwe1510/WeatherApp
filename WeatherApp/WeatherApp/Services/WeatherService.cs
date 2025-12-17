using Newtonsoft.Json.Linq;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "YOUR_REAL_API_KEY_HERE";

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WeatherModel?> GetWeatherAsync(string city)
        {
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            string json = await response.Content.ReadAsStringAsync();
            JObject data = JObject.Parse(json);

            return new WeatherModel
            {
                City = data["name"]!.ToString(),
                Temperature = (double)data["main"]!["temp"]!,
                FeelsLike = (double)data["main"]!["feels_like"]!,
                Humidity = (int)data["main"]!["humidity"]!,
                Description = data["weather"]![0]!["description"]!.ToString(),
                Icon = data["weather"]![0]!["icon"]!.ToString()
            };
        }

        public async Task<List<ForecastDay>> GetForecastAsync(string city)
        {
            string url =
                $"https://api.openweathermap.org/data/2.5/forecast?q={city}&appid={_apiKey}&units=metric";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return new List<ForecastDay>();

            string json = await response.Content.ReadAsStringAsync();
            JObject data = JObject.Parse(json);

            // Every 8th item = 24 hours (3h intervals)
            var results = new List<ForecastDay>();
            var list = data["list"]!.Take(40).ToList();

            for (int i = 0; i < list.Count; i += 8)
            {
                var item = list[i];
                results.Add(new ForecastDay
                {
                    Date = DateTime.Parse(item["dt_txt"]!.ToString()),
                    Temperature = (double)item["main"]!["temp"]!,
                    Icon = item["weather"]![0]!["icon"]!.ToString(),
                    Description = item["weather"]![0]!["description"]!.ToString()
                });
            }

            return results;
        }
    }
}
