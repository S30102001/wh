using CleanSky.Api.Models;
using CleanSky.Api.Utils;

namespace CleanSky.Api.Providers
{
    public class DummyAirQualityProvider : IAirQualityProvider
    {
        private static readonly Random _rnd = new();

        public Task<AirQualityReading> GetNowAsync(double lat, double lon, CancellationToken ct = default)
        {
            var pm25 = Math.Round(_rnd.NextDouble() * 100, 1);
            var (aqi, cat) = AqiUtils.FromPM25(pm25);
            return Task.FromResult(new AirQualityReading
            {
                TimestampUtc = DateTime.UtcNow,
                Latitude = lat,
                Longitude = lon,
                Pollutants = new Pollutants { PM25 = pm25, PM10 = pm25 * 1.3, NO2 = 30, O3 = 20, CO = 0.6, SO2 = 5 },
                AQI = aqi,
                AqiCategory = cat,
                Weather = new WeatherSnapshot { TemperatureC = 32, Humidity = 55, WindKph = 14, Description = "Clear" }
            });
        }

        public Task<List<ForecastPoint>> GetForecastAsync(double lat, double lon, int days = 5, CancellationToken ct = default)
        {
            var start = DateTime.UtcNow.Date.AddHours(12);
            var points = Enumerable.Range(0, days).Select(i =>
            {
                var pm25 = 10 + _rnd.Next(0, 120);
                var (aqi, cat) = AqiUtils.FromPM25(pm25);
                return new ForecastPoint { TimeUtc = start.AddDays(i), AQI = aqi, AqiCategory = cat };
            }).ToList();
            return Task.FromResult(points);
        }
    }
}