namespace CineReserve.Api.Models
{
    public class User
    {
        public int Id { get; set; } 

        public string Username { get; set; } = default!;

        public string PasswordHash { get; set; } = default!;

        public decimal CreditBalance { get; set; }

        public string Role { get; set; } = default!;
    }
}
