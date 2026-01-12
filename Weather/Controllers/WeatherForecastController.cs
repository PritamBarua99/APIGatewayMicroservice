using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Weather.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild",
            "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IDistributedCache _cache;

        private const string CacheKey = "weather_forecast";

        public WeatherForecastController(
            ILogger<WeatherForecastController> logger,
            IDistributedCache cache)
        {
            _logger = logger;
            _cache = cache;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var cachedData = await _cache.GetStringAsync(CacheKey);

            if (cachedData != null)
            {
                _logger.LogInformation("Weather data served from Redis cache");
                var cachedResult = JsonSerializer.Deserialize<WeatherForecast[]>(cachedData);
                return Ok(cachedResult);
            }

            await Task.Delay(4000);

            var result = Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            }).ToArray();

            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
            };

            await _cache.SetStringAsync(
                CacheKey,
                JsonSerializer.Serialize(result),
                cacheOptions);

            _logger.LogInformation("Weather data cached in Redis");

            return Ok(result);
        }
    }
}
