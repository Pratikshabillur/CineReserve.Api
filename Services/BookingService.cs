using CineReserve.API.Data;
using CineReserve.Api.DTOs;
using CineReserve.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Api.Services;

public class BookingService
{
    private readonly AppDbContext _context;

    public BookingService(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> BookSeats(
        int userId,
        BookingRequestDto dto)
    {
        using var transaction =
            await _context.Database
            .BeginTransactionAsync(
                System.Data.IsolationLevel
                .Serializable);

        var user =
            await _context.Users
            .FirstAsync(x =>
                x.Id == userId);

        var show =
            await _context.Showtimes
            .FirstAsync(x =>
                x.Id == dto.ShowtimeId);

        decimal total = 0;

        foreach (var seat in dto.Seats)
        {
            bool sold =
                await _context.TicketDetails
                .AnyAsync(x =>
                    x.ShowtimeId ==
                    dto.ShowtimeId &&
                    x.RowNumber ==
                    seat.RowNumber &&
                    x.SeatNumber ==
                    seat.SeatNumber);

            if (sold)
                throw new Exception(
                    $"Seat {seat.RowNumber}-{seat.SeatNumber} already reserved");

            if (seat.RowNumber == "G" || seat.RowNumber == "H")
            {
                total += show.BasePrice + 50;
            }
            else
            {
                total += show.BasePrice;
            }
        }

        if (user.CreditBalance < total)
            throw new Exception(
                "Insufficient balance");

        user.CreditBalance -= total;

        var booking = new Booking
        {
            UserId = userId,
            BookingReference =
                Guid.NewGuid()
                .ToString()[..8],
            TotalAmount = total,
            BookingDate =
                DateTime.UtcNow
        };

        _context.Bookings.Add(booking);

        await _context.SaveChangesAsync();

        foreach (var seat in dto.Seats)
        {
            _context.TicketDetails
                .Add(new TicketDetail
                {
                    BookingId =
                        booking.Id,
                    ShowtimeId =
                        dto.ShowtimeId,
                    RowNumber =
                        seat.RowNumber,
                    SeatNumber =
                        seat.SeatNumber
                });
        }

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return booking.BookingReference;
    }

    public async Task<List<BookingHistoryDto>> GetBookings(int userId)
    {
        return await _context.Bookings
            .Where(x => x.UserId == userId)
            .Include(x => x.Tickets)
            .Select(x => new BookingHistoryDto
            {
                BookingReference = x.BookingReference,
                BookingDate = x.BookingDate,
                TotalAmount = x.TotalAmount,
                Tickets = x.Tickets.Select(t => new TicketHistoryDto
                {
                    ShowtimeId = t.ShowtimeId,
                    RowNumber = t.RowNumber,
                    SeatNumber = t.SeatNumber
                }).ToList()
            })
            .ToListAsync();
    }
}