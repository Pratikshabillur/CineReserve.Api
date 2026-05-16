using CineReserve.API.Data;
using CineReserve.Api.DTOs;
using CineReserve.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Api.Services;

public class MovieService
{
    private readonly AppDbContext _context;

    public MovieService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Movie>> GetAllMovies()
    {
        return await _context.Movies.ToListAsync();
    }

    public async Task AddMovie(CreateMovieDto dto)
    {
        var movie = new Movie
        {
            Title = dto.Title,
            Duration = dto.Duration
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
    }
}