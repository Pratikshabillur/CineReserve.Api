using CineReserve.Api.DTOs;
using CineReserve.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.Api.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
    private readonly MovieService _service;

    public MoviesController(MovieService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetMovies()
    {
        var movies = await _service.GetAllMovies();
        return Ok(movies);
    }

 
    [HttpPost]
    public async Task<IActionResult> AddMovie(CreateMovieDto dto)
    {
        await _service.AddMovie(dto);
        return Ok("Movie added successfully");
    }
}