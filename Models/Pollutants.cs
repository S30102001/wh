namespace CleanSky.Api.Models
{
    public class Pollutants
    {
        public int Id { get; set; }   // Primary Key
        public double PM25 { get; set; }
        public double PM10 { get; set; }
        public double NO2 { get; set; }
        public double O3 { get; set; }
        public double CO { get; set; }
        public double SO2 { get; set; }
    }
}
