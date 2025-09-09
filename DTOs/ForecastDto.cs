using CleanSky.Api.Models;

namespace CleanSky.Api.DTOs
{
    public class ForecastDto
    {
        public double Lat { get; set; }
        public double Lon { get; set; }
        public List<ForecastPoint> Points { get; set; } = new();
    }
}
