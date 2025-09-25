using InheritanceMapping.Data;
using InheritanceMapping.Services;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        using var context = new TPCContext();
        var service = new GuestService<TPCContext>(context);

        Console.WriteLine("=== TPC Guests ===");
        service.ListAllGuests();

        Console.WriteLine("\n=== TPC Reservations ===");
        service.ListReservationsWithGuest();
    }
}
