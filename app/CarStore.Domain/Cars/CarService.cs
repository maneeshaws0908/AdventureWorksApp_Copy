namespace CarStore.Domain.Cars
{
    public class CarService
    {
        private readonly ICarRepository _carRepository;

        public CarService(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public async Task<Car?> GetCarByIdAsync(int id)
        {
            return await _carRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Car>> GetAllCarsAsync()
        {
            return await _carRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Car>> SearchCarsAsync(CarFilters filters)
        {
            return await _carRepository.SearchAsync(filters);
        }

        public async Task<Car> AddCarAsync(Car car)
        {
            ValidateCar(car);
            return await _carRepository.AddAsync(car);
        }

        public async Task UpdateCarAsync(Car car)
        {
            ValidateCar(car);
            await _carRepository.UpdateAsync(car);
        }

        public async Task DeleteCarAsync(int id)
        {
            await _carRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Car>> GetCarsByBrandAsync(int brandId)
        {
            return await _carRepository.GetByBrandAsync(brandId);
        }

        public async Task<IEnumerable<Car>> GetLowStockCarsAsync()
        {
            return await _carRepository.GetLowStockCarsAsync();
        }

        public async Task<bool> PurchaseCarAsync(int carId, int quantity = 1)
        {
            var car = await _carRepository.GetByIdAsync(carId);
            if (car == null || !car.IsInStock || car.Quantity < quantity)
                return false;

            car.ReduceStockLevel(quantity);
            await _carRepository.UpdateAsync(car);
            return true;
        }

        private void ValidateCar(Car car)
        {
            if (string.IsNullOrWhiteSpace(car.Make))
                throw new ArgumentException("Make is required");
            
            if (string.IsNullOrWhiteSpace(car.Model))
                throw new ArgumentException("Model is required");
            
            if (car.Year < 1900 || car.Year > DateTime.Now.Year + 1)
                throw new ArgumentException("Invalid year");
            
            if (string.IsNullOrWhiteSpace(car.VIN))
                throw new ArgumentException("VIN is required");
            
            if (car.Price <= 0)
                throw new ArgumentException("Price must be greater than zero");
            
            if (car.Mileage < 0)
                throw new ArgumentException("Mileage cannot be negative");
        }
    }
}
