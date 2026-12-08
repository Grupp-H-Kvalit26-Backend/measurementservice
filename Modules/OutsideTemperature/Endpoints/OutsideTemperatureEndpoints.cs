
using MeasurementServices.Api.Modules.OutsideTemperature.Models;
using MeasurementServices.Api.Modules.OutsideTemperature.Services;

namespace MeasurementServices.Api.Modules.OutsideTemperature.Endpoints
{
    public static class OutsideTemperatureEndpoints
    {
        public static void MapOutsideTemperatureEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/measurements/outside/temperature");

            // POST - Ta emot utomhustemperatur
            group.MapPost("/", (OutsideTemperatureMeasurement measurement,
                OutsideTemperatureService service) =>
            {
                service.AddMeasurement(measurement);
                return Results.Ok(measurement);
            });

            // GET - Hämta senaste utomhustemperaturen
            group.MapGet("/", (OutsideTemperatureService service) =>
            {
                var measurement = service.GetLatestMeasurement();

                if (measurement == null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(measurement);
            });
        }
    }
}
