using CarStore.Domain.Cars;
using CarStore.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CarStore.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly CarService _carService;

        public HomeController(CarService carService)
        {
            _carService = carService;
        }

        public async Task<IActionResult> Index()
        {
            var cars = await _carService.GetAllCarsAsync();
            return View(cars.Take(6)); // Show first 6 cars on home page
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
