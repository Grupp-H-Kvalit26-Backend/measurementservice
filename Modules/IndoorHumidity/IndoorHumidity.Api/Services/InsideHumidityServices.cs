using IndoorHumidity.Api.Models;

namespace IndoorHumidity.Api.Services
{
    public class InsideHumidityServices
    {
        private readonly List<InsideHumidityMeasurement> _measurements = new();

        public bool IsValid(InsideHumidityMeasurement measurement)
        {
            if (measurement == null)
                return false;

            if (!double.IsFinite(measurement.Value))
                return false;

            if (measurement.Value < 0 || measurement.Value > 100)
                return false;

            if (measurement.Unit != "%")
                return false;

            if (string.IsNullOrWhiteSpace(measurement.DeviceId))
                return false;

            return true;
        }

        public bool AddMeasurement(InsideHumidityMeasurement measurement)
        {
            if (!IsValid(measurement))
                return false;

            _measurements.Add(measurement);
            return true;
        }

        public InsideHumidityMeasurement? GetLatestMeasurement()
        {
            return _measurements
                .OrderByDescending(m => DateTimeOffset.Parse(m.Timestamp))
                .FirstOrDefault();
        }
    }
}