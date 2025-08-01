namespace WebCar.Data.Entities
{
    public class Seat : Base
    {
        public int Count { get; set; }
        public List<Car> Cars { get; set; } = new List<Car>();

    }
    public class CustomerReviews
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Review { get; set; }
        public string? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
    public class VehicleType : Base
    {
        public List<Car> Cars { get; set; } = new List<Car>();

    }
}
       
