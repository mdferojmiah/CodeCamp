using learning_signalir.Hubs;

var builder = WebApplication.CreateBuilder(args);

var redisConnectionString = builder.Configuration.GetConnectionString("Redis");

builder.WebHost.UseUrls("http://localhost:6970");
builder.Services
    .AddSignalR()
    .AddStackExchangeRedis(redisConnectionString!, options =>
    {
        options.Configuration.ChannelPrefix = "ChatHub";
    });

var app = builder.Build();

app.UseWebSockets();

app.MapHub<ChatHub>("/chat");

app.Run();
