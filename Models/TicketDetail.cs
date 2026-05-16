namespace CineReserve.Api.Models
{
    public class TicketDetail
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        public int ShowtimeId { get; set; }

        public string RowNumber { get; set; } = default!;

        public int SeatNumber { get; set; }

        public Booking Booking { get; set; } = default!;

        public Showtime Showtime { get; set; } = default!;
    }
}
