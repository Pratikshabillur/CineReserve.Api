namespace CineReserve.Api.DTOs
{
    public class CreateMovieDto
    {
        public string Title { get; set; } = default!;
        public int Duration { get; set; }
    }
}
