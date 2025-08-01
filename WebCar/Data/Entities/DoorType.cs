namespace WebCar.Data.Entities
{
    public class DoorType : Base
    {
        public List<Car> Cars { get; set; } = new List<Car>();
    }
}
