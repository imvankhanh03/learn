using lab3_2.Models;

namespace lab3_2.Data
{
    public static class ProductData
    {
        public static List<Product> Products = new()
        {
            new Product
            {
                Id = 1,
                Name = "Nồi cơm điện Nagakawa NAG0102",
                Price = 1500000,
                Image = "/images/product.jpg",
                CreatedAt = DateTime.Now
            },

            new Product
            {
                Id = 2,
                Name = "Nồi cơm điện cao tần",
                Price = 1800000,
                Image = "/images/product.jpg",
                CreatedAt = DateTime.Now.AddDays(-1)
            },

            new Product
            {
                Id = 3,
                Name = "Nồi cơm điện thông minh",
                Price = 2000000,
                Image = "/images/product.jpg",
                CreatedAt = DateTime.Now.AddDays(-2)
            },

            new Product
            {
                Id = 4,
                Name = "Nồi cơm điện mini",
                Price = 900000,
                Image = "/images/product.jpg",
                CreatedAt = DateTime.Now.AddDays(-3)
            },

            new Product
            {
                Id = 5,
                Name = "Nồi cơm điện gia đình",
                Price = 1200000,
                Image = "/images/product.jpg",
                CreatedAt = DateTime.Now.AddDays(-4)
            },

            new Product
            {
                Id = 6,
                Name = "Nồi cơm điện cao cấp",
                Price = 2500000,
                Image = "/images/product.jpg",
                CreatedAt = DateTime.Now.AddDays(-5)
            }
        };
    }
}
