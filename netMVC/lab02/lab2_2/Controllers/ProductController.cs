using lab2_2.Models;
using Microsoft.AspNetCore.Mvc;

namespace lab2_2.Controllers
{
    public class ProductListViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
    }

    public class ProductController : Controller
    {
        private static readonly List<Category> _categories = new()
        {
            new Category { Id = 1, Name = "Quần Áo" },
            new Category { Id = 2, Name = "Túi xách" },
            new Category { Id = 3, Name = "Đồng hồ" },
            new Category { Id = 4, Name = "Ti vi" },
            new Category { Id = 5, Name = "Tủ lạnh" },
            new Category { Id = 6, Name = "Máy bơm" },
            new Category { Id = 7, Name = "Quạt điện" },
            new Category { Id = 8, Name = "Lò sưởi" }
        };

        private static readonly List<Product> _products = new()
        {
            new Product
            {
                Id = 1,
                Name = "Bộ đồ bơi cho trẻ em nam",
                Image = "01.jpg",
                Price = 50000,
                SalePrice = 35000,
                CategoryId = 1,
                Description = "Lorem ipsum dolor sit amet consectetur adipisicing elit. Ipsa eligendi, voluptatem perspiciatis qui delectus ab unde iure doloribus natus expedita.",
                Status = true,
                CreatedAt = new DateTime(2021, 7, 15, 0, 0, 0)
            },
            new Product
            {
                Id = 2,
                Name = "Bộ đồ bơi cho trẻ em nữ",
                Image = "01.jpg",
                Price = 50000,
                SalePrice = 35000,
                CategoryId = 1,
                Description = "Chất liệu co giãn 4 chiều, thoáng mát, phù hợp đi bơi và đi biển cho bé gái.",
                Status = true,
                CreatedAt = new DateTime(2021, 7, 15, 0, 0, 0)
            },
            new Product
            {
                Id = 3,
                Name = "Bộ đồ bơi cho trẻ em từ 3-5 tuổi",
                Image = "01.jpg",
                Price = 50000,
                SalePrice = 35000,
                CategoryId = 1,
                Description = "Thiết kế dễ thương, đường may chắc chắn, an toàn cho làn da trẻ nhỏ.",
                Status = true,
                CreatedAt = new DateTime(2021, 7, 15, 0, 0, 0)
            },
            new Product
            {
                Id = 4,
                Name = "Bộ đồ bơi cho trẻ em thời trang",
                Image = "01.jpg",
                Price = 50000,
                SalePrice = 35000,
                CategoryId = 1,
                Description = "Kiểu dáng năng động, màu sắc nổi bật, khô nhanh.",
                Status = true,
                CreatedAt = new DateTime(2021, 7, 15, 0, 0, 0)
            },
            new Product
            {
                Id = 5,
                Name = "Túi thời trang mẫu mới 2021",
                Image = "01.jpg",
                Price = 50000,
                SalePrice = 35000,
                CategoryId = 2,
                Description = "Túi xách thời trang hiện đại, ngăn chứa rộng rãi, dễ phối đồ.",
                Status = true,
                CreatedAt = new DateTime(2021, 7, 15, 0, 0, 0)
            },
            new Product
            {
                Id = 6,
                Name = "Túi thời trang da cá sấu",
                Image = "01.jpg",
                Price = 50000,
                SalePrice = 35000,
                CategoryId = 2,
                Description = "Vân da sang trọng, quai xách chắc chắn, phù hợp đi làm và dạo phố.",
                Status = true,
                CreatedAt = new DateTime(2021, 7, 15, 0, 0, 0)
            }
        };

        // Route: /san-pham hoặc /san-pham/{categoryId}
        [HttpGet("san-pham")]
        [HttpGet("san-pham/{categoryId:int}")]
        [HttpGet("product")]
        public IActionResult Index(int? categoryId)
        {
            var filteredProducts = categoryId.HasValue
                ? _products.Where(p => p.CategoryId == categoryId.Value).ToList()
                : _products;

            var vm = new ProductListViewModel
            {
                Categories = _categories,
                Products = filteredProducts,
                SelectedCategoryId = categoryId
            };

            return View(vm);
        }

        // Trang chi tiết sản phẩm: /san-pham/chi-tiet/{id}
        [HttpGet("san-pham/chi-tiet/{id:int}")]
        public IActionResult Details(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}