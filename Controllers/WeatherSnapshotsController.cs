using CleanSky.Api.Data;
using CleanSky.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace CleanSky.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherSnapshotsController : ControllerBase
    {
        private readonly CleanSkyContext _context;

        public WeatherSnapshotsController(CleanSkyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WeatherSnapshot>>> GetAll()
        {
            return await _context.WeatherSnapshots.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WeatherSnapshot>> GetById(int id)
        {
            var item = await _context.WeatherSnapshots.FindAsync(id);
            if (item == null) return NotFound();
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<WeatherSnapshot>> Create(WeatherSnapshot snapshot)
        {
            _context.WeatherSnapshots.Add(snapshot);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = snapshot.Id }, snapshot);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, WeatherSnapshot snapshot)
        {
            if (id != snapshot.Id) return BadRequest();
            _context.Entry(snapshot).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.WeatherSnapshots.FindAsync(id);
            if (item == null) return NotFound();
            _context.WeatherSnapshots.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
