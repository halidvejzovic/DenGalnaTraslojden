using DenGalnaTraslojden.Models;

namespace DenGalnaTraslojden.Data;

public static class ProductData
{
    public static List<Product> GetProducts()
    {
        return new List<Product>()
        {
            new Product
            {
                Name = "Fågelhold",
                Description = "Handgjord i trä",
                Price = 299
            },

            new Product
            {
                Name = "Träkatt",
                Description = "Snidad träkatt",
                Price = 299
            }
        };
            
    }
}
