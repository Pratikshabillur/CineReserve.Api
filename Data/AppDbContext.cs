using CineReserve.Api.Models;

using Microsoft.EntityFrameworkCore;

namespace CineReserve.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Showtime> Showtimes => Set<Showtime>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<TicketDetail> TicketDetails => Set<TicketDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TicketDetail>()
            .HasIndex(x => new
            {
                x.ShowtimeId,
                x.RowNumber,
                x.SeatNumber
            })
            .IsUnique();
    }
}
