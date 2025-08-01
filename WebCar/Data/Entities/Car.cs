namespace WebCar.Data.Entities
{
    public class Car
    {
        public int Id { get; set; }
        public decimal? Price { get; set; }
        public int? Year { get; set; }

        public int BodyTypeId { get; set; }
        public BodyType BodyType { get; set; } = null!;
        public int SeatId { get; set; }
        public Seat Seat { get; set; } = null!;
        public int EngineCapacityId { get; set; }
        public EngineCapacity EngineCapacity { get; set; } = null!;
        public int FuelTypeId { get; set; }
        public FuelType FuelType { get; set; } = null!;
        public int DriveTypeId { get; set; }
        public DriveType DriveType { get; set; } = null!;
        public int DoorTypeId { get; set; }
        public DoorType DoorType { get; set; } = null!;
        public int CarColorId { get; set; }
        public CarColor CarColor { get; set; } = null!;
        public int ModelId { get; set; }
        public Model Model { get; set; } = null!;
        public int? AvtoParkId { get; set; }
        public AvtoPark? AvtoPark { get; set; } = null!;//sonradan elave etdiyim ucun
        public int VehicleTypeId { get; set; }
        public VehicleType VehicleType { get; set; }=null!;

        public List<CarImage> CarImages { get; set; } = new List<CarImage>();
        public List<Order> Orders { get; set; } = new List<Order>();
        public List<FeaturedCars> FeaturedCars { get; set; } = new List<FeaturedCars>();

    }
}
