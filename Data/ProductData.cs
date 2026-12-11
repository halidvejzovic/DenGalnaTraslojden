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
                Name = "Fågelholk",
                Description = "Handgjord i trä",
                Price = 299
            },

            new Product
            {
                Name = "Träkatt",
                Description = "Snidad träkatt",
                Price = 199
            },

            new Product
            {
                Name = "Trähäst",
                Description = "Lackerad trähäst",
                Price = 399
            }
        };
            
    }
}
