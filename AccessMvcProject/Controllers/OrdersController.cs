using AccessMvcProject.Dtos;
using AccessMvcProject.Filters;
using Microsoft.AspNetCore.Mvc;

namespace AccessMvcProject.Controllers;

[ServiceFilter(typeof(ValidateUserFilter))]
public class OrdersController : Controller
{
    [HttpGet]
    public IActionResult Index(string? error = null)
    {
        ViewBag.Error = error;

        return View(new ProductSearchDto());
    }

    [HttpPost]
    [ServiceFilter(typeof(ValidateProductNameFilter))]
    public IActionResult Search(ProductSearchDto dto)
    {
        return RedirectToAction("Index", "Details", new
        {
            productName = dto.ProductName
        });
    }
}