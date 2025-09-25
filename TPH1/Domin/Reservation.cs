public class Reservation
{
    public int ReservationId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public decimal TotalAmount { get; set; }

    // Foreign Key
    public int GuestId { get; set; }
    public Guest Guest { get; set; } = null!;
}
