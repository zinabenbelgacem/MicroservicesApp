using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrdersAPI.Consumer;
using OrdersAPI.Data;
using Shared.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ Configuration MassTransit AVEC LOGS
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ProductCreatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", 4001, "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // ✅ LOGS MASSTRANSIT
        cfg.ConfigureEndpoints(context);

        Console.WriteLine("✅ Configuration RabbitMQ chargée");
    });
});

// ✅ ACTIVER LES LOGS MASSTRANSIT
builder.Services.AddOptions<MassTransitHostOptions>()
    .Configure(options =>
    {
        options.WaitUntilStarted = true;
        options.StartTimeout = TimeSpan.FromSeconds(30);
        options.StopTimeout = TimeSpan.FromSeconds(30);
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// ✅ MESSAGE DE DÉMARRAGE
Console.WriteLine("🚀 OrdersAPI démarré");
Console.WriteLine("📡 Tentative de connexion à RabbitMQ...");

app.Run();