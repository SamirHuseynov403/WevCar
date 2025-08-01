namespace WebCar.Data.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int? Count { get; set; }
        public int CarId { get; set; }
        public Car Car { get; set; } = null!;

    }
}
