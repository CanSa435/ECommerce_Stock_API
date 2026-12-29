using MassTransit;
using Microsoft.OpenApi;
using Payment.API.Consumers;
using Shared.Events;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "PaymentAPI", Version = "v1" });
});
builder.Services.AddMassTransit((context) =>
{
    context.AddConsumer<StockReservedEventConsumer>();
    context.UsingRabbitMq((context, _configurator) =>
    {
        _configurator.Host(builder.Configuration["RabbitMQ"]);
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI(ui =>
{
    ui.SwaggerEndpoint("/swagger/v1/swagger.json", "Payment Microservice");
});

app.MapControllers();
app.Run();


