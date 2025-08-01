using WebCar.Data.Entities;

namespace WebCar.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<FeaturedCars> FeaturedCars { get; set; } = new List<FeaturedCars>();
        public List<HomeFonCar> HomeFonCars { get; set; } = new List<HomeFonCar>();
        public List<CustomerReviews> CustomerReviews { get; set; } = new List<CustomerReviews>();

        public int OrderSum = 0;
        public int ParkCount = 0;
    }
}
