namespace CineReserve.Api.Models
{
    public class Seat
    {
        public int Id { get; set; }

        public string RowNumber { get; set; } = default!;

        public int SeatNumber { get; set; }

        public bool IsVip { get; set; }
    }
}
