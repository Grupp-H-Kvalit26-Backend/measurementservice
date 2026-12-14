
using MeasurmentServices.Api.Modules.Models;

namespace MeasurmentServices.Api.Modules.Repository
{
    public class InsideHumidityRepository
    {
        private readonly List<InsideHumidityMeasurement> _measurements = [];

        public void Add(InsideHumidityMeasurement measurement)
        {
            _measurements.Add(measurement);
        }

        public List<InsideHumidityMeasurement> GetAll() => _measurements;

        public InsideHumidityMeasurement? GetLatest()
        {
            return _measurements
                .OrderByDescending(m => m.Timestamp)
                .FirstOrDefault();
        }
    }
}
