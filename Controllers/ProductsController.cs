using Microsoft.AspNetCore.Mvc;
using DenGalnaTraslojden.Data;

namespace DenGalnaTraslojden.Controllers;

public class ProductsController : Controller
{
    private readonly IProductRepository _repository;

    public ProductsController(IProductRepository repository)
    {
        _repository = repository;
    }

    // Visar alla produkter
    public IActionResult Index()
    {
        var products = _repository.GetProducts();

        return View(products);
    }

    // Visar produkter från en viss kategori
    public IActionResult Category(string id)
    {
        var products = _repository.GetProductsByCategory(id);

        if (products.Count == 0)
        {
            return NotFound();
        }

        ViewBag.Category = id;

        return View("Index", products);
        
    }
}
