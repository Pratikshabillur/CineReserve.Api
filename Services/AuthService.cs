using BCrypt.Net;
using CineReserve.API.Data;
using CineReserve.Api.DTOs;
using CineReserve.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Api.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwt;

    public AuthService(
        AppDbContext context,
        JwtService jwt)
    {
        _context = context;
        _jwt = jwt;
    }

    public async Task Register(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            throw new Exception("Username and password are required.");

        if (dto.Username.Length < 3)
            throw new Exception("Username must be at least 3 characters.");

        if (dto.Password.Length < 6)
            throw new Exception("Password must be at least 6 characters.");

        bool exists = await _context.Users
            .AnyAsync(x =>
                x.Username == dto.Username);

        if (exists)
            throw new Exception(
                "Username already exists");

        var user = new User
        {
            Username = dto.Username,

            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.Password),

            CreditBalance = 1000,

            Role = string.IsNullOrWhiteSpace(dto.Role)
                ? "User"
                : dto.Role
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();
    }

    public async Task<AuthResponseDto>
        Login(LoginDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Username == dto.Username);

        if (user == null)
            throw new Exception(
                "Invalid credentials");

        bool valid =
            BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

        if (!valid)
            throw new Exception(
                "Invalid credentials");

        return new AuthResponseDto
        {
            Token =
                _jwt.GenerateToken(user),

            Role = user.Role
        };
    }
}