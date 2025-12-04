using AutoMapper.Extensions.ExpressionMapping;
using MassTransit;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using ZOHONexus.Infraestructure.Entity;
using ZOHONexus.Infraestructure.Repository.Implementation;
using ZOHONexus.Infraestructure.Repository.Interfaz;
using ZOHONexus.Transit.Configuration;
using ZOHONexus.Transit.Consumers;
using ZOHONexus.Transit.Publishers.Implementation;
using ZOHONexus.Transit.Publishers.Interface;
using ZOHONexus.Transit.Repository.Implementation;
using ZOHONexus.Transit.Repository.Interface;
using ZOHONexus.WebApi.Helper;
using Serilog;
using Transit.Contracts.Events;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

// ============================================================================
// 1. LOGGER CONFIGURATION (PRIMERO)
// ============================================================================
var logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();
builder.Logging.ClearProviders();
builder.Logging.AddSerilog(logger);
logger.Information("?? Iniciando aplicación ZOHONexus...");

// ============================================================================
// 2. CONTROLLERS Y MVC
// ============================================================================
builder.Services.AddControllers();

// ============================================================================
// 3. SWAGGER/OpenAPI
// ============================================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "Test API ZOHONexus", Version = "v1" });
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

// ============================================================================
// 4. CONFIGURATION OPTIONS (Antes de usarlas en servicios)
// ============================================================================
builder.Services.Configure<WakeUpOptions>(configuration.GetSection("WakeUpOptions"));
builder.Services.Configure<ElevenApiOptions>(configuration.GetSection("ElevenApiOptions"));
builder.Services.Configure<RabbitMQOptions>(configuration.GetSection("RabbitMQOptions"));
builder.Services.Configure<ZohoApiOptions>(configuration.GetSection("ZohoApiOptions"));

// ============================================================================
// 5. APPLICATION HANDLERS (Servicios de negocio)
// ============================================================================
builder.Services.AddTransient<IAccountHandler, AccountHandler>();
builder.Services.AddTransient<IContactsHandler, ContactsHandler>();
builder.Services.AddTransient<IProductsHandler, ProductsHandler>();
builder.Services.AddTransient<ISAPAuthenticateHandler, SAPAuthenticateHandler>();
builder.Services.AddTransient<IZohoAuthenticateHandler, ZohoAuthenticateHandler>();
builder.Services.AddTransient<IQuotedHandler, QuotedHandler>();
builder.Services.AddTransient<ISalesOrderHandler, SalesOrderHandler>();

// ============================================================================
// 6. TRANSIT SERVICES (Handlers y Publishers)
// ============================================================================
builder.Services.AddTransient<IBusinessPartnerToZohoHandler, BusinessPartnerToZohoHandler>();
builder.Services.AddTransient<IWakeUpService, WakeUpService>();
builder.Services.AddTransient<IAccountEventPublisher, AccountEventPublisher>();
builder.Services.AddTransient<ISalesOrderEventPublisher, SalesOrderEventPublisher>();

