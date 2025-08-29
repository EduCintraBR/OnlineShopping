using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using OnlineShopping.Pedidos.Api.Endpoints;
using OnlineShopping.Pedidos.Application.UseCases.Pedidos.Commands;
using OnlineShopping.Pedidos.Domain.Repositories;
using OnlineShopping.Pedidos.Infrastructure;
using OnlineShopping.Pedidos.Infrastructure.ReadModel;
using OnlineShopping.Pedidos.Infrastructure.Repositories.OnlineShopping.Pedidos.Infrastructure.Repositories;
using Serilog;
using System.Reflection;

// 1. Configuração inicial do Serilog para capturar logs durante a inicialização.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Iniciando o host da API de Pedidos...");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // 2. Configuração completa do Serilog, lendo do appsettings.json
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console());

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new() { Title = "OnlineShopping - Pedidos API", Version = "v1" });
    });

    // --- INJEÇÃO DE DEPENDÊNCIA (DI) ---

    // Pega as connection strings
    var eventStoreConnectionString = builder.Configuration.GetConnectionString("EventStore");
    // Crie uma nova connection string para o banco de leitura, pode ser o mesmo banco por enquanto
    var readDatabaseConnectionString = builder.Configuration.GetConnectionString("ReadDatabase");

    // 1. Registra o DbContext do Event Store (Write side)
    builder.Services.AddDbContext<EventStoreDbContext>(options =>
        options.UseSqlServer(eventStoreConnectionString));

    // 2. Registra o DbContext do Read Model (Read side)
    builder.Services.AddDbContext<PedidosReadDbContext>(options =>
        options.UseSqlServer(readDatabaseConnectionString));

    // 3. Registro do repositório (Write side)
    builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();

    // 4. Registro do MediatR (escaneia o assembly da Application por Handlers)
    builder.Services.AddMediatR(cfg =>
        cfg.RegisterServicesFromAssembly(typeof(CreatePedidoCommand).Assembly));

    // 5. Registro do FluentValidation (agora escaneia o assembly da Application)
    builder.Services.AddValidatorsFromAssembly(typeof(CreatePedidoCommandValidator).Assembly);

    // 6. Registro do repositório (Interface do Domínio -> Implementação da Infraestrutura)
    builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();

    // 7. Registro do Mapster
    var typeAdapterConfig = TypeAdapterConfig.GlobalSettings;
    typeAdapterConfig.Scan(Assembly.GetExecutingAssembly()); // Escaneia por IRegister
    builder.Services.AddSingleton(typeAdapterConfig);
    builder.Services.AddScoped<IMapper, ServiceMapper>();


    // --- PIPELINE DE MIDDLEWARE ---

    var app = builder.Build();

    // Adiciona o middleware de logging de requisições do Serilog
    app.UseSerilogRequestLogging();

    // Em ambiente de desenvolvimento, habilita a UI do Swagger
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Pedidos API V1");
            c.RoutePrefix = string.Empty; // Acessar Swagger na raiz
        });
    }

    app.UseHttpsRedirection();

    // Mapeia os endpoints (que agora usarão MediatR)
    app.MapPedidoEndpoints();

    // --- EXECUÇÃO ---
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "O host da aplicação terminou inesperadamente.");
}
finally
{
    Log.CloseAndFlush();
}
