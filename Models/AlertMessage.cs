namespace CleanSky.Api.Models
{
    public class AlertMessage
    {
        public int Id { get; set; }   // Primary Key
        public string Level { get; set; } = "info"; // info, warning, danger
        public string Message { get; set; } = string.Empty;
        public string[] Tips { get; set; } = Array.Empty<string>();
    }
}
