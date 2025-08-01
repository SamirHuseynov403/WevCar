namespace WebCar.Data.Entities
{
    public class AvtoPark
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public List<Car> Cars { get; set; } = new List<Car>();

    }
}
