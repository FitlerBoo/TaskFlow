using System.Runtime.Serialization;
using TaskFlow.API.Extensions;
using TaskFlow.Application;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Version = "v1",
        Title = "TaskFlow API",
        Description = "API для системы управления проектами TaskFlow",
        Contact = new()
        {
            Name = "TaskFlow Team",
            Email = "support@taskflow.com"
        }
    });
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();


var app = builder.Build();

// Database initialization
await app.InitializeDatabase();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskFlow API v1");
        options.RoutePrefix = "swagger";
        options.DisplayRequestDuration();
        options.EnableTryItOutByDefault();
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
