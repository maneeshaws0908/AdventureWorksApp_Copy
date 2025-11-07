using CarStore.Domain.Cars;
using Microsoft.AspNetCore.Mvc;

namespace CarStore.Web.Controllers
{
    public class CarController : Controller
    {
        private readonly CarService _carService;

        public CarController(CarService carService)
        {
            _carService = carService;
        }

        public async Task<IActionResult> Index(CarFilters? filters)
        {
            IEnumerable<Car> cars;
            
            if (filters != null && HasFilters(filters))
            {
                cars = await _carService.SearchCarsAsync(filters);
            }
            else
            {
                cars = await _carService.GetAllCarsAsync();
            }

            ViewBag.Filters = filters ?? new CarFilters();
            return View(cars);
        }

        public async Task<IActionResult> Details(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null)
            {
                return NotFound();
            }
            return View(car);
        }

        public async Task<IActionResult> Search(CarFilters filters)
        {
            var cars = await _carService.SearchCarsAsync(filters);
            ViewBag.Filters = filters;
            return View("Index", cars);
        }

        public async Task<IActionResult> ByBrand(int brandId)
        {
            var cars = await _carService.GetCarsByBrandAsync(brandId);
            ViewBag.Filters = new CarFilters { BrandId = brandId };
            return View("Index", cars);
        }

        public async Task<IActionResult> Contact(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null)
            {
                return NotFound();
            }
            
            ViewBag.DealerInfo = new
            {
                Name = "Mike Johnson",
                Phone = "(555) 123-4567",
                Email = "mike.johnson@carstore.com",
                Location = "Downtown CarStore - 123 Main St, Your City"
            };
            
            return View(car);
        }

        public async Task<IActionResult> TestDrive(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null)
            {
                return NotFound();
            }
            
            ViewBag.AvailableSlots = new[]
            {
                "Today 2:00 PM - 3:00 PM",
                "Today 4:00 PM - 5:00 PM", 
                "Tomorrow 10:00 AM - 11:00 AM",
                "Tomorrow 2:00 PM - 3:00 PM",
                "Saturday 9:00 AM - 10:00 AM"
            };
            
            return View(car);
        }

        private bool HasFilters(CarFilters filters)
        {
            return !string.IsNullOrEmpty(filters.Make) ||
                   !string.IsNullOrEmpty(filters.Model) ||
                   filters.MinYear.HasValue ||
                   filters.MaxYear.HasValue ||
                   filters.MinPrice.HasValue ||
                   filters.MaxPrice.HasValue ||
                   filters.BrandId.HasValue ||
                   filters.BodyTypeId.HasValue ||
                   filters.ConditionId.HasValue ||
                   filters.FuelTypeId.HasValue ||
                   filters.MaxMileage.HasValue ||
                   !string.IsNullOrEmpty(filters.Color) ||
                   filters.InStockOnly == true;
        }
    }
}
