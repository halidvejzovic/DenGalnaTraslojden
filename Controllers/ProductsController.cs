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

    public IActionResult Index()
    {
        var products = _repository.GetProducts();
        
        return View(products);
    }

}
