using CleanSky.Api.Data;
using CleanSky.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace CleanSky.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PollutantsController : ControllerBase
    {
        private readonly CleanSkyContext _context;

        public PollutantsController(CleanSkyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pollutants>>> GetAll()
        {
            return await _context.Pollutants.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pollutants>> GetById(int id)
        {
            var item = await _context.Pollutants.FindAsync(id);
            if (item == null) return NotFound();
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<Pollutants>> Create(Pollutants pollutants)
        {
            _context.Pollutants.Add(pollutants);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = pollutants.Id }, pollutants);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Pollutants pollutants)
        {
            if (id != pollutants.Id) return BadRequest();
            _context.Entry(pollutants).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Pollutants.FindAsync(id);
            if (item == null) return NotFound();
            _context.Pollutants.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
