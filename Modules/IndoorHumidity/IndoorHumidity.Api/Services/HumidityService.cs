using IndoorHumidity.Api.Models;

namespace IndoorHumidity.Api.Services
{
    public class HumidityService
    {
        private readonly List<HumidityMeasurement> _measurements = new();

        public bool IsValid(HumidityMeasurement measurement)
        {
            if (measurement == null)
                return false;

            if (measurement.Value < 0 || measurement.Value > 100)
                return false;

            if (measurement.Unit != "%")
                return false;

            if (string.IsNullOrWhiteSpace(measurement.DeviceId))
                return false;

            return true;
        }

        public bool AddMeasurement(HumidityMeasurement measurement)
        {
            if (!IsValid(measurement))
                return false;

            _measurements.Add(measurement);
            return true;
        }

        public HumidityMeasurement? GetLatestMeasurement()
        {
            return _measurements
                .OrderByDescending(m => m.Timestamp)
                .FirstOrDefault();
        }
    }
}