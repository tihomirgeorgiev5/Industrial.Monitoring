namespace Industrial.Monitoring.Api.Models
{
    public class Reading
    {
        public long Id { get; set; }

        public string MachineId { get; set; } = null!;

        public double Rpm { get; set; }

        public double Temperature { get; set; }

        public double Pressure { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
