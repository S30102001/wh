using CleanSky.Api.DTOs;
using CleanSky.Api.Providers;

namespace CleanSky.Api.Services
{
    public class AirQualityService(IAirQualityProvider provider)
    {
        private readonly IAirQualityProvider _provider = provider;

        public async Task<AirNowDto> GetNowAsync(double lat, double lon)
        {
            var data = await _provider.GetNowAsync(lat, lon);
            return new AirNowDto { Lat = lat, Lon = lon, Data = data };
        }
    }
}