using Microsoft.EntityFrameworkCore;
using FluentValidation;
using OrdersService.Api.Orders.Validators;
using OrdersService.Api.Data;
using OrdersService.Api.Orders.Endpoints;
using OrdersService.Api.Services;

var builder = WebApplication.CreateBuilder(args);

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
