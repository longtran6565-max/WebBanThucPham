using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web2351_22300713.AppData;
using web2351_22300713.Models;

namespace web2351_22300713.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDBContext _context;
        private readonly UserManager<AppUser> _userManager;

        public CartController(AppDBContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // --- HIỂN THỊ GIỎ HÀNG ---
        public async Task<IActionResult> Index()
        {
            var cart = await GetCartOrCreateAsync();

            // Eager Loading: Lấy luôn Product để hiển thị tên, ảnh, giá
            var cartItems = await _context.CartItems
                                          .Include(c => c.Product)
                                          .Where(c => c.CartID == cart.CartID)
                                          .ToListAsync();

            return View(cartItems);
        }

        // --- THÊM VÀO GIỎ ---
        public async Task<IActionResult> AddToCart(int productId)
        {
            var cart = await GetCartOrCreateAsync();

            var cartItem = await _context.CartItems
                .SingleOrDefaultAsync(c => c.CartID == cart.CartID && c.ProductID == productId);

            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    CartID = cart.CartID,
                    ProductID = productId,
                    Quantity = 1
                };
                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity++;
                // Không cần lệnh Update() vì Entity Framework tự theo dõi thay đổi (Tracking)
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // --- CẬP NHẬT GIỎ HÀNG (SỐ LƯỢNG) ---
        [HttpPost]
        public async Task<IActionResult> UpdateCart(List<CartItem> items)
        {
            var cart = await GetCartOrCreateAsync();

            // 1. Lấy danh sách ProductID từ dữ liệu gửi lên
            var productIdsToCheck = items.Select(x => x.ProductID).ToList();

            // 2. Load các CartItem tương ứng từ DB lên MỘT LẦN DUY NHẤT (Tối ưu hiệu năng)
            var dbItems = await _context.CartItems
                .Where(c => c.CartID == cart.CartID && productIdsToCheck.Contains(c.ProductID))
                .ToListAsync();

            // 3. Duyệt qua và cập nhật trên RAM
            foreach (var item in items)
            {
                var dbItem = dbItems.FirstOrDefault(x => x.ProductID == item.ProductID);

                if (dbItem != null)
                {
                    if (item.Quantity > 0)
                    {
                        dbItem.Quantity = item.Quantity;
                    }
                    else
                    {
                        _context.CartItems.Remove(dbItem);
                    }
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // --- XÓA SẢN PHẨM KHỎI GIỎ ---
        public async Task<IActionResult> Remove(int id)
        {
            var cart = await GetCartOrCreateAsync();

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.CartID == cart.CartID && c.ProductID == id);

            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        #region Helper Methods (Hàm hỗ trợ)

        // Đổi tên hàm thành Async để đúng chuẩn
        private async Task<Cart> GetCartOrCreateAsync()
        {
            var userId = _userManager.GetUserId(User);

            // Nếu chưa đăng nhập, trả về null hoặc xử lý theo cookie (tùy logic dự án)
            // Ở đây giữ nguyên logic cũ: tìm theo UserID
            if (userId == null) return null;

            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserID == userId);

            // Pattern: Get or Create
            if (cart == null)
            {
                cart = new Cart { UserID = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        #endregion
    }
}