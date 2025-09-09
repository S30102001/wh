using CleanSky.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CleanSky.Api.Data
{
    public class CleanSkyContext : DbContext
    {
        public CleanSkyContext(DbContextOptions<CleanSkyContext> options)
            : base(options)
        {
        }

        public DbSet<AirQualityReading> AirQualityReadings { get; set; }
        public DbSet<Pollutants> Pollutants { get; set; }
        public DbSet<WeatherSnapshot> WeatherSnapshots { get; set; }
        public DbSet<ForecastPoint> ForecastPoints { get; set; }
        public DbSet<PollutionTip> PollutionTips { get; set; }
        public DbSet<AlertMessage> AlertMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // AirQualityReading
            modelBuilder.Entity<AirQualityReading>()
                .HasKey(a => a.Id);

            // Pollutants
            modelBuilder.Entity<Pollutants>()
                .HasKey(p => p.Id);

            // WeatherSnapshot
            modelBuilder.Entity<WeatherSnapshot>()
                .HasKey(w => w.Id);

            // ForecastPoint
            modelBuilder.Entity<ForecastPoint>()
                .HasKey(f => f.Id);

            // AlertMessage
            modelBuilder.Entity<AlertMessage>()
                .HasKey(a => a.Id);
        }
    }
}
