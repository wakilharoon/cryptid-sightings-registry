using CryptidRegistry.Api.Endpoints;
using CryptidRegistry.Api.Infrastructure;
using CryptidRegistry.Application.Cryptids;
using CryptidRegistry.Application.Cryptids.Interfaces;
using CryptidRegistry.Application.Sightings;
using CryptidRegistry.Application.Sightings.Interfaces;
using CryptidRegistry.Infrastructure.Persistence;
using CryptidRegistry.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// --- Register ---

// Database
var connectionString = builder.Configuration.GetConnectionString("CryptidDatabase")
    ?? throw new InvalidOperationException("Connection string 'CryptidDatabase' not found.");

builder.Services.AddDbContext<CryptidDbContext>(options =>
    options.UseSqlite(connectionString));

// JSON
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

// Repositories
builder.Services.AddScoped<ISightingRepository, SightingRepository>();
builder.Services.AddScoped<ICryptidRepository, CryptidRepository>();

// Services
builder.Services.AddScoped<CryptidService>();
builder.Services.AddScoped<SightingService>();

// OpenAPI
builder.Services.AddOpenApi();

// Validation
builder.Services.AddValidation();

// Exception handler
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

var app = builder.Build();

// --- Run ---

// Configure the HTTP request pipeline

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

var v1 = app.MapGroup("/v1");
v1.MapGroup("/cryptids").MapCryptidEndpoints();
v1.MapGroup("/cryptids/{cryptidId:guid}/sightings").MapCryptidSightingEndpoints();
v1.MapGroup("/sightings").MapSightingEndpoints();

app.MapGet("/", () => Results.Redirect("/scalar/v1"));

app.Run();
