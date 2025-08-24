using Microsoft.EntityFrameworkCore;
using OnlineShopping.Pedidos.Endpoints;
using OnlineShopping.Pedidos.Infrastructure;
using OnlineShopping.Shared.Messaging;

var builder = WebApplication.CreateBuilder(args);

// SQL Server
builder.Services.AddDbContext<EventStoreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EventStore")));

// RabbitMQ
builder.Services.AddSingleton(new RabbitMqService("pedidos"));

var app = builder.Build();

// Registrar endpoints
app.MapPedidoEndpoints();

app.Run();
