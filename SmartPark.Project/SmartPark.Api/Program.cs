using Microsoft.OpenApi.Models;
using SmartPark.Api.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
    });

builder.Services.AddEndpointsApiExplorer();

// CORS policy for local development (allows requests from local frontends)
var devCorsPolicyName = "DevCors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(devCorsPolicyName, policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SmartPark API",
        Version = "v1",
        Description = "API para gerenciamento de estacionamentos."
    });
});

builder.Services.ConfigureServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Enable CORS (apply in all environments). In production, restrict this as needed.
app.UseCors(devCorsPolicyName);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SmartPark API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
