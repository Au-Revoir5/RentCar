using Microsoft.EntityFrameworkCore;
using RentCar.Api.Models;

namespace RentCar.Api.Data;

public class RentCarDbContext : DbContext
{
    public RentCarDbContext(DbContextOptions<RentCarDbContext> options)
        : base(options)
    {
    }

    public DbSet<MsCustomer> MsCustomer => Set<MsCustomer>();
    public DbSet<MsCar> MsCar => Set<MsCar>();
    public DbSet<MsCarImage> MsCarImages => Set<MsCarImage>();
    public DbSet<TrRental> TrRental => Set<TrRental>();
    public DbSet<TrPayment> TrPayment => Set<TrPayment>();
    public DbSet<MsEmployee> MsEmployee => Set<MsEmployee>();
    public DbSet<TrMaintenance> TrMaintenance => Set<TrMaintenance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Table Mapping because my EF auto pluralizes database
        modelBuilder.Entity<MsCustomer>().ToTable("MsCustomers");
        modelBuilder.Entity<MsCar>().ToTable("MsCars");
        modelBuilder.Entity<MsEmployee>().ToTable("MsEmployees");
        modelBuilder.Entity<MsCarImage>().ToTable("MsCarImages");
        modelBuilder.Entity<TrRental>().ToTable("TrRentals");
        modelBuilder.Entity<TrPayment>().ToTable("TrPayments");
        modelBuilder.Entity<TrMaintenance>().ToTable("TrMaintenances");

        modelBuilder.Entity<TrRental>()
            .HasOne(r => r.Customer)
            .WithMany(c => c.Rentals)
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrRental>()
            .HasOne(r => r.Car)
            .WithMany(c => c.Rentals)
            .HasForeignKey(r => r.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrPayment>()
            .HasOne(p => p.Rental)
            .WithOne(r => r.Payment)
            .HasForeignKey<TrPayment>(p => p.RentalId);

        modelBuilder.Entity<MsCarImage>()
            .HasOne(i => i.Car)
            .WithMany(c => c.Images)
            .HasForeignKey(i => i.CarId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TrMaintenance>()
            .HasOne(m => m.Car)
            .WithMany(c => c.Maintenances)
            .HasForeignKey(m => m.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrMaintenance>()
            .HasOne(m => m.Employee)
            .WithMany(e => e.Maintenances)
            .HasForeignKey(m => m.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
