namespace CineReserve.Api.Models
{
    public class Movie
    {
        public int Id { get; set; }

        public string Title { get; set; } = default!;

        public int Duration { get; set; }

        public ICollection<Showtime> Showtimes { get; set; }
    }
}
