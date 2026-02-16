using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ClockProj.Controllers
{
    public class TimeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TimeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            var pakistanTZ = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
            var canadaTZ = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            var usaTZ = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");

            var pakistanTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pakistanTZ);
            var canadaTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, canadaTZ);
            var usaTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, usaTZ);

            ViewBag.PakistanTime = pakistanTime;
            ViewBag.CanadaTime = canadaTime;
            ViewBag.UsaTime = usaTime;

            ViewBag.PakVsCanada = pakistanTime - canadaTime;
            ViewBag.CanadaVsUsa = canadaTime - usaTime;

            return View();
        }

        // ✅ NEW: Weather API for capitals
        [HttpGet]
        public async Task<IActionResult> CapitalsWeather()
        {
            // Capitals: Islamabad, Ottawa, Washington DC
            var pk = await GetWeatherAsync(33.6844, 73.0479);     // Islamabad
            var ca = await GetWeatherAsync(45.4215, -75.6972);    // Ottawa
            var us = await GetWeatherAsync(38.9072, -77.0369);    // Washington DC

            return Json(new { pakistan = pk, canada = ca, usa = us });
        }

        private async Task<object> GetWeatherAsync(double lat, double lon)
        {
            var client = _httpClientFactory.CreateClient();

            var url =
                $"https://api.open-meteo.com/v1/forecast" +
                $"?latitude={lat}&longitude={lon}&current=temperature_2m,wind_speed_10m,weather_code&timezone=auto";

            var json = await client.GetStringAsync(url);

            using var doc = JsonDocument.Parse(json);
            var current = doc.RootElement.GetProperty("current");

            var temp = current.GetProperty("temperature_2m").GetDouble();
            var wind = current.GetProperty("wind_speed_10m").GetDouble();
            var code = current.GetProperty("weather_code").GetInt32();

            return new
            {
                tempC = Math.Round(temp, 1),
                windKmh = Math.Round(wind, 1),
                text = WeatherCodeToText(code)
            };
        }

        private static string WeatherCodeToText(int code) => code switch
        {
            0 => "Clear",
            1 or 2 => "Mostly clear",
            3 => "Cloudy",
            45 or 48 => "Fog",
            >= 51 and <= 67 => "Rain",
            >= 71 and <= 77 => "Snow",
            >= 80 and <= 82 => "Showers",
            >= 95 => "Thunderstorm",
            _ => "Weather"
        };
    }
}
