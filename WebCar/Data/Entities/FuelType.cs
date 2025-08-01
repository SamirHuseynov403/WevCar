namespace WebCar.Data.Entities
{
    public class FuelType : Base
    {
        public List<Car> Cars { get; set; } = new List<Car>();
    }
}
