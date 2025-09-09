using CleanSky.Api.Models;

namespace CleanSky.Api.Providers
{
   
        public interface IAirQualityProvider
        {
            Task<AirQualityReading> GetNowAsync(double lat, double lon, CancellationToken ct = default);
            Task<List<ForecastPoint>> GetForecastAsync(double lat, double lon, int days = 5, CancellationToken ct = default);
        
    }
}
