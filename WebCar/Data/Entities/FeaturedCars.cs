namespace WebCar.Data.Entities
{
    public class FeaturedCars : Base
    {
        public int CarId { get; set; }
        public Car Car { get; set; } = null!;
    }
}
