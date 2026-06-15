using CryptidRegistry.Api.Endpoints;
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

// The database connection, read from configuration.
var connectionString = builder.Configuration.GetConnectionString("CryptidDatabase")
    ?? throw new InvalidOperationException("Connection string 'CryptidDatabase' not found.");

builder.Services.AddDbContext<CryptidDbContext>(options =>
    options.UseSqlite(connectionString));

// Repositories DI
builder.Services.AddScoped<ISightingRepository, SightingRepository>();
builder.Services.AddScoped<ICryptidRepository, CryptidRepository>();

// Services DI
builder.Services.AddScoped<CryptidService>();
builder.Services.AddScoped<SightingService>();

// OpenAPI document generation.
builder.Services.AddOpenApi();

// Validation
builder.Services.AddValidation();

var app = builder.Build();

// --- Run ---

// Configure the HTTP request pipeline

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

var v1 = app.MapGroup("/v1");
v1.MapGroup("/cryptids").MapCryptidEndpoints();
v1.MapGroup("/cryptids/{cryptidId:guid}/sightings").MapCryptidSightingEndpoints();
v1.MapGroup("/sightings").MapSightingEndpoints();

app.MapGet("/", () => Results.Redirect("/scalar/v1"));

app.Run();
