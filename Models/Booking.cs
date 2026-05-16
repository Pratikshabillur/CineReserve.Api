namespace CineReserve.Api.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string BookingReference { get; set; } = default!;

        public decimal TotalAmount { get; set; }

        public DateTime BookingDate { get; set; }

        public User User { get; set; } = default!;

        public ICollection<TicketDetail> Tickets { get; set; }
    }
}
