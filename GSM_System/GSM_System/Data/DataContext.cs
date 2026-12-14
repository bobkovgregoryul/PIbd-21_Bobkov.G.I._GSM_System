using GSM_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace GSM_System.Data;

public class DataContext : DbContext
{
    public DbSet<Car> Cars { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<FuelStation> FuelStations { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<Refill> Refills { get; set; }
    public DbSet<RouteSheet> RouteSheets { get; set; }
    public DbSet<Trip> Trips { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=gsm_db;Username=postgres;Password=12345678root");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trip>()
            .HasKey(t => new { t.RouteSheetId, t.RouteId });

        modelBuilder.Entity<Trip>()
            .HasOne(t => t.RouteSheet)
            .WithMany(rs => rs.Routes)
            .HasForeignKey(t => t.RouteSheetId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Trip>()
            .HasOne(t => t.Route)
            .WithMany()
            .HasForeignKey(t => t.RouteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Refill>()
            .HasOne(r => r.Car)
            .WithMany()
            .HasForeignKey(r => r.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Refill>()
            .HasOne(r => r.FuelStation)
            .WithMany()
            .HasForeignKey(r => r.FuelStationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RouteSheet>()
            .HasOne(rs => rs.Car)
            .WithMany()
            .HasForeignKey(rs => rs.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RouteSheet>()
            .HasOne(rs => rs.Driver)
            .WithMany()
            .HasForeignKey(rs => rs.DriverId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}