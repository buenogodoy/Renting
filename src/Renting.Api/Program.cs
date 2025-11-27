using System.Reflection;
using Microsoft.OpenApi.Models;
using Renting.Api.BackgroundJobs;
using Renting.Api.Presenters;
using Renting.Api.Validation;
using Renting.Application.Contracts;
using Renting.Application.Mediator;
using Renting.Application.UseCases.CreateVehicle;
using Renting.Domain.Ports;
using Renting.Domain.Services;
using Renting.Infrastructure.InMemory;

var builder = WebApplication.CreateBuilder(args);

// MVC + validation filter
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Renting Service API",
        Version = "v1"
    });
});

// Maps the application output port abstraction to the Web API presenter implementation
builder.Services.AddScoped(typeof(IOutputPort<>), typeof(WebApiPresenter<>));

// In-memory repositories must live across HTTP requests
builder.Services.AddSingleton<IVehicleRepository, VehicleRepository>();
builder.Services.AddSingleton<IRentalRepository, RentalRepository>();
builder.Services.AddSingleton<IUnitOfWork, UnitOfWork>();

// Domain services
builder.Services.AddScoped<RentalPolicy>();

// Custom mediator (scans application assembly for handlers)
builder.Services.AddApplicationMediator(typeof(CreateVehicleHandler).Assembly);

// Custom validators (Fluent-like implementation)
builder.Services.AddCustomValidators(Assembly.GetExecutingAssembly());

// Background job that retires vehicles older than the configured age threshold
builder.Services.AddHostedService<VehicleRetirementBackgroundService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

/// <summary>
/// Entry point type for integration and end-to-end tests.
/// </summary>
public partial class Program
{
}
