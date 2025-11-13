using Microsoft.AspNetCore.Mvc;
using VertoWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace VertoWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get ALL content from database, ordered by DisplayOrder
            var homeContents = await _context.HomeContents
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            return View(homeContents);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}