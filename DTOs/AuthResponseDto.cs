namespace CineReserve.Api.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = default!;
        public string Role { get; set; } = default!;
    }
}
