using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebCar.Data.DataContext;
using WebCar.Data.Entities;
using WebCar.Models.ViewModels;

namespace WebCar.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            

            var listFeaturedCar = _context.FeaturedCars.Include(c => c.Car).ToList();
            var listHomeFonCars = _context.HomeFons.ToList();
            var listCustomerReviews = _context.CustomerReviews.ToList();

            var orderSum = _context.Orders.Sum(o => o.Count);
            var parkCount = _context.AvtoParks.Count();

            var carsHome = new HomeViewModel
            {
                FeaturedCars = listFeaturedCar,
                HomeFonCars = listHomeFonCars,
                CustomerReviews = listCustomerReviews,
                OrderSum = Convert.ToInt32(orderSum),
                ParkCount = parkCount
            };

            return View(carsHome);
        }
    }
}
