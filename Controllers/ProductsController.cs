using Microsoft.AspNetCore.Mvc;
using DenGalnaTraslojden.Data;

namespace DenGalnaTraslojden.Controllers;

public class ProductsController : Controller
{
    public IActionResult Index()
    {
        var products = ProductData.GetProducts();

        return View(products);
    }
}
