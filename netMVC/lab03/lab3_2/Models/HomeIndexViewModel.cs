namespace lab3_2.Models
{
    public class HomeIndexViewModel
    {
        public List<string> Categories { get; set; } = new();

        public List<Product> LatestProducts { get; set; } = new();
    }
}
