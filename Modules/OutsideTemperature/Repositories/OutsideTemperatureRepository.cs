
using MeasurementServices.Api.Modules.OutsideTemperature.Models;


namespace MeasurementServices.Api.Modules.OutsideTemperature.Repositories
{
    public class OutsideTemperatureRepository
    {
        private readonly List<OutsideTemperatureMeasurement> _measurements = new();

        public void Add(OutsideTemperatureMeasurement measurement)
        {
            _measurements.Add(measurement);
        }

        public List<OutsideTemperatureMeasurement> GetAll()
        {
            return _measurements;
        }

        public OutsideTemperatureMeasurement? GetLatest()
        {
            return _measurements
                .OrderByDescending(m => m.Timestamp)
                .FirstOrDefault();
        }
    }
}
