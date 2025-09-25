

using Microsoft.EntityFrameworkCore;

namespace InheritanceMapping.Data
{
    public class TPCContext : DbContext
    {
        public DbSet<Guest> Guests { get; set; }
        public DbSet<FrequentGuest> FrequentGuests { get; set; }
        public DbSet<VIP> VIPs { get; set; }
        public DbSet<Reservation> Reservations { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=LAPTOP-BVUVG18K\\MSSQLSERVER3; Database=HotelDB_TPC; User Id=sa; Password=123; Encrypt=True; TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

         
            modelBuilder.Entity<Guest>().UseTpcMappingStrategy();

            modelBuilder.Entity<Guest>(entity =>
            {
                entity.Property(g => g.FullName).IsRequired().HasMaxLength(50);
                entity.Property(g => g.Phone).IsRequired().HasMaxLength(20);
                entity.Property(g => g.Email).HasMaxLength(100);
            });

            modelBuilder.Entity<FrequentGuest>(entity =>
            {
                entity.Property(f => f.MembershipLevel).HasMaxLength(50);
            });

            modelBuilder.Entity<VIP>(entity =>
            {
                entity.Property(v => v.VipCardNumber).HasMaxLength(30);
            });
        }
    }
}
