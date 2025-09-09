namespace CleanSky.Api.Models
{
    public class WeatherSnapshot
    {
        public int Id { get; set; }   // Primary Key
        public double TemperatureC { get; set; }
        public double Humidity { get; set; }
        public double WindKph { get; set; }
        public string Description { get; set; } = "";
    }
}
