using Microsoft.AspNetCore.Mvc;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp.Controllers
{
    public class WeatherController : Controller
    {
        private readonly WeatherService _weatherService;

        public WeatherController(WeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                ViewBag.Error = "Please enter a city name.";
                return View();
            }

            var current = await _weatherService.GetWeatherAsync(city);
            if (current == null)
            {
                ViewBag.Error = "We couldn’t find that city. Please check the spelling.";
                return View();
            }

            current.Forecast = await _weatherService.GetForecastAsync(city);

            return View(current);
        }
    }
}
