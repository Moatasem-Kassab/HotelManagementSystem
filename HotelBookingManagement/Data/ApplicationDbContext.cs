using HotelBookingManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Room>()
            .Property(r => r.Availability)
            .HasDefaultValue("Available");

        builder.Entity<Room>()
            .Property(r => r.Price)
            .HasPrecision(18, 2);

        builder.Entity<Booking>()
            .Property(b => b.Status)
            .HasDefaultValue("Confirmed");
    }
}

