using Microsoft.EntityFrameworkCore;
using TandTFuel.Models;

namespace TandTFuel.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Station> Stations { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<EmployeeStation> EmployeeStations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --------------------------
            // Employee → DateOnly setup
            // --------------------------
            modelBuilder.Entity<Employee>()
                .Property(e => e.DateBirth)
                .HasConversion(
                    v => v.ToDateTime(TimeOnly.MinValue),
                    v => DateOnly.FromDateTime(v));

            modelBuilder.Entity<Employee>()
                .Property(e => e.DateJoined)
                .HasConversion(
                    v => v.ToDateTime(TimeOnly.MinValue),
                    v => DateOnly.FromDateTime(v));

            // --------------------------
            // Employee → unique constraints
            // --------------------------
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.NINumber)
                .IsUnique();

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Name)
                .IsUnique();

            // --------------------------
            // Station → unique constraint
            // --------------------------
            modelBuilder.Entity<Station>()
                .HasIndex(s => s.StationCode)
                .IsUnique();

            // --------------------------
            // EmployeeStation → composite key & relationships
            // --------------------------
            modelBuilder.Entity<EmployeeStation>()
                .HasKey(es => new { es.EmployeeId, es.StationId }); // Composite PK

            modelBuilder.Entity<EmployeeStation>()
                .HasOne(es => es.Employee)
                .WithMany(e => e.EmployeeStations)
                .HasForeignKey(es => es.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EmployeeStation>()
                .HasOne(es => es.Station)
                .WithMany(s => s.EmployeeStations)
                .HasForeignKey(es => es.StationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Optional: unique index to prevent duplicate assignments
            modelBuilder.Entity<EmployeeStation>()
                .HasIndex(es => new { es.EmployeeId, es.StationId })
                .IsUnique();

            // --------------------------
            // Role → Employee one-to-many
            // --------------------------
            modelBuilder.Entity<Role>()
                .HasMany(r => r.Employees)
                .WithOne(e => e.Role)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
