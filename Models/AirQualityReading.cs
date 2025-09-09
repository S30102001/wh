namespace CleanSky.Api.Models
{
    public class AirQualityReading
    {
        public int Id { get; set; }   // Primary Key
        public DateTime TimestampUtc { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Navigation properties
        public Pollutants Pollutants { get; set; } = new();
        public WeatherSnapshot Weather { get; set; } = new();

        public int AQI { get; set; }
        public string AqiCategory { get; set; } = "";
    }
}
