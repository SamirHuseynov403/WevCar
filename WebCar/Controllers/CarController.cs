using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebCar.Data.DataContext;
using WebCar.Data.Entities;
using WebCar.Models.ViewModels;

namespace WebCar.Controllers
{
    public class CarController : Controller
    {
        private readonly AppDbContext _context;

        public CarController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var list = _context.Cars
                .Include(b => b.BodyType)
                .Include(s => s.Seat)
                .Include(c => c.EngineCapacity)
                .Include(f => f.FuelType)
                .Include(d => d.DriveType)
                .Include(dr => dr.DoorType)
                .Include(cl => cl.CarColor)
                .Include(m => m.Model)
                .ThenInclude(m=>m.Marka)
                .Include(i => i.CarImages)
                .Include(v => v.VehicleType)
                .ToList();

            var listVehicleTypes = _context.Cars
                .Select(v => v.VehicleType.Name)
                .Distinct()
                .ToList();

            var listBodyType = _context.Cars
                .Select(b => b.BodyType.Name)
                .Distinct()
                .ToList();

            var listSeat = _context.Cars
                .Select(s => s.Seat.Count)
                .Distinct()
                .ToList();

            var listEngine = _context.Cars
                .Select(e => e.EngineCapacity.Name)
                .Distinct()
                .ToList();

            var maxPrice = Convert.ToInt32(_context.Cars.Max(m => m.Price));

            var listDriveTypes = _context.Cars
                .Select(d => d.DriveType.Name)
                .Distinct()
                .ToList();

            var listMarcas = _context.Cars
                .Select(a => a.Model.Marka.Name)
                .Distinct()
                .ToList();

            var listModels = _context.Cars
                .Select(m => m.Model.Name)
                .Distinct()
                .ToList();

            var car = new CarViewModel
            {
                Cars = list,
                VehicleTypes = listVehicleTypes,
                BodyTypes = listBodyType,
                Seats = listSeat,
                EngineCapacities = listEngine,
                MaxPriceCar = maxPrice,
                DriveTypes = listDriveTypes,
                Marcas = listMarcas,
                Models = listModels
            };

            return View(car);
        }
    }
}
