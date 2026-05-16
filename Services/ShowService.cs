using CineReserve.API.Data;
using CineReserve.Api.DTOs;
using CineReserve.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Api.Services;

public class ShowService
{
    private readonly AppDbContext _context;

    public ShowService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Showtime>> GetShows()
    {
        return await _context.Showtimes
            .Include(x => x.Movie)
            .ToListAsync();
    }

    public async Task AddShow(CreateShowtimeDto dto)
    {
        var show = new Showtime
        {
            MovieId = dto.MovieId,
            StartTime = dto.StartTime,
            BasePrice = dto.BasePrice
        };

        _context.Showtimes.Add(show);
        await _context.SaveChangesAsync();
    }
    public async Task<object> GetSeatMap(int showId)
    {
        var show = await _context.Showtimes
            .Include(x => x.Movie)
            .FirstOrDefaultAsync(x => x.Id == showId);

        if (show == null)
            throw new Exception("Show not found.");

        var soldSeats = await _context.TicketDetails
            .Where(x => x.ShowtimeId == showId)
            .Select(x => new
            {
                x.RowNumber,
                x.SeatNumber
            })
            .ToListAsync();

        var seats = new List<object>();

        for (char row = 'A'; row <= 'H'; row++)
        {
            for (int num = 1; num <= 10; num++)
            {
                bool sold = soldSeats.Any(x =>
                    x.RowNumber == row.ToString()
                    && x.SeatNumber == num);

                seats.Add(new
                {
                    row = row.ToString(),
                    seatNumber = num,
                    status = sold ? "Sold" : "Available"
                });
            }
        }

        return new
        {
            show = new
            {
                show.Id,
                title = show.Movie?.Title,
                startTime = show.StartTime,
                price = show.BasePrice
            },
            seats = seats
        };
    }
}