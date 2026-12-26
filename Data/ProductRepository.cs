using DenGalnaTraslojden.Models;

namespace DenGalnaTraslojden.Data;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    // Konstruktor som tar emot databaskopplingen.
    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    // Hämtar alla produkter från databasen
    public List<Product> GetProducts()
    {
        return _context.Products.ToList();
    }

    // Hämtar produkter från en viss kategori
    public List<Product> GetProductsByCategory(string category)
    {
        return _context.Products.Where(p => p.Category == category).ToList();
    }
}
