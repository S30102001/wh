namespace CleanSky.Api.Models
{
    public class ForecastPoint
    {
        public int Id { get; set; }   // Primary Key
        public DateTime TimeUtc { get; set; }
        public int AQI { get; set; }
        public string AqiCategory { get; set; } = "";
    }
}
