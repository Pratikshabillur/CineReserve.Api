namespace CineReserve.Api.DTOs
{
    public class BookingHistoryDto
    {
        public string BookingReference { get; set; } = default!;
        public DateTime BookingDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<TicketHistoryDto> Tickets { get; set; } = new();
    }

    public class TicketHistoryDto
    {
        public int ShowtimeId { get; set; }
        public string RowNumber { get; set; } = default!;
        public int SeatNumber { get; set; }
    }
}
