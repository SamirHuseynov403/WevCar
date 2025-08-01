using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebCar.Data.DataContext;
using WebCar.Models.ViewModels;

namespace WebCar.Controllers
{
    public class SingleController : Controller
    {
        private readonly AppDbContext _context;
        public SingleController(AppDbContext dbContext)
        {
            _context = dbContext;
        }

        public IActionResult Index(int Id)
        {
            var list = _context.Cars
                .Where(a => a.Id == Id)
                .Include(b => b.BodyType)
                .Include(s => s.Seat)
                .Include(c => c.EngineCapacity)
                .Include(f => f.FuelType)
                .Include(d => d.DriveType)
                .Include(dr => dr.DoorType)
                .Include(cl => cl.CarColor)
                .Include(m => m.Model)
                .ThenInclude(m => m.Marka)
                .Include(i => i.CarImages)
                .Include(v => v.VehicleType)
                .ToList();
            var cars = new SingleViewModel
            {
                Cars = list
            };

            return View(cars);
        }
    }
}
