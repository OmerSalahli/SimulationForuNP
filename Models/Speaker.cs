using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SimulationFoourr.Models.Common;

namespace SimulationFoourr.Models;

public class Speaker : BaseEntity
{
    public string Name { get; set; }

    [NotMapped]
    public IFormFile ImagePath { get; set; }
    public int BranchId { get; set; }
    public Branch Branch { get; set; }
}