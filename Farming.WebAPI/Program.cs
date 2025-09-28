using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Farming.Application.Interfaces;
using Farming.Application.Services;
using Farming.Infrastructure.Repositories;
using Farming.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Register AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// Register FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Dependency Injection
builder.Services.AddScoped<ICropService, CropService>();
builder.Services.AddScoped<CropRepository>();
builder.Services.AddScoped<FarmRepository>();
builder.Services.AddScoped<WeatherApiClient>();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();