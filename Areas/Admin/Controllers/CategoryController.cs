using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_4.Areas.Admin.ViewModels.Category;
using Simulation_4.DAL;
using Simulation_4.Models;

namespace Simulation_4.Areas.Admin.Controllers
{

    [Area("Admin")]
    //[Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CategoryController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Category> positions = await _context.Categories.ToListAsync();
            return View(positions);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryVm positionVM)
        {
            if (!ModelState.IsValid) return View(positionVM);
            Category position = new Category
            {
                Name = positionVM.Name,
            };
            await _context.Categories.AddAsync(position);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            Category position = await _context.Categories.FindAsync(id);
            if (position == null) return NotFound();
            position.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id == null) return NotFound();
            Category position = await _context.Categories.FindAsync(id);
            if (position == null) return NotFound();
            position.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return NotFound();
            Category position = await _context.Categories.FindAsync(id);
            if (position == null) return NotFound();
            UpdateCategoryVm positionVM = new UpdateCategoryVm
            {
                Name = position.Name,
            };
            return View(positionVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateCategoryVm positionVM)
        {
            if (!ModelState.IsValid)
            {
                return View(positionVM);
            }
            Category position = await _context.Categories.FindAsync(positionVM.Id);
            if (position == null) return NotFound();
            position.Name = positionVM.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
