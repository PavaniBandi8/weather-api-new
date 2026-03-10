using WeatherApi.Services;
using WeatherApi.Configurations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var apiSettings = new ApiSettings
{
    ApiKey = "70fe940339345bd181dc038297048aed",
    BaseUrl = "https://api.openweathermap.org/data/2.5/weather"
};

builder.Services.AddSingleton(apiSettings);

builder.Services.AddHttpClient<IWeatherService, WeatherService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
