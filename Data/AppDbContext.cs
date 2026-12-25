using Microsoft.EntityFrameworkCore;
using DenGalnaTraslojden.Models;

namespace DenGalnaTraslojden.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        this.Database.EnsureCreated();
    }

    public DbSet<Product> Products { get; set; }

}
