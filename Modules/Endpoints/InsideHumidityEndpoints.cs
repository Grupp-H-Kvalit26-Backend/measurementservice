using MeasurmentServices.Api.Modules.Models;
using static MeasurmentServices.Api.Modules.Services.InsideHumidityServices;

namespace MeasurmentServices.Api.Modules.Endpoints
{
    public static class InsideHumidityEndpoints
    {
        public static void MapInsideHumidityEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/measurements/inside/humidity");

            // POST - Ta emot inomhusluftfuktighet
            group.MapPost("/", (InsideHumidityMeasurement measurement,
                InsideHumidityService service) =>
            {
                if (!service.AddMeasurement(measurement))
                {
                    return Results.BadRequest("Ogiltig luftfuktighetsmätning");
                }

                return Results.Ok(measurement);
            });

            // GET - Hämta senaste inomhusluftfuktigheten
            group.MapGet("/", (InsideHumidityService service) =>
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