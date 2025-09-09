using CleanSky.Api.Models;

namespace CleanSky.Api.DTOs
{
    public class AirNowDto
    {
        public double Lat { get; set; }
        public double Lon { get; set; }
        public AirQualityReading Data { get; set; } = new();
    }
}
