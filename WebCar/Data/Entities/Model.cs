namespace WebCar.Data.Entities
{
    public class Model : Base
    {
        public int MarkaId { get; set; }
        public Marka Marka { get; set; } = null!;
        public List<Car> Cars { get; set; } = new List<Car>();

    }
}
