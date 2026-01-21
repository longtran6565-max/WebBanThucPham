using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web2351_22300713.AppData;
using web2351_22300713.Models;

namespace web2351_22300713.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly AppDBContext _context;
        private readonly UserManager<AppUser> _userManager;

        public CheckoutController(AppDBContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // --- GET: Hiển thị form thanh toán ---
        public async Task<IActionResult> Index()
        {
            var cart = await GetCartAsync();

            // Kiểm tra giỏ hàng rỗng bằng Pattern Matching (is null or empty)
            if (cart?.CartItems is null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var user = await _userManager.GetUserAsync(User);

            // Object Initializer: Khởi tạo đối tượng gọn gàng
            var orderModel = new Order
            {
                ReceiverName = user?.FullName ?? string.Empty,
                ShippingAddress = user?.Address ?? string.Empty,
                PhoneNumber = user?.PhoneNumber ?? string.Empty,
                TotalAmount = cart.CartItems.Sum(x => x.Quantity * x.Product.Price),
                PaymentMethod = "COD" // Gán mặc định luôn để hiển thị trên View nếu cần
            };

            return View(orderModel);
        }

        // --- POST: Xử lý đặt hàng ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Order order)
        {
            var cart = await GetCartAsync();
            if (cart?.CartItems is null || !cart.CartItems.Any())
                return RedirectToAction("Index", "Cart");

            // 1. Xử lý bỏ qua Validation (Refactor thành hàm riêng hoặc gom nhóm)
            BypassModelValidation(order);

            if (!ModelState.IsValid)
            {
                // In lỗi ra Console (Debugging)
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                foreach (var err in errors) Console.WriteLine($"Lỗi Validation: {err}");

                return View(order);
            }

            // 2. Gán thông tin đơn hàng (System generated data)
            await PopulateOrderMetadataAsync(order, cart);

            // 3. Thực thi Database (Transaction: Tạo đơn -> Xóa giỏ)
            await ProcessOrderTransactionAsync(order, cart);

            return RedirectToAction("Success", new { id = order.OrderID });
        }

        public IActionResult Success(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        #region Helper Methods (Hàm hỗ trợ - Giúp Action chính gọn hơn)

        private async Task<Cart> GetCartAsync()
        {
            var userId = _userManager.GetUserId(User);
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserID == userId);
        }

        private void BypassModelValidation(Order order)
        {
            // Danh sách các trường cần bỏ qua kiểm tra
            var fieldsToRemove = new[] { "UserId", "User", "Status", "OrderDetails", "PaymentMethod" };

            foreach (var field in fieldsToRemove)
            {
                ModelState.Remove(field);
            }

            // Xử lý logic PaymentMethod mặc định tại đây để đảm bảo data nhất quán
            if (string.IsNullOrEmpty(order.PaymentMethod))
            {
                order.PaymentMethod = "COD";
            }
        }

        private async Task PopulateOrderMetadataAsync(Order order, Cart cart)
        {
            order.UserID = User.Identity.IsAuthenticated ? _userManager.GetUserId(User) : null;
            order.OrderDate = DateTime.Now;
            order.Status = "Pending";
            order.TotalAmount = cart.CartItems.Sum(x => x.Quantity * x.Product.Price);

            // Sử dụng LINQ .Select() để map dữ liệu thay vì vòng lặp foreach
            // Cách này nhanh hơn và code ngắn hơn (Functional Programming style)
            order.OrderDetails = cart.CartItems.Select(item => new OrderDetail
            {
                ProductID = item.ProductID,
                Quantity = item.Quantity,
                Price = item.Product.Price
            }).ToList();
        }

        private async Task ProcessOrderTransactionAsync(Order order, Cart cart)
        {
            // Sử dụng ExecutionStrategy hoặc Transaction nếu cần độ an toàn cao hơn (Optional)
            // Ở đây giữ nguyên logic cũ: Add Order -> Save -> Remove Cart -> Save

            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); // Save lần 1 để lấy OrderId

            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.SaveChangesAsync(); // Save lần 2 để xóa giỏ
        }

        #endregion
    }
}