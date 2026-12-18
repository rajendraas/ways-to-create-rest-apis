using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using SampleASPWebAPI.AppContext;
using SampleASPWebAPI.Repositories;
using SampleASPWebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<CityService>();
builder.Services.AddScoped<CityRepository>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register MySqlDataSource for Dependency Injection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var serverVersion = ServerVersion.AutoDetect(connectionString);

// 1. Register MySqlDataSource (manages the connection pool)
builder.Services.AddSingleton(_ => new MySqlDataSource(connectionString!));

// 2. Pass the MySqlDataSource into AppDbContext
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var dataSource = serviceProvider.GetRequiredService<MySqlDataSource>();
    options.UseMySql(dataSource, serverVersion);
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
