using Application;
using HandoverTrackingSystem.BackgroundServices;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Contexts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddApplicationServices();

// Added background job 
builder.Services.AddHostedService<AutoSubmitReportsBackgroundService>();
builder.Services.AddHostedService<AutoCancelHandoversBackgroundService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// new CORS service
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAngular"); // new line for CORS

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
