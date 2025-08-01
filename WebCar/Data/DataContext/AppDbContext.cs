using Microsoft.EntityFrameworkCore;

namespace WebCar.Data.DataContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Entities.Marka> Markas { get; set; }
        public DbSet<Entities.Model> Models { get; set; }
        public DbSet<Entities.BodyType> BodyTypes { get; set; }
        public DbSet<Entities.Seat> Seats { get; set; }
        public DbSet<Entities.EngineCapacity> EngineCapacities { get; set; }
        public DbSet<Entities.FuelType> FuelTypes { get; set; }
        public DbSet<Entities.DriveType> DriveTypes { get; set; }
        public DbSet<Entities.DoorType> DoorTypes { get; set; }
        public DbSet<Entities.CarImage> CarImages { get; set; }
        public DbSet<Entities.Car> Cars { get; set; }
        public DbSet<Entities.CarColor> CarColors { get; set; }
        public DbSet<Entities.Order> Orders { get; set; }
        public DbSet<Entities.AvtoPark> AvtoParks { get; set; }
        public DbSet<Entities.FeaturedCars> FeaturedCars { get; set; }
        public DbSet<Entities.HomeFonCar> HomeFons { get; set; }
        public DbSet<Entities.CustomerReviews> CustomerReviews { get; set; }
        public DbSet<Entities.VehicleType> VehicleTypes { get; set; }


    }
}
