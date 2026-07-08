using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using PerformanceDotNet.Messaging.Configuration;
using PerformanceDotNet.Messaging.Connection;
using PerformanceDotNet.Messaging.Producer;
using PerformanceDotNet.Messaging.Consumer;
using PerformanceDotNet.Messaging.BackgroundServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddMemoryCache();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:ConnectionString"];

    options.InstanceName = "PerformanceDotNet:";
});

builder.Services.AddDbContextPool<PerformanceDotNetContext>(
    options =>
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            sqlOptions =>
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null
                )
        );
    },
    poolSize: 256
);

//rabbitmq
builder.Services.Configure<RabbitMqOptions>(
    builder.Configuration.GetSection(RabbitMqOptions.SectionName)
);

builder.Services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();

builder.Services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();

builder.Services.AddScoped<OrderConsumer>();

builder.Services.AddHostedService<RabbitMqConsumerService>();

//end of rabbitmq
builder.Services.AddScoped<DataSeeder>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PerformanceDotNetContext>();

    // await db.Database.MigrateAsync();
    // var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();

    // await seeder.SeedAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
