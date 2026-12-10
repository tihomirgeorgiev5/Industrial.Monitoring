using Industrial.Monitoring.Api.Data;
using Industrial.Monitoring.Api.Hubs;
using Industrial.Monitoring.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHostedService<MachineSimulator>();

builder.Services.AddHostedService<TelemetryIngestService>();

builder.Services.AddDbContext<MonitoringDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));
builder.Services.AddSingleton<AlarmEvaluator>();

builder.Services.AddSignalR();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MonitoringDbContext>();
    db.Database.EnsureCreated();
}

app.MapHub<MonitoringHub>("/hubs/monitoring");

app.MapGet("/", () => "Hello World!");

app.MapGet("/api/alarms", async (MonitoringDbContext db) =>
    await db.Alarms
        .OrderByDescending(a => a.RaisedAt)
        .Take(50)
        .ToListAsync());

app.Run();
