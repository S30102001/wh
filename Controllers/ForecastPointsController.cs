using CleanSky.Api.Data;
using CleanSky.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanSky.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForecastPointsController : ControllerBase
    {
        private readonly CleanSkyContext _context;

        public ForecastPointsController(CleanSkyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ForecastPoint>>> GetAll()
            => await _context.ForecastPoints.ToListAsync();

        [HttpGet("{timeUtc}")]
        public async Task<ActionResult<ForecastPoint>> Get(DateTime timeUtc)
        {
            var forecast = await _context.ForecastPoints.FindAsync(timeUtc);
            return forecast is null ? NotFound() : Ok(forecast);
        }

        [HttpPost]
        public async Task<ActionResult<ForecastPoint>> Create(ForecastPoint forecast)
        {
            _context.ForecastPoints.Add(forecast);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { timeUtc = forecast.TimeUtc }, forecast);
        }

        [HttpPut("{timeUtc}")]
        public async Task<IActionResult> Update(DateTime timeUtc, ForecastPoint updated)
        {
            if (timeUtc != updated.TimeUtc) return BadRequest();

            _context.Entry(updated).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{timeUtc}")]
        public async Task<IActionResult> Delete(DateTime timeUtc)
        {
            var forecast = await _context.ForecastPoints.FindAsync(timeUtc);
            if (forecast is null) return NotFound();

            _context.ForecastPoints.Remove(forecast);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
