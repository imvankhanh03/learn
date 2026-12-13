using lab3_2.Data;
using lab3_2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace lab3_2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Lấy danh sách danh mục
            var categories = new List<string>
            {
                "Áo dài",
                "Áo đồng",
                "Tủ xách",
                "Đồng hồ",
                "Ví da",
                "Mắt kính",
                "Tủ lạnh",
                "Ti vi",
                "Quạt điện",
                "Lò nướng"
            };

            // Lấy 3 sản phẩm mới nhất
            var latestProducts = ProductData.Products
                .OrderByDescending(p => p.CreatedAt)
                .Take(3)
                .ToList();

            // Đóng gói dữ liệu vào ViewModel
            var model = new HomeIndexViewModel
            {
                Categories = categories,
                LatestProducts = latestProducts
            };

            // Truyền dữ liệu sang View
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
