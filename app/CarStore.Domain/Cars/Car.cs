using CarStore.Domain.ReferenceData;

namespace CarStore.Domain.Cars
{
    public class Car : Entity
    {
        public const int LowStockThreshold = 3;

        // Parameterless constructor for EF
        public Car() { }

        public Car(
            string make,
            string model,
            int year,
            string vin,
            int brandId,
            int bodyTypeId,
            int conditionId,
            int fuelTypeId,
            decimal price,
            int mileage,
            int quantity = 1,
            string? description = null,
            string? imageUrl = null,
            string? color = null)
        {
            Make = make;
            Model = model;
            Year = year;
            VIN = vin;
            BrandId = brandId;
            BodyTypeId = bodyTypeId;
            ConditionId = conditionId;
            FuelTypeId = fuelTypeId;
            Price = price;
            Mileage = mileage;
            Quantity = quantity;
            Description = description;
            ImageUrl = imageUrl;
            Color = color;
        }

        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string VIN { get; set; } = string.Empty;
        public string? Color { get; set; }
        public int Mileage { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public ReferenceDataItem? Brand { get; set; }
        public int BrandId { get; set; }

        public ReferenceDataItem? BodyType { get; set; }
        public int BodyTypeId { get; set; }

        public ReferenceDataItem? Condition { get; set; }
        public int ConditionId { get; set; }

        public ReferenceDataItem? FuelType { get; set; }
        public int FuelTypeId { get; set; }

        public bool IsInStock => Quantity > 0;
        public bool IsLowInStock => Quantity <= LowStockThreshold;

        public void ReduceStockLevel(int quantity)
        {
            Quantity = Math.Max(Quantity - quantity, 0);
        }

        public string DisplayName => $"{Year} {Make} {Model}";
    }
}
