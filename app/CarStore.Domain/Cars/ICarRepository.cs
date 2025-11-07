namespace CarStore.Domain.Cars
{
    public interface ICarRepository
    {
        Task<Car?> GetByIdAsync(int id);
        Task<IEnumerable<Car>> GetAllAsync();
        Task<IEnumerable<Car>> SearchAsync(CarFilters filters);
        Task<Car> AddAsync(Car car);
        Task UpdateAsync(Car car);
        Task DeleteAsync(int id);
        Task<IEnumerable<Car>> GetByBrandAsync(int brandId);
        Task<IEnumerable<Car>> GetLowStockCarsAsync();
    }
}
