using Microsoft.EntityFrameworkCore;
using MottuRental.Domain.Entities;

namespace MottuRental.Infrastructure.Context
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Motorcycle> Motorcycles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Motorcycle>(b =>
            {
                b.HasKey(x => x.Id);

                b.HasIndex(x => x.LicensePlate)
                 .IsUnique();

                b.Property(x => x.Model)
                 .IsRequired()
                 .HasMaxLength(100);

                b.Property(x => x.LicensePlate)
                 .IsRequired()
                 .HasMaxLength(20);

                b.Property(x => x.Year)
                 .IsRequired();
            });
        }
    }
}