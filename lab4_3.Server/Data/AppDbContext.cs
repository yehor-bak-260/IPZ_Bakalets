using lab4_3.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_3.Server.Data;

public sealed class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<BusRoute> Routes => Set<BusRoute>();
    public DbSet<RouteSeat> RouteSeats => Set<RouteSeat>();
    public DbSet<Booking> Bookings => Set<Booking>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Login).IsUnique();
            entity.Property(u => u.Login).HasMaxLength(32).IsRequired();
            entity.Property(u => u.FullName).HasMaxLength(120).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasIndex(s => s.Token).IsUnique();
            entity.HasOne(s => s.User)
                  .WithMany(u => u.Sessions)
                  .HasForeignKey(s => s.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BusRoute>(entity =>
        {
            entity.Property(r => r.RouteCode).HasMaxLength(20).IsRequired();
            entity.Property(r => r.FromCity).HasMaxLength(80).IsRequired();
            entity.Property(r => r.ToCity).HasMaxLength(80).IsRequired();
            entity.Property(r => r.DepartureDate).HasMaxLength(16).IsRequired();
            entity.Property(r => r.DepartureTime).HasMaxLength(8).IsRequired();
            entity.Property(r => r.ArrivalTime).HasMaxLength(8).IsRequired();
            entity.Property(r => r.BasePrice).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<RouteSeat>(entity =>
        {
            entity.HasIndex(s => new { s.RouteId, s.SeatNumber }).IsUnique();
            entity.HasOne(s => s.Route)
                  .WithMany(r => r.Seats)
                  .HasForeignKey(s => s.RouteId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.Property(b => b.TicketType).HasMaxLength(16).IsRequired();
            entity.Property(b => b.SeatsCsv).HasMaxLength(120).IsRequired();
            entity.Property(b => b.TotalPrice).HasColumnType("decimal(10,2)");

            entity.HasOne(b => b.User)
                  .WithMany(u => u.Bookings)
                  .HasForeignKey(b => b.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Route)
                  .WithMany(r => r.Bookings)
                  .HasForeignKey(b => b.RouteId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}