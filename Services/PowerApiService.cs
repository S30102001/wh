public class PowerApiService
{
    private readonly HttpClient _http;

    public PowerApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<PowerResponse> GetWeatherAsync(double lat, double lon)
    {
        var url = $"https://power.larc.nasa.gov/api/temporal/hourly/point?parameters=T2M,WS2M&community=RE&longitude={lon}&latitude={lat}&start=20240901&end=20240902&format=JSON";
        var json = await _http.GetStringAsync(url);

        // هنا ممكن تفك الـ JSON وترجعه كـ C# Object
        var data = System.Text.Json.JsonSerializer.Deserialize<PowerResponse>(json);
        return data;
    }
}

// مثال كلاس لتخزين البيانات
public class PowerResponse
{
    public Dictionary<string, object> Properties { get; set; }
}
