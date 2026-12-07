using MeasurementServices.Api.Modules.OutsideTemperature.Repositories;
using MeasurementServices.Api.Modules.OutsideTemperature.Services;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddValidation();
builder.Services.AddOpenApi();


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


app.Run();

