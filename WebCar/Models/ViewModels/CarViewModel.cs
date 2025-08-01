using WebCar.Data.Entities;

namespace WebCar.Models.ViewModels
{
    public class CarViewModel
    {
        public List<Car> Cars { get; set; } = new List<Car>();
        public List<string?> VehicleTypes { get; set; } = new List<string?>();
        public List<string?> BodyTypes { get; set; } = new List<string?>();
        public List<int> Seats { get; set; } = new List<int>();
        public List<string?> EngineCapacities { get; set; } = new List<string?>();
        public List<string?> DriveTypes { get; set; } = new List<string?>();
        public List<string?> Marcas { get; set; } = new List<string?>();
        public List<string?> Models { get; set; } = new List<string?>();


        public decimal MaxPriceCar;



    }
}
