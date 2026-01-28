using Microsoft.EntityFrameworkCore;
using ApiVehiculoCliente.Data;
using ApiVehiculoCliente.Middleware;
using ApiVehiculoCliente.Services;
using Consul;

var builder = WebApplication.CreateBuilder(args);

// Configurar DbContext con PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Verificar si Consul está habilitado
var consulEnabled = builder.Configuration.GetValue<bool>("Consul:Enabled", true);

if (consulEnabled)
{
    // Configurar Consul
    builder.Services.AddSingleton<IConsulClient>(_ =>
        new ConsulClient(cfg =>
        {
            var consulHost = builder.Configuration["Consul:Host"] ?? "localhost";
            var consulPort = int.Parse(builder.Configuration["Consul:Port"] ?? "8500");
            cfg.Address = new Uri($"http://{consulHost}:{consulPort}");
        }));
}

// Registrar el servicio de monitoreo del Gateway
builder.Services.AddHostedService<GatewayStatusService>();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Registrar servicio en Consul solo si está habilitado
if (consulEnabled)
{
    var consul = app.Services.GetRequiredService<IConsulClient>();
    var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();

    var serviceName = builder.Configuration["Consul:ServiceName"] ?? "vehiculocliente-service";
    var serviceId = builder.Configuration["Consul:ServiceId"] ?? $"{serviceName}-{Guid.NewGuid()}";
    var serviceHost = builder.Configuration["Consul:ServiceHost"] ?? "localhost";
    var servicePort = int.Parse(builder.Configuration["Consul:ServicePort"] ?? "5004");

    var registration = new AgentServiceRegistration()
    {
        ID = serviceId,
        Name = serviceName,
        Address = serviceHost,
        Port = servicePort,
        Check = new AgentServiceCheck()
        {
            HTTP = $"http://{serviceHost}:{servicePort}/api/gateway-status/status",
            Interval = TimeSpan.FromSeconds(10),
            Timeout = TimeSpan.FromSeconds(5)
        }
    };

    lifetime.ApplicationStarted.Register(async () =>
    {
        try
        {
            await consul.Agent.ServiceRegister(registration);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ No se pudo registrar en Consul: {ex.Message}");
        }
    });

    lifetime.ApplicationStopping.Register(async () =>
    {
        try
        {
            await consul.Agent.ServiceDeregister(serviceId);
        }
        catch { }
    });
}

// Middleware para validar que las peticiones vengan del Gateway
app.UseGatewayAuth();

app.UseAuthorization();
app.MapControllers();

app.Run();
