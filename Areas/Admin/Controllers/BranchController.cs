using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationFoourr.DAL.Contexts;
using SimulationFoourr.Models;

namespace SimulationFoourr.Areas.Admin.Controllers;
[Area("Admin")]

public class BranchController : Controller
{

    private readonly AppDbContext _context;

    public BranchController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        List<Branch> branch = await _context.Branches.ToListAsync();
        return View(branch);
    }
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Create(Branch branch)
    {
        if (!ModelState.IsValid)
        {
            return View(branch);
        }

        _context.Branches.Add(branch);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    
    public async Task<IActionResult> Update(int id)
    {
        Branch branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == id);
        if(branch == null)
        {
            return NotFound();
        }
        return View(branch);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Update(Branch branch)
    {
        if (!ModelState.IsValid)
        {
            return View(branch);
        }
        Branch dbBranch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == branch.Id);
        if(dbBranch == null)
        {
            return NotFound();
        }

        bool isDuplicate = await _context.Branches.AnyAsync(b => b.Id != branch.Id);

        if (isDuplicate)
        {
            ModelState.AddModelError("ImageFile", "This Name is already taken by someone");
            return View(isDuplicate);
        }

        dbBranch.Name = branch.Name;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
