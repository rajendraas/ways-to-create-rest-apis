
using Microsoft.EntityFrameworkCore;
using SampleASPWebAPI.Models;

namespace SampleASPWebAPI.AppContext;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<City> Cities {get; set;}
}