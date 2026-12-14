using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetCoreLAB6_EF.Data;

namespace NetCoreLAB6_EF.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Dùng cho Bài 4: lấy Banner đang hoạt động (Status == 1) truyền ra trang chủ
        public async Task<IActionResult> Index()
        {
            var banners = await _context.Banners
                .Where(b => b.Status == 1)
                .ToListAsync();
            return View(banners);
        }

        // Bài 2: Hiển thị danh sách sản phẩm dạng cột
        public async Task<IActionResult> Product()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
            return View(products);
        }
    }
}