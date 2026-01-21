using Microsoft.AspNetCore.Mvc;

namespace SimulationFoourr.Areas.Admin.Controllers;
[Area("Admin")]

public class SpeakerController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
