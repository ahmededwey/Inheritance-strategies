public class Guest
{
    public int GuestId { get; set; }
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? Email { get; set; }

    // Navigation
    public List<Reservation> Reservations { get; set; } = new();
}
