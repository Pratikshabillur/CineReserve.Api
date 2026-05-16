namespace CineReserve.Api.Models
{
    public class Showtime
    {
        public int Id { get; set; }

        public int MovieId { get; set; }

        public DateTime StartTime { get; set; }

        public decimal BasePrice { get; set; }

        public Movie Movie { get; set; } = default!;

        public ICollection<TicketDetail> TicketDetails { get; set; }
    }
}
