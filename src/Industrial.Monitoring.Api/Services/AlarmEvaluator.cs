using Industrial.Monitoring.Api.Models;

namespace Industrial.Monitoring.Api.Services
{
    public class AlarmEvaluator
    {
        private readonly Dictionary<(string Machine, string Sensor), string> _active = new();

        private void Check(string machineId, string name, string sensor, string unit, double value, double warn, double critical, List<Alarm> result)
        {
            // 1. Key: remember the level separately for each machine + sensor pair
            var key = (machineId, sensor);

            // 2. Severity level for this value
            string? severity = value >= critical ? "Critical"
                 : value >= warn ? "Warning"
                 : null;

            // 3. No threshold exceeded: forget the state and exit
            if (severity is null)
            {
                _active.Remove(key);
                return;
            }

            // 4. Read the previous level and decide whether this is a new alarm
            var previous = _active.GetValueOrDefault(key);
            bool raise = previous is null || (previous == "Warning" && severity == "Critical");

            // 5. Remember the new level and, if needed, add an alarm
            _active[key] = previous == "Critical" ? "Critical" : severity;

            if (raise)
            {
                var threshold = severity == "Critical" ? critical : warn;
                result.Add(new Alarm
                {
                    // fill in: MachineId, Severity, Sensor, Message, Value, Threshold, RaisedAt
                    MachineId = machineId,
                    Sensor = sensor,
                    Severity = severity,
                    Value = value,
                    Threshold = threshold,
                    Message = $"{name}: {sensor} {value} {unit} (threshold {threshold} {unit})",
                    RaisedAt = DateTime.UtcNow
                });
            }
        }

        public List<Alarm> Evaluate(TelemetryMessage msg)
        {
            var result = new List<Alarm>();

            Check(msg.MachineId, msg.Name, "Temperature", "°C", msg.Temperature, 85, 95, result);
            Check(msg.MachineId, msg.Name, "Pressure", "bar", msg.Pressure, 8.0, 9.5, result);
            Check(msg.MachineId, msg.Name, "Rpm", "rpm", msg.Rpm, 3300, 3700, result);

            return result;

        }
    }
}
