namespace CineReserve.Api.DTOs
{
    public class CreateShowtimeDto
    {
        public int MovieId { get; set; }
        public DateTime StartTime { get; set; }
        public decimal BasePrice { get; set; }
    }
}
