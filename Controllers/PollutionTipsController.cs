using CleanSky.Api.Data;
using CleanSky.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanSky.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PollutionTipsController : ControllerBase
    {
        private readonly CleanSkyContext _context;

        public PollutionTipsController(CleanSkyContext context)
        {
            _context = context;
        }

        [HttpGet("{aqi}")]
        public async Task<IActionResult> GetTips(int aqi)
        {
            var tip = await _context.PollutionTips
                .Where(t => EF.Functions.Like(t.AQIRange, $"{aqi}%") || t.AQIRange.Contains(aqi.ToString()))
                .FirstOrDefaultAsync();

            if (tip == null) return NotFound(new { message = "No tips found for this AQI" });

            return Ok(tip);
        }
    }
}
