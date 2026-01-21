using Microsoft.EntityFrameworkCore;
using SimulationFoourr.Models;

namespace SimulationFoourr.DAL.Contexts;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Speaker> Speakers { get; set; }

}
