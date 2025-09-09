using CleanSky.Api.Data;
using CleanSky.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanSky.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertMessagesController : ControllerBase
    {
        private readonly CleanSkyContext _context;

        public AlertMessagesController(CleanSkyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlertMessage>>> GetAll()
            => await _context.AlertMessages.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<AlertMessage>> Get(int id)
        {
            var alert = await _context.AlertMessages.FindAsync(id);
            return alert is null ? NotFound() : Ok(alert);
        }

        [HttpPost]
        public async Task<ActionResult<AlertMessage>> Create(AlertMessage alert)
        {
            _context.AlertMessages.Add(alert);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = alert.Id }, alert);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AlertMessage updated)
        {
            if (id != updated.Id) return BadRequest();

            _context.Entry(updated).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var alert = await _context.AlertMessages.FindAsync(id);
            if (alert is null) return NotFound();

            _context.AlertMessages.Remove(alert);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
