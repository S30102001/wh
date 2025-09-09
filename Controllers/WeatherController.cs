using CleanSky.Api.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly PowerApiService _powerApiService;

    public WeatherController(PowerApiService powerApiService)
    {
        _powerApiService = powerApiService;
    }

    [HttpGet("{lat}/{lon}")]
    public async Task<IActionResult> GetWeather(double lat, double lon)
    {
        var data = await _powerApiService.GetWeatherAsync(lat, lon);
        return Ok(data);
    }
}
