using CineReserve.Api.DTOs;
using CineReserve.Api.Services;

using Microsoft.AspNetCore.Mvc;

namespace CineReserve.Api.Controllers;

[ApiController]
[Route("api/bookings")]

public class BookingsController
    : ControllerBase
{
    private readonly BookingService _service;

    public BookingsController(
        BookingService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult>
        Book(BookingRequestDto dto)
    {
        // Temporary user id
        int userId = 1;

        var refNo =
            await _service.BookSeats(
                userId,
                dto);

        return Ok(new
        {
            message = "Booking successful",
            bookingReference = refNo
        });
    }

    [HttpGet]
    
    public async Task<IActionResult> GetBookings()
    {
        // Temporary user id
        int userId = 1;

        var bookings =
            await _service.GetBookings(userId);

        return Ok(bookings);
    }
}