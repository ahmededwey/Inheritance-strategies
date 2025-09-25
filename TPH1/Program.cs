using InheritanceMapping.Data;
using InheritanceMapping.Services;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        using var context = new TPHContext();
        var service = new GuestService<TPHContext>(context);

        Console.WriteLine("=== TPH Guests ===");
        service.ListAllGuests();

        Console.WriteLine("\n=== TPH Reservations ===");
        service.ListReservationsWithGuest();
    }
}