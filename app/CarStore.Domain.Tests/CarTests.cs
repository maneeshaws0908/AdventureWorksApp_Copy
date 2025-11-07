using CarStore.Domain.Cars;
using Xunit;

namespace CarStore.Domain.Tests
{
    public class CarTests
    {
        [Fact]
        public void Car_Constructor_SetsPropertiesCorrectly()
        {
            // Arrange
            var make = "Toyota";
            var model = "Camry";
            var year = 2023;
            var vin = "1HGBH41JXMN109186";
            var price = 28500m;
            var mileage = 15000;

            // Act
            var car = new Car(make, model, year, vin, 1, 6, 11, 16, price, mileage);

            // Assert
            Assert.Equal(make, car.Make);
            Assert.Equal(model, car.Model);
            Assert.Equal(year, car.Year);
            Assert.Equal(vin, car.VIN);
            Assert.Equal(price, car.Price);
            Assert.Equal(mileage, car.Mileage);
            Assert.Equal("2023 Toyota Camry", car.DisplayName);
        }

        [Fact]
        public void Car_IsInStock_ReturnsTrueWhenQuantityGreaterThanZero()
        {
            // Arrange
            var car = new Car("Toyota", "Camry", 2023, "VIN123", 1, 6, 11, 16, 28500m, 15000, 5);

            // Act & Assert
            Assert.True(car.IsInStock);
        }

        [Fact]
        public void Car_IsInStock_ReturnsFalseWhenQuantityIsZero()
        {
            // Arrange
            var car = new Car("Toyota", "Camry", 2023, "VIN123", 1, 6, 11, 16, 28500m, 15000, 0);

            // Act & Assert
            Assert.False(car.IsInStock);
        }

        [Fact]
        public void Car_IsLowInStock_ReturnsTrueWhenQuantityAtThreshold()
        {
            // Arrange
            var car = new Car("Toyota", "Camry", 2023, "VIN123", 1, 6, 11, 16, 28500m, 15000, Car.LowStockThreshold);

            // Act & Assert
            Assert.True(car.IsLowInStock);
        }

        [Fact]
        public void Car_ReduceStockLevel_ReducesQuantityCorrectly()
        {
            // Arrange
            var car = new Car("Toyota", "Camry", 2023, "VIN123", 1, 6, 11, 16, 28500m, 15000, 5);
            var initialQuantity = car.Quantity;

            // Act
            car.ReduceStockLevel(2);

            // Assert
            Assert.Equal(initialQuantity - 2, car.Quantity);
        }

        [Fact]
        public void Car_ReduceStockLevel_DoesNotGoBelowZero()
        {
            // Arrange
            var car = new Car("Toyota", "Camry", 2023, "VIN123", 1, 6, 11, 16, 28500m, 15000, 2);

            // Act
            car.ReduceStockLevel(5);

            // Assert
            Assert.Equal(0, car.Quantity);
        }
    }
}
