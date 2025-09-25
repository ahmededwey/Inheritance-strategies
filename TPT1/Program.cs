


using InheritanceMapping.Data;
using InheritanceMapping.Services;

class Program
{
    static void Main(string[] args)
    {
        using var context = new TPTContext();
        var service = new GuestService<TPTContext>(context);

        Console.WriteLine("=== TPT Guests ===");
        service.ListAllGuests();

        Console.WriteLine("\n=== TPT Reservations ===");
        service.ListReservationsWithGuest();
    }
}
