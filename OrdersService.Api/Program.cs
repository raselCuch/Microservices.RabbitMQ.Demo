using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MassTransit;

using OrdersService.Api.Orders.Validators;
using OrdersService.Api.Orders.Endpoints;
using OrdersService.Api.Data;
using OrdersService.Api.Services;
using OrdersService.Api.Consumers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<StockRejectedConsumer>();
    x.AddConsumer<PaymentCompletedConsumer>();
    x.AddConsumer<PaymentFailedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ConfigureEndpoints(context);
    });
});


builder.Services.AddScoped<OrdersDomainService>();

builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrdersDb"))
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapOrdersEndpoints();

app.Run();
