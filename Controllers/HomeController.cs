using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationFoourr.DAL.Contexts;
using SimulationFoourr.Models;

namespace SimulationFoourr.Controllers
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
            List<Speaker> speakers = await _context.Speakers.Include(s => s.Branch).ToListAsync();
            return View(speakers);
        }

    }
}
