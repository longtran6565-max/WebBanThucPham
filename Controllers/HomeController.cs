using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web2351_22300713.AppData;
using web2351_22300713.Models;

namespace web2351_22300713.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDBContext _context;

        public HomeController(ILogger<HomeController> logger, AppDBContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Thêm tham số int? id vào đây
        public async Task<IActionResult> Index(string searchString, int? id)
        {
            var productsQuery = _context.Products.Include(p => p.Category).AsQueryable();

            // 1. Logic tìm kiếm (Search)
            if (!string.IsNullOrEmpty(searchString))
            {
                productsQuery = productsQuery.Where(p => p.ProductName.Contains(searchString));
            }

            // 2. Logic lọc theo danh mục & LẤY TÊN DANH MỤC
            if (id.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryID == id);

                // --- THÊM ĐOẠN NÀY ---
                // Tìm tên danh mục để hiển thị lên Banner
                var category = await _context.Categories.FindAsync(id);
                if (category != null)
                {
                    ViewBag.CurrentCategoryTitle = category.CategoryName; // Ví dụ: "Strawberry"
                }
            }

            var products = await productsQuery.ToListAsync();

            // Lấy list danh mục cho bộ lọc
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.CurrentCategoryId = id;
            return View(products);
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
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound(); // Lỗi 404 nếu không có ID
            }

            var product = await _context.Products
                .Include(p => p.Category) // Kèm thông tin danh mục
                .FirstOrDefaultAsync(m => m.ProductID == id); // Tìm sản phẩm theo ID

            if (product == null)
            {
                return NotFound(); // Lỗi 404 nếu không tìm thấy sản phẩm trong DB
            }

            return View(product);
        }
    }
}
