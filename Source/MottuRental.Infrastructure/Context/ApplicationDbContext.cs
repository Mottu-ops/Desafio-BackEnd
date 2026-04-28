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
                b.ToTable("motorcycles");

                b.HasKey(x => x.Id);

                b.HasIndex(x => x.LicensePlate)
                 .IsUnique()
                 .HasDatabaseName("ix_motorcycle_license_plate"); 

                b.Property(x => x.Model)
                 .IsRequired()
                 .HasMaxLength(100)
                 .HasColumnName("model");

                b.Property(x => x.LicensePlate)
                 .IsRequired()
                 .HasMaxLength(20)
                 .HasColumnName("license_plate");

                b.Property(x => x.Year)
                 .IsRequired()
                 .HasColumnName("year");

                b.Property(x => x.Id)
                 .HasColumnName("id");
            });
        }
    }
}