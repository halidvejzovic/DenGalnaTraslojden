using DenGalnaTraslojden.Models;

namespace DenGalnaTraslojden.Data;


public interface IProductRepository
{
    List<Product> GetProducts();
}