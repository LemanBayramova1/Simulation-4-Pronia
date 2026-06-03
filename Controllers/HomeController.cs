using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_4.DAL;
using Simulation_4.Models;

namespace Simulation_4.Controllers
{
    public class HomeController : Controller
    {

        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Product> categorys = await _context.Products
                .Include(c => c.Category)
                .ToListAsync();
            return View(categorys);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            Product? category = await _context.Products
                 .Include(c => c.Category)
                 .FirstOrDefaultAsync(p => p.Id == id);
            if (category is null) return NotFound();
            return View(category);
        }
    }
}

