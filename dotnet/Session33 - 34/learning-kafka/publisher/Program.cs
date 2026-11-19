using publisher.Models;
using publisher.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<LogProducer>();

var app = builder.Build();
app.UseHttpsRedirection();

app.MapPost("/api/logs", async (LogEntryRequest request, LogProducer producer) =>
{
    var errors = new List<string>();

    if(!new[] {"DEBUG", "INFO", "WARN", "ERROR", "FATAL" }.Contains(request.Level.ToUpperInvariant()))
    {
        errors.Add("'level' must be one of: DEBUG, INFO, WARN, ERROR, FATAL");
    }

    if(string.IsNullOrWhiteSpace(request.Service) || request.Service.Length > 100)
    {
        errors.Add("'service' is required: (max 100 chars)");
    }

    if(string.IsNullOrWhiteSpace(request.Message) || request.Message.Length > 1000)
    {
        errors.Add("'message' is required: (max 1000 chars)");
    }

    var response = await producer.ProduceAsync(request);

    return Results.Accepted("/api/logs", response);
});

app.Run();
