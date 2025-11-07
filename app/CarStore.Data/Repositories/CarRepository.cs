using CarStore.Domain.Cars;
using Microsoft.EntityFrameworkCore;

namespace CarStore.Data.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly ApplicationDbContext _context;

        public CarRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Car?> GetByIdAsync(int id)
        {
            return await _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.BodyType)
                .Include(c => c.Condition)
                .Include(c => c.FuelType)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Car>> GetAllAsync()
        {
            return await _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.BodyType)
                .Include(c => c.Condition)
                .Include(c => c.FuelType)
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> SearchAsync(CarFilters filters)
        {
            var query = _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.BodyType)
                .Include(c => c.Condition)
                .Include(c => c.FuelType)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filters.Make))
                query = query.Where(c => c.Make.Contains(filters.Make));

            if (!string.IsNullOrEmpty(filters.Model))
                query = query.Where(c => c.Model.Contains(filters.Model));

            if (filters.MinYear.HasValue)
                query = query.Where(c => c.Year >= filters.MinYear.Value);

            if (filters.MaxYear.HasValue)
                query = query.Where(c => c.Year <= filters.MaxYear.Value);

            if (filters.MinPrice.HasValue)
                query = query.Where(c => c.Price >= filters.MinPrice.Value);

            if (filters.MaxPrice.HasValue)
                query = query.Where(c => c.Price <= filters.MaxPrice.Value);

            if (filters.BrandId.HasValue)
                query = query.Where(c => c.BrandId == filters.BrandId.Value);

            if (filters.BodyTypeId.HasValue)
                query = query.Where(c => c.BodyTypeId == filters.BodyTypeId.Value);

            if (filters.ConditionId.HasValue)
                query = query.Where(c => c.ConditionId == filters.ConditionId.Value);

            if (filters.FuelTypeId.HasValue)
                query = query.Where(c => c.FuelTypeId == filters.FuelTypeId.Value);

            if (filters.MaxMileage.HasValue)
                query = query.Where(c => c.Mileage <= filters.MaxMileage.Value);

            if (!string.IsNullOrEmpty(filters.Color))
                query = query.Where(c => c.Color != null && c.Color.Contains(filters.Color));

            if (filters.InStockOnly == true)
                query = query.Where(c => c.Quantity > 0);

            return await query.ToListAsync();
        }

        public async Task<Car> AddAsync(Car car)
        {
            _context.Cars.Add(car);
            await _context.SaveChangesAsync();
            return car;
        }

        public async Task UpdateAsync(Car car)
        {
            car.ModifiedDate = DateTime.UtcNow;
            _context.Cars.Update(car);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Car>> GetByBrandAsync(int brandId)
        {
            return await _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.BodyType)
                .Include(c => c.Condition)
                .Include(c => c.FuelType)
                .Where(c => c.BrandId == brandId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> GetLowStockCarsAsync()
        {
            return await _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.BodyType)
                .Include(c => c.Condition)
                .Include(c => c.FuelType)
                .Where(c => c.Quantity <= Car.LowStockThreshold)
                .ToListAsync();
        }
    }
}
