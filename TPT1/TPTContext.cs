using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace InheritanceMapping.Data
{
    public class TPTContext : DbContext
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
                    "Server=LAPTOP-BVUVG18K\\MSSQLSERVER3; Database=HotelDB_TPT; User Id=sa; Password=123; Encrypt=True; TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Guest>(entity =>
            {
                entity.ToTable("Guests");
                entity.Property(g => g.FullName).IsRequired().HasMaxLength(50);
                entity.Property(g => g.Phone).IsRequired().HasMaxLength(20);
                entity.Property(g => g.Email).HasMaxLength(100);
            });

            // TPT: Each type → separate table
            modelBuilder.Entity<FrequentGuest>().ToTable("FrequentGuests");
            modelBuilder.Entity<VIP>(entity =>
            {
                entity.ToTable("VIPs");
                entity.Property(v => v.VipCardNumber).HasMaxLength(30);
            });
        }
    }
}
