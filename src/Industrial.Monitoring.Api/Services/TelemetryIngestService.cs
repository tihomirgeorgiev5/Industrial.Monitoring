using Industrial.Monitoring.Api.Data;
using Industrial.Monitoring.Api.Models;
using MQTTnet;
using MQTTnet.Client;
using System.Text;
using System.Text.Json;
using Industrial.Monitoring.Api.Hubs;   // namespace of MonitoringHub
using Microsoft.AspNetCore.SignalR;     // IHubContext and SendAsync


namespace Industrial.Monitoring.Api.Services
{
    public class TelemetryIngestService : BackgroundService
    {
        private readonly ILogger<TelemetryIngestService> _logger;

        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _scopeFactory;
        
        private readonly AlarmEvaluator _evaluator;

        private readonly IHubContext<MonitoringHub> _hub;
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        public TelemetryIngestService(ILogger<TelemetryIngestService> logger,IServiceScopeFactory scopeFactory,AlarmEvaluator evaluator, IConfiguration configuration, IHubContext<MonitoringHub> hub)
        {
            _logger = logger;
            _configuration = configuration;
            _scopeFactory = scopeFactory;
            _evaluator = evaluator;
            _hub = hub;
        }

        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            var factory = new MqttFactory();
            using var client = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(_configuration["Mqtt:Host"] ?? "localhost", int.Parse(_configuration["Mqtt:Port"] ?? "1883"))
                .Build();

            await client.ConnectAsync(options, ct);

            _logger.LogInformation("Connected to MQTT broker");

            client.ApplicationMessageReceivedAsync += async e =>
            {
                var payload = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);

                var msg = JsonSerializer.Deserialize<TelemetryMessage>(payload, JsonOptions);
                if (msg is null) return;

                var alarms = _evaluator.Evaluate(msg);

                foreach (var alarm in alarms)
                    _logger.LogWarning("ALARM {Severity}: {Message}", alarm.Severity, alarm.Message);

                _logger.LogInformation("{MachineId}: {Rpm} rpm, {Temp} °C, {Pressure} bar",
                    msg.MachineId, msg.Rpm, msg.Temperature, msg.Pressure);

                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<MonitoringDbContext>();

                db.Readings.Add(new Reading
                {
                    MachineId = msg.MachineId,
                    Rpm = msg.Rpm,
                    Temperature = msg.Temperature,
                    Pressure = msg.Pressure,
                    Timestamp = msg.Timestamp
                });

                db.Alarms.AddRange(alarms);
                await db.SaveChangesAsync(ct);
                await _hub.Clients.All.SendAsync("telemetry", msg, ct);

                foreach (var alarm in alarms)
                    await _hub.Clients.All.SendAsync("alarm", alarm, ct);



            };

            await client.SubscribeAsync(
                factory.CreateSubscribeOptionsBuilder()
                    .WithTopicFilter("machines/+/telemetry")
                    .Build(), ct);

            await Task.Delay(Timeout.Infinite, ct);


        }
    }
}
