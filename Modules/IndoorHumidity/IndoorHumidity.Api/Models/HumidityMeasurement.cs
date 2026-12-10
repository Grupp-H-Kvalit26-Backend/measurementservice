namespace IndoorHumidity.Api.Models
{
    public class HumidityMeasurement
    {
        public string DeviceId { get; set; } = string.Empty;
        public double Value { get; set; }
        public string Unit { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}