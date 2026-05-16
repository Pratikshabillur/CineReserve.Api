using System.ComponentModel.DataAnnotations;

namespace CineReserve.Api.DTOs
{
    public class LoginDto
    {
        [Required]
        public string Username { get; set; } = default!;
        
        [Required]
        public string Password { get; set; } = default!;
    }
}
