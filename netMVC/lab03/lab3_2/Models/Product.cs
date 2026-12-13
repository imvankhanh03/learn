namespace lab3_2.Models
{
    public class Product
    {
        public int Id { get; set; }   
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Image { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
