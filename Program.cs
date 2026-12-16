using MeasurementServices.Api.Modules.InsideTemperatureModule.Endpoints;
using static MeasurementServices.Api.Modules.InsideTemperatureModule.Services.InsideTemperatureServices;



using MeasurementServices.Api.Modules.OutsideTemperatureModule.Endpoints;
using MeasurementServices.Api.Modules.OutsideTemperatureModule.Repositories;
using MeasurementServices.Api.Modules.OutsideTemperatureModule.Services;
using MeasurementServices.Api.Modules.InsideTemperatureModule.Repository;



var builder = WebApplication.CreateBuilder(args);


builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddAuthorization();

builder.Services.AddSingleton<InsideTemperatureRepository>();
builder.Services.AddScoped<InsideTemperatureService>();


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
app.MapDashboardEndpoints();
app.MapOutsideTemperatureEndpoints();
app.MapOutsideTemperatureDashboardEndpoints();

app.Run();
