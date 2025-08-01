namespace WebCar.Data.Entities
{
    public class DriveType : Base
    {
        public List<Car> Cars { get; set; } = new List<Car>();

    }
}
