using Microsoft.EntityFrameworkCore;


namespace InheritanceMapping.Services
{
    public class GuestService<TContext> where TContext : DbContext
    {
        private readonly TContext _context;

        public GuestService(TContext context)
        {
            _context = context;
        }

        // ✅ List all Guests
        public void ListAllGuests()
        {
            var guests = _context.Set<Guest>().ToList();
            Console.WriteLine("---- Guests ----");
            foreach (var g in guests)
            {
                Console.WriteLine($"{g.GuestId} | {g.FullName} | {g.Phone} | {g.Email}");
            }
        }

        // ✅ List Reservations with Guest Info
        public void ListReservationsWithGuest()
        {
            var reservations = _context.Set<Reservation>()
                .Include(r => r.Guest)
                .ToList();

            Console.WriteLine("---- Reservations ----");
            foreach (var r in reservations)
            {
                Console.WriteLine($"Reservation {r.ReservationId}: {r.Guest.FullName} ({r.Guest.Phone})");
            }
        }
    }
}