// ============================================================================
// 7. MASSTRANSIT CONFIGURATION
// ============================================================================
builder.Services.AddMassTransit(x =>
{
    // Configurar consumers con sus políticas de retry
    //cfg.Message<SalesOrderEvent>(e => e.SetEntityName("SalesOrderEvent"));

    x.AddConsumer<BusinessPartnerEventConsumer>(cfg =>
    {
        cfg.UseConcurrentMessageLimit(1);
        cfg.UseMessageRetry(retry => retry.Incremental(3, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2)));
    });

    x.AddConsumer<ItemEventConsumer>(cfg =>
    {
        cfg.UseConcurrentMessageLimit(1);
        cfg.UseMessageRetry(retry => retry.Incremental(3, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2)));
    });

    x.AddConsumer<SalesOrderEventConsumer>(cfg =>
    {
        cfg.UseConcurrentMessageLimit(1);
        cfg.UseMessageRetry(retry => retry.Incremental(3, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2)));
    });

    // Configurar RabbitMQ
    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitMqSettings = context.GetRequiredService<IOptions<RabbitMQOptions>>().Value;

        // Configuración de host
        cfg.Host(
            new Uri($"rabbitmq://{rabbitMqSettings.Host ?? "localhost"}:" +
                   $"{(rabbitMqSettings.Port != 0 ? rabbitMqSettings.Port : 5672)}" +
                   $"{rabbitMqSettings.VirtualHost}"),
            h =>
            {
                h.Username(rabbitMqSettings.User);
                h.Password(rabbitMqSettings.Password);
                // IMPORTANTE: Configurar reconexión automática
                h.RequestedConnectionTimeout(TimeSpan.FromSeconds(30));
                h.PublisherConfirmation = true;
            });

        // Configurar mensajes (exchanges)
        cfg.Message<AccountEvent>(e => e.SetEntityName("AccountEvent"));
        cfg.Message<SalesOrderEvent>(e => e.SetEntityName("SalesOrderEvent"));

        // Configuración de serialización
        cfg.ClearSerialization();
        cfg.AddRawJsonSerializer();
        cfg.UseRawJsonDeserializer();

        // Configurar receive endpoints
        cfg.ReceiveEndpoint("BusinessPartnerEvent", delegate (IRabbitMqReceiveEndpointConfigurator e)
        {
            logger.Information("?? Configurando receive endpoint: BusinessPartnerEvent");
            e.ConfigureConsumer<BusinessPartnerEventConsumer>(context);
            e.UseInMemoryOutbox(context); // Updated to use the IRegistrationContext overload as per the deprecation notice.
            e.UseMessageRetry(r =>
            {
                r.Incremental(3, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));
            });

            // Configurar concurrencia para evitar procesamiento paralelo
            e.ConcurrentMessageLimit = 1;
            e.PrefetchCount = 1;
            // ¡IMPORTANTE! Agregar este log para debugging
            e.ConfigureConsumeTopology = true; // Cambiar a true
        });

        cfg.ReceiveEndpoint("ItemEvent", delegate (IRabbitMqReceiveEndpointConfigurator e)
        {
            // Log cuando se configure el endpoint
            logger.Information("?? Configurando receive endpoint: ItemEvent");

            e.ConfigureConsumer<ItemEventConsumer>(context);
            e.UseInMemoryOutbox(context);
            e.UseMessageRetry(r => r.Incremental(3, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1)));
            e.ConcurrentMessageLimit = 1;
            e.PrefetchCount = 1;
            e.ConfigureConsumeTopology = true;

        });

        cfg.ReceiveEndpoint("SalesOrderEvent", delegate (IRabbitMqReceiveEndpointConfigurator e)
        {
            logger.Information("?? Configurando receive endpoint: SalesOrderEvent");
            e.ConfigureConsumer<SalesOrderEventConsumer>(context);
            e.UseInMemoryOutbox(context);
            e.UseMessageRetry(r => r.Incremental(3, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1)));
            e.ConcurrentMessageLimit = 1;
            e.PrefetchCount = 1;
            e.ConfigureConsumeTopology = true;
        });

        cfg.ConfigureEndpoints(context);
    });
});

logger.Information("?? MassTransit configured for queues: BusinessPartnerEvent, ItemEvent, SalesOrderEvent");

// ============================================================================
// 8. HEALTH CHECKS (DESPUÉS DE MASSTRANSIT)
// ============================================================================
builder.Services.AddHealthChecks()
    .AddCheck<RabbitMqHealthCheck>("rabbitmq",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "ready", "external" })
    .AddCheck<MassTransitHealthCheck>("masstransit",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "ready" })
    .AddCheck("self",
        () => HealthCheckResult.Healthy("Application is running"),
        tags: new[] { "ready" })
    .AddCheck("memory", () =>
    {
        var allocated = GC.GetTotalMemory(forceFullCollection: false);
        var mb = allocated / 1024 / 1024;
        return mb < 500
            ? HealthCheckResult.Healthy($"Memory usage: {mb}MB")
            : HealthCheckResult.Degraded($"High memory usage: {mb}MB");
    }, tags: new[] { "resource" });

logger.Information("? Health checks configured");

// ============================================================================
// 9. OTRAS CONFIGURACIONES
// ============================================================================
builder.Services.AddAutoMapper(cfg => { cfg.AddExpressionMapping(); },
    AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.IsEssential = true;
});

logger.Information("? Configuraciones iniciales completadas");

// ============================================================================
// 10. BUILD APP
// ============================================================================
var app = builder.Build();

// ============================================================================
// 11. INICIAR MASSTRANSIT
// ============================================================================
try
{
    var busControl = app.Services.GetRequiredService<IBusControl>();
    await busControl.StartAsync();
    logger.Information("? MassTransit bus started successfully");
}
catch (Exception ex)
{
    logger.Error(ex, "? Error starting MassTransit bus");
    // No lanzar la excepción para permitir que la app inicie
    // y los health checks reporten el problema
}

// ============================================================================
// 12. HEALTH CHECK ENDPOINTS (ANTES DEL MIDDLEWARE PIPELINE)
// ============================================================================
app.MapHealthChecks("/api/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    AllowCachingResponses = false,
    ResultStatusCodes =
    {
        [HealthStatus.Healthy] = StatusCodes.Status200OK,
        [HealthStatus.Degraded] = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
    }
});

app.MapHealthChecks("/api/health/live", new HealthCheckOptions
{
    Predicate = _ => false  // No ejecutar checks, solo retornar 200
});

// ============================================================================
// 13. MIDDLEWARE PIPELINE
// ============================================================================
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

logger.Information("?? Aplicación ZOHONexus iniciada correctamente");

app.Run();