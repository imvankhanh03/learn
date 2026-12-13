
using lab3_2.Data;
using Microsoft.AspNetCore.Mvc;

namespace DemoLab.ViewComponents
{
    public class HotProductViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            // Lấy 3 sản phẩm nổi bật
            var products = ProductData.Products
                .OrderByDescending(p => p.Price)
                .Take(3)
                .ToList();

            // Trả dữ liệu về View Component
            return View(products);
        }
    }
}
