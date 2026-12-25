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
    }

}
