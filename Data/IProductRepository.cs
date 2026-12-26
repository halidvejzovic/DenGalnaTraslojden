using DenGalnaTraslojden.Models;

namespace DenGalnaTraslojden.Data;


public interface IProductRepository
{
    // Hämtar alla produkter från databasen
    List<Product> GetProducts();

    // Hämtar produkter från en viss kategori.
    List<Product> GetProductsByCategory(string category);
}