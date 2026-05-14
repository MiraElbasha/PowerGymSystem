using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCProjectG03.DbContexts;

namespace MVCProjectG03.Controllers
{
    public class PlanController(GYMDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var Plans = await _context.Plans.ToListAsync();
            return View(Plans);
        }

        public async Task<IActionResult> Details(int id)
        {
            var Plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id);
            if (Plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(Plan);
        }
    }
}
