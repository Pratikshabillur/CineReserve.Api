using CineReserve.Api.DTOs;
using CineReserve.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.Api.Controllers;

[ApiController]
[Route("api/shows")]
public class ShowsController : ControllerBase
{
    private readonly ShowService _service;

    public ShowsController(ShowService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetShows()
    {
        return Ok(await _service.GetShows());
    }

    //[Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddShow(CreateShowtimeDto dto)
    {
        await _service.AddShow(dto);
        return Ok("Showtime added");
    }


    [HttpGet("{showId}/seats")]
    public async Task<IActionResult> GetSeatMap(int showId)
    {
        return Ok(await _service.GetSeatMap(showId));
    }

}