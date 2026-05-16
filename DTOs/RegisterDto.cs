using System.ComponentModel.DataAnnotations;

namespace CineReserve.Api.DTOs
{
    public class RegisterDto
    {
        [Required]
        [MinLength(3)]
        public string Username { get; set; } = default!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = default!;

        public string Role { get; set; } = "User";
    }
}
