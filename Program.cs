using CleanSky.Api.Data;
using CleanSky.Api.Providers;
using CleanSky.Api.Services;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// DbContext
// MongoDB Connection
builder.Services.AddSingleton<IMongoClient>(s =>
    new MongoClient("mongodb+srv://sabreenattalh_db_user:sk7v50hucwy8vpo3@cluster0.lm3lmbk.mongodb.net/MyAppDB?retryWrites=true&w=majority"));

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Services & Providers
builder.Services.AddScoped<IAirQualityProvider, DummyAirQualityProvider>();
builder.Services.AddHttpClient<PowerApiService>();

builder.Services.AddScoped<AirQualityService>();
builder.Services.AddScoped<ForecastService>();
builder.Services.AddScoped<AlertService>();

// ? CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", p => p
        .WithOrigins("http://localhost:3000", "http://localhost:5173") // React
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

// Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middlewares
app.UseCors("frontend");
app.UseHttpsRedirection();
app.UseAuthorization();

// Controllers Map
app.MapControllers();

app.Run();
