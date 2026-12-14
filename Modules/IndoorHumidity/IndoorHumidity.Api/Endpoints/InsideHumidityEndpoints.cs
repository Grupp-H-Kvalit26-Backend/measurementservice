using Microsoft.AspNetCore.Mvc;
using IndoorHumidity.Api.Models;
using IndoorHumidity.Api.Services;

namespace IndoorHumidity.Api.Endpoints
{
    [ApiController]
    [Route("api/[controller]")]
    public class InsideHumidityEndpoints : ControllerBase
    {
        private readonly InsideHumidityServices _humidityService;

        public InsideHumidityEndpoints(InsideHumidityServices humidityService)
        {
            _humidityService = humidityService;
        }

        [HttpPost]
        public IActionResult AddMeasurement(InsideHumidityMeasurement measurement)
        {
            if (!_humidityService.AddMeasurement(measurement))
            {
                return BadRequest("Invalid humidity measurement");
            }

            return Ok("Measurement received");
        }

        [HttpGet]
        public IActionResult GetLatestMeasurement()
        {
            var measurement = _humidityService.GetLatestMeasurement();

            if (measurement == null)
            {
                return NotFound("No measurements available");
            }

            return Ok(measurement);
        }
    }
}