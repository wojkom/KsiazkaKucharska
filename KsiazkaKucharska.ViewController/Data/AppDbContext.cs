using Microsoft.EntityFrameworkCore;
using KsiazkaKucharska.Model;

namespace KsiazkaKucharska.ViewController.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Przepis> Przepisy { get; set; }
}
