namespace WebCar.Data.Entities
{
    public class CarImage : Base
    {
        public string ImagePath { get; set; } = null!;

        public int CarId { get; set; }
        public Car Car { get; set; } = null!;

    }
}
