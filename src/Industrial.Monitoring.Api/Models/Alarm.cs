namespace Industrial.Monitoring.Api.Models
{
    public class Alarm
    {
        public int Id { get; set; }

        public string MachineId { get; set; } = null!;

        public string Severity { get; set; } = null!;

        public string Sensor { get; set; } = null!;

        public string Message { get; set; } = null!;

        public double Value { get; set; }

        public double Threshold { get; set; }

        public DateTime RaisedAt { get; set; } 
    }
}
