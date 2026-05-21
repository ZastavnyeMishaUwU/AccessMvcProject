using AccessMvcProject.Data;
using AccessMvcProject.Dtos;
using AccessMvcProject.Filters;
using Microsoft.AspNetCore.Mvc;

namespace AccessMvcProject.Controllers;

[ServiceFilter(typeof(ValidateUserFilter))]
public class DetailsController : Controller
{
    [HttpGet]
    [ServiceFilter(typeof(ValidateProductNameFilter))]
    public IActionResult Index(string productName)
    {
        var product = AppDb.Products.FirstOrDefault(p =>
            p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase)
        );

        if (product is null)
        {
            ViewBag.Error = "Товар не знайдено";

            return View(null);
        }

        var dto = new ProductDetailsDto
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Quantity = product.Quantity
        };

        return View(dto);
    }
}