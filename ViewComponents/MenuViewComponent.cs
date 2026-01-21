using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web2351_22300713.AppData;
using web2351_22300713.Models;

namespace web2351_22300713.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        private readonly AppDBContext _context;
        public MenuViewComponent(AppDBContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }
    }
}
