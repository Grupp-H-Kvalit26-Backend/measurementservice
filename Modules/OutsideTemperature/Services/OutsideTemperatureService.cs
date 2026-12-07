using MeasurementServices.Api.Modules.OutsideTemperature.Models;
using MeasurementServices.Api.Modules.OutsideTemperature.Repositories;

namespace MeasurementServices.Api.Modules.OutsideTemperature.Services
{
    public class OutsideTemperatureService
    {
        private readonly OutsideTemperatureRepository _repository;

        public OutsideTemperatureService(OutsideTemperatureRepository repository)
        {
            _repository = repository;
        }

        public void AddMeasurement(OutsideTemperatureMeasurement measurement)
        {
            _repository.Add(measurement);
        }

        public OutsideTemperatureMeasurement? GetLatestMeasurement()
        {
            return _repository.GetLatest();
        }
    }
}