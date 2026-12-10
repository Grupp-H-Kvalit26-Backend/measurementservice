using Microsoft.AspNetCore.Mvc;
using IndoorHumidity.Api.Models;
using IndoorHumidity.Api.Services;

namespace IndoorHumidity.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HumidityController : ControllerBase
    {
        private readonly HumidityService _humidityService;

        public HumidityController(HumidityService humidityService)
        {
            _humidityService = humidityService;
        }

        [HttpPost]
        public IActionResult AddMeasurement(HumidityMeasurement measurement)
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