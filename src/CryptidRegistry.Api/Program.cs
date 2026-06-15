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

// Bind the repository interfaces to their EF implementations.
builder.Services.AddScoped<ISightingRepository, SightingRepository>();
builder.Services.AddScoped<ICryptidRepository, CryptidRepository>();

// OpenAPI document generation.
builder.Services.AddOpenApi();

var app = builder.Build();

// --- Run ---

// Configure the HTTP request pipeline

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "Cryptid Registry API");

app.Run();