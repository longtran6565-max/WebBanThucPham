using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using web2351_22300713.AppData;

namespace web2351_22300713.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDBContext _context;

        public AdminController(AppDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
