using CleanSky.Api.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace CleanSky.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AirQualityReadingsController : ControllerBase
    {
        private readonly IMongoCollection<AirQualityReading> _collection;

        public AirQualityReadingsController(IMongoClient client)
        {
            var database = client.GetDatabase("MyAppDB"); // اسم قاعدة البيانات في Atlas
            _collection = database.GetCollection<AirQualityReading>("AirQualityReadings");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AirQualityReading>>> GetAll()
        {
            var readings = await _collection.Find(_ => true).ToListAsync();
            return Ok(readings);
        }

        [HttpGet("{timestampUtc}")]
        public async Task<ActionResult<AirQualityReading>> Get(DateTime timestampUtc)
        {
            var reading = await _collection.Find(r => r.TimestampUtc == timestampUtc).FirstOrDefaultAsync();
            return reading is null ? NotFound() : Ok(reading);
        }

        [HttpPost]
        public async Task<ActionResult<AirQualityReading>> Create(AirQualityReading reading)
        {
            await _collection.InsertOneAsync(reading);
            return CreatedAtAction(nameof(Get), new { timestampUtc = reading.TimestampUtc }, reading);
        }

        [HttpPut("{timestampUtc}")]
        public async Task<IActionResult> Update(DateTime timestampUtc, AirQualityReading updated)
        {
            var result = await _collection.ReplaceOneAsync(
                r => r.TimestampUtc == timestampUtc,
                updated
            );

            if (result.MatchedCount == 0) return NotFound();
            return NoContent();
        }

        [HttpDelete("{timestampUtc}")]
        public async Task<IActionResult> Delete(DateTime timestampUtc)
        {
            var result = await _collection.DeleteOneAsync(r => r.TimestampUtc == timestampUtc);
            if (result.DeletedCount == 0) return NotFound();
            return NoContent();
        }
    }
}
