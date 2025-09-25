using Microsoft.EntityFrameworkCore;
using TandTFuel.Models;

namespace TandTFuel.Data;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public DbSet<Station> Stations { get; set; }
    public DbSet<Employee> Employees { get; set; }           // Add Employee DbSet
    public DbSet<Role> Roles { get; set; }
    public DbSet<EmployeeStation> EmployeeStations { get; set; } // Add join table DbSet

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // StationCode unique constraint
        modelBuilder.Entity<Station>()
            .HasIndex(s => s.StationCode)
            .IsUnique();

        // Composite unique constraint to prevent duplicate assignments
        modelBuilder.Entity<EmployeeStation>()
            .HasIndex(es => new { es.EmployeeId, es.StationId })
            .IsUnique();

        // Define relationships for EmployeeStation (many-to-many)
        modelBuilder.Entity<EmployeeStation>()
            .HasOne(es => es.Employee)
            .WithMany(e => e.EmployeeStations)
            .HasForeignKey(es => es.EmployeeId);

        modelBuilder.Entity<EmployeeStation>()
            .HasOne(es => es.Station)
            .WithMany(s => s.EmployeeStations)
            .HasForeignKey(es => es.StationId);

        // Optional: Seed data or further configuration
    }
}