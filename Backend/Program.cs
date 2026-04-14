using System.Text.Json.Serialization;
using Backend.Converters;
using Backend.Endpoints;
using Backend.Extensions;
using Backend.Middleware;

var builder = WebApplication.CreateBuilder(args);

// --- Service Registration ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//all DI in one place
builder.Services.AddApplicationServices();
builder.Services.AddCustomCors(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.SerializerOptions.Converters.Add(new TicketStatusConverter());
});

var app = builder.Build();

// --- Middleware Pipeline ---
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseCustomCors();
app.UseAuthentication();
app.UseAuthorization();

// --- Endpoint Mapping ---
app.MapAuthEndpoints();
app.MapTicketEndpoints();

app.Run();
