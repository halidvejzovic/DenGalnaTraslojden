using DenGalnaTraslojden.Models;

namespace DenGalnaTraslojden.Data;
// class som fyller databasen med produkter
public class DbInitializer
{
    // Metod som fyller databasen med produkter
    public static void Initialize(AppDbContext context)
    {
        if (context.Products.Any())
        {
            return;  
        }

        context.Products.AddRange(
            // Kategori: Träföremål
            new Product {
                Name = "Fågelholk",
                Description = "Handgjord i trä",
                Price = 299,
                Category = "Träföremål"
            },
            new Product {
                Name = "Trähund ",
                Description = "Snidad träkatt",
                Price = 199,
                Category = "Träföremål"
            },
            new Product {
                Name = "Trähäst",
                Description = "Lackerad trähäst",
                Price = 399,
                Category = "Träföremål"
            },
            new Product {
                Name = "Träskål",
                Description = "Handgjord i trä",
                Price = 149,
                Category = "Träföremål"
            },
            new Product {
                Name = "Träsked",
                Description = "Handgjord i trä",
                Price = 49,
                Category = "Träföremål"
            },

            // Kategori: Skulpturer
            new Product{
                Name = "Träbjörn",
                Description = "Handsnidad träskulptur",
                Price = 299,
                Category = "Skulpturer"
            },
            new Product
            {
                Name = "Träuggla",
                Description = "Handsnidad träskulptur",
                Price = 399,
                Category = "Skulpturer"
            },
            new Product
            {
                Name = "Träälg",
                Description = "Handsnidad träskulptur",
                Price = 599,
                Category = "Skulpturer"
            },
            new Product {
                Name = "Träfågel",
                Description = "Handsnidad träskulptur",
                Price = 349,
                Category = "Skulpturer"
            },
            new Product {
                Name = "Trädrake",
                Description = "Unik skulptur i trä",
                Price = 699,
                Category = "Skulpturer"
            },
            // Kategori: Smycken
            new Product {
                Name = "Trähalsband",
                Description = "Handgjort halsband i trä",
                Price = 149,
                Category = "Smycken"
            }

            
        );
    }

}
