
using lab6_1.Data;
using lab6_1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class ProductsController : Controller
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Products
    public async Task<IActionResult> Index()
    {
        var products = _context.Products.Include(p => p.Category);
        return View(await products.ToListAsync());
    }

    // GET: Products/Create
    public IActionResult Create()
    {
        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
        return View();
    }

    // POST: Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        // Upload file vào thư mục wwwroot/Product
        var files = HttpContext.Request.Form.Files;
        if (files.Count > 0 && files[0].Length > 0)
        {
            var file = files[0];
            var fileName = Path.GetFileName(file.FileName);
            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Product");
            Directory.CreateDirectory(uploadFolder);

            var path = Path.Combine(uploadFolder, fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            product.Image = fileName; // Gán tên ảnh cho thuộc tính Image
        }

        if (ModelState.IsValid)
        {
            product.CreatedDate = DateTime.Now;
            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
        return View(product);
    }

    // GET: Products/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
        return View(product);
    }

    // POST: Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id) return NotFound();

        var currentProduct = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (currentProduct == null) return NotFound();

        var files = HttpContext.Request.Form.Files;
        if (files.Count > 0 && files[0].Length > 0)
        {
            var file = files[0];
            var fileName = Path.GetFileName(file.FileName);
            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Product");
            Directory.CreateDirectory(uploadFolder);

            var path = Path.Combine(uploadFolder, fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            product.Image = fileName;
        }
        else
        {
            product.Image = currentProduct.Image;
        }

        product.CreatedDate = currentProduct.CreatedDate;

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(product.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
        return View(product);
    }

    private bool ProductExists(int id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
}
