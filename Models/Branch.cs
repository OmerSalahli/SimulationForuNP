using SimulationFoourr.Models.Common;

namespace SimulationFoourr.Models;

public class Branch : BaseEntity
{
    public string Name { get; set; }
    public List<Speaker> Speakers { get; set; } = new List<Speaker>();
}
