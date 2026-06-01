using FlightManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightManagement.Api.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext>options): base(options)
    {
    }

    public DbSet<Flight> Flights => Set<Flight>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Flight>()
        .HasIndex(f => f.FlightNumber)
        .IsUnique();

        modelBuilder.Entity<Flight>()
        .Property(f => f.Price)
        .HasColumnType("decimal(18,2)");
    }
}