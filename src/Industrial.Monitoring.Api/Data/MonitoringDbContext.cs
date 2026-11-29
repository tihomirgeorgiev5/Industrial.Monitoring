using Industrial.Monitoring.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Industrial.Monitoring.Api.Data
{
    public class MonitoringDbContext : DbContext
    {
        public MonitoringDbContext(DbContextOptions<MonitoringDbContext> options) : base(options) { }

        public DbSet<Reading> Readings => Set<Reading>();

        public DbSet<Alarm> Alarms => Set<Alarm>();
    }
}
