using MeasurmentServices.Api.Modules.Endpoints;
using MeasurmentServices.Api.Modules.Repository;
using static MeasurmentServices.Api.Modules.Services.InsideTemperatureServices;
using static MeasurmentServices.Api.Modules.Services.InsideHumidityServices;


using MeasurementServices.Api.Modules.OutsideTemperature.Endpoints;
using MeasurementServices.Api.Modules.OutsideTemperature.Repositories;
using MeasurementServices.Api.Modules.OutsideTemperature.Services;



var builder = WebApplication.CreateBuilder(args);


builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddAuthorization();

builder.Services.AddSingleton<InsideTemperatureRepository>();
builder.Services.AddScoped<InsideTemperatureService>();
builder.Services.AddSingleton<InsideHumidityRepository>();
builder.Services.AddScoped<InsideHumidityService>();

builder.Services.AddAuthorization();


builder.Services.AddSingleton<OutsideTemperatureRepository>();
builder.Services.AddScoped<OutsideTemperatureService>();


builder.Services.AddCors(x =>



{
    x.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });

}
);

var app = builder.Build();



app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();

app.MapOpenApi();
app.MapInsTemperatureEndpoints();
app.MapInsideHumidityEndpoints();
app.MapDashboardEndpoints();
app.MapOutsideTemperatureEndpoints();
app.MapOutsideTemperatureDashboardEndpoints();

app.Run();
