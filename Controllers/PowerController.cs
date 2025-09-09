using Microsoft.AspNetCore.Mvc;
using CleanSky.Api.Services;
using System.Threading.Tasks;

namespace CleanSky.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PowerController : ControllerBase
    {
        private readonly PowerApiService _powerService;

        public PowerController(PowerApiService powerService)
        {
            _powerService = powerService;
        }

        [HttpGet("weather")]
        public async Task<IActionResult> GetWeather(double lat, double lon)
        {
            var data = await _powerService.GetWeatherAsync(lat, lon);

            // إعادة إرسال مخرجات منظمة بدل النص الخام
            return Ok(new
            {
                temperature = data.Properties.ContainsKey("T2M") ? data.Properties["T2M"] : null,
                windSpeed = data.Properties.ContainsKey("WS2M") ? data.Properties["WS2M"] : null,
                fetchedAt = DateTime.UtcNow
            });
        }


        // موجود للتجربة فقط
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok(new
            {
                message = "POWER API is working 🚀",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
