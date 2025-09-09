using CleanSky.Api.DTOs;
using CleanSky.Api.Providers;

namespace CleanSky.Api.Services
{
    public class ForecastService(IAirQualityProvider provider)
    {
        private readonly IAirQualityProvider _provider = provider;
        public async Task<ForecastDto> GetAsync(double lat, double lon, int days = 5)
        {
            var points = await _provider.GetForecastAsync(lat, lon, days);
            return new ForecastDto { Lat = lat, Lon = lon, Points = points };
        }
    }
}