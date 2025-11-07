using CarStore.Domain.Cars;
using CarStore.Domain.Customers;
using CarStore.Domain.Orders;
using CarStore.Domain.ReferenceData;
using Microsoft.EntityFrameworkCore;

namespace CarStore.Data
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() { }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<ReferenceDataItem> ReferenceData { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Customer configuration
            modelBuilder.Entity<Customer>().HasIndex(x => x.Sub).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(x => x.Email).IsUnique();

            // Car relationships
            modelBuilder.Entity<Car>().HasOne(x => x.Brand).WithMany().HasForeignKey(x => x.BrandId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Car>().HasOne(x => x.BodyType).WithMany().HasForeignKey(x => x.BodyTypeId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Car>().HasOne(x => x.Condition).WithMany().HasForeignKey(x => x.ConditionId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Car>().HasOne(x => x.FuelType).WithMany().HasForeignKey(x => x.FuelTypeId).OnDelete(DeleteBehavior.Restrict);

            // Order relationships
            modelBuilder.Entity<Order>().HasOne(x => x.Customer).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderItem>().HasOne(x => x.Order).WithMany(x => x.OrderItems).HasForeignKey(x => x.OrderId);
            modelBuilder.Entity<OrderItem>().HasOne(x => x.Car).WithMany().HasForeignKey(x => x.CarId).OnDelete(DeleteBehavior.Restrict);

            // Decimal precision
            modelBuilder.Entity<Car>().Property(x => x.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(x => x.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<OrderItem>().Property(x => x.UnitPrice).HasPrecision(18, 2);

            SeedData(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed reference data
            var brands = new[]
            {
                new ReferenceDataItem { Id = 1, Name = "Toyota", Type = "Brand", Description = "Japanese automotive manufacturer" },
                new ReferenceDataItem { Id = 2, Name = "Honda", Type = "Brand", Description = "Japanese automotive manufacturer" },
                new ReferenceDataItem { Id = 3, Name = "Ford", Type = "Brand", Description = "American automotive manufacturer" },
                new ReferenceDataItem { Id = 4, Name = "BMW", Type = "Brand", Description = "German luxury automotive manufacturer" },
                new ReferenceDataItem { Id = 5, Name = "Mercedes-Benz", Type = "Brand", Description = "German luxury automotive manufacturer" }
            };

            var bodyTypes = new[]
            {
                new ReferenceDataItem { Id = 6, Name = "Sedan", Type = "BodyType", Description = "Four-door passenger car" },
                new ReferenceDataItem { Id = 7, Name = "SUV", Type = "BodyType", Description = "Sport Utility Vehicle" },
                new ReferenceDataItem { Id = 8, Name = "Hatchback", Type = "BodyType", Description = "Compact car with rear door" },
                new ReferenceDataItem { Id = 9, Name = "Coupe", Type = "BodyType", Description = "Two-door sports car" },
                new ReferenceDataItem { Id = 10, Name = "Truck", Type = "BodyType", Description = "Pickup truck" }
            };

            var conditions = new[]
            {
                new ReferenceDataItem { Id = 11, Name = "New", Type = "Condition", Description = "Brand new vehicle" },
                new ReferenceDataItem { Id = 12, Name = "Excellent", Type = "Condition", Description = "Like new condition" },
                new ReferenceDataItem { Id = 13, Name = "Good", Type = "Condition", Description = "Minor wear and tear" },
                new ReferenceDataItem { Id = 14, Name = "Fair", Type = "Condition", Description = "Some visible wear" },
                new ReferenceDataItem { Id = 15, Name = "Poor", Type = "Condition", Description = "Significant wear" }
            };

            var fuelTypes = new[]
            {
                new ReferenceDataItem { Id = 16, Name = "Gasoline", Type = "FuelType", Description = "Regular gasoline engine" },
                new ReferenceDataItem { Id = 17, Name = "Diesel", Type = "FuelType", Description = "Diesel engine" },
                new ReferenceDataItem { Id = 18, Name = "Hybrid", Type = "FuelType", Description = "Gasoline-electric hybrid" },
                new ReferenceDataItem { Id = 19, Name = "Electric", Type = "FuelType", Description = "Fully electric vehicle" },
                new ReferenceDataItem { Id = 20, Name = "Plug-in Hybrid", Type = "FuelType", Description = "Plug-in hybrid electric vehicle" }
            };

            modelBuilder.Entity<ReferenceDataItem>().HasData(brands.Concat(bodyTypes).Concat(conditions).Concat(fuelTypes));

            // Seed sample cars
            var cars = new[]
            {
                new Car("Toyota", "Camry", 2023, "1HGBH41JXMN109186", 1, 6, 11, 16, 28500m, 15000, 5, "Reliable mid-size sedan", "https://images.unsplash.com/photo-1621007947382-bb3c3994e3fb?w=400&h=300&fit=crop", "Silver"),
                new Car("Honda", "Civic", 2022, "2HGFC2F59NH123456", 2, 6, 12, 16, 24000m, 25000, 3, "Compact and fuel-efficient", "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=400&h=300&fit=crop", "Blue"),
                new Car("Ford", "F-150", 2023, "1FTFW1ET5DFC12345", 3, 10, 11, 16, 35000m, 8000, 2, "America's best-selling truck", "https://images.unsplash.com/photo-1563720223185-11003d516935?w=400&h=300&fit=crop", "Black"),
                new Car("BMW", "X5", 2022, "5UXCR6C05N0123456", 4, 7, 12, 16, 65000m, 18000, 1, "Luxury SUV with premium features", "https://images.unsplash.com/photo-1555215695-3004980ad54e?w=400&h=300&fit=crop", "White"),
                new Car("Mercedes-Benz", "C-Class", 2021, "WDDGF4HB1MR123456", 5, 6, 13, 16, 45000m, 32000, 2, "Luxury compact sedan", "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?w=400&h=300&fit=crop", "Gray")
            };

            modelBuilder.Entity<Car>().HasData(cars.Select((car, index) => new
            {
                Id = index + 1,
                car.Make,
                car.Model,
                car.Year,
                car.VIN,
                car.BrandId,
                car.BodyTypeId,
                car.ConditionId,
                car.FuelTypeId,
                car.Price,
                car.Mileage,
                car.Quantity,
                car.Description,
                car.ImageUrl,
                car.Color,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = (DateTime?)null
            }));
        }
    }
}
