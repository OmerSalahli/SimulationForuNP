using SimulationFoourr.Models;

namespace SimulationFoourr.Areas.Admin.ViewModels.Speaker;

public class CreateSpeakerVM
{
    public string Name { get; set; }
    public IFormFile ImageFile { get; set; }
    public int BranchId { get; set; }
    public List<Branch> Branches { get; set; } = new List<Branch>();
}
