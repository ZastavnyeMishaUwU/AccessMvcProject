using AccessMvcProject.Filters;
using Microsoft.AspNetCore.Mvc;

namespace AccessMvcProject.Controllers;

[ServiceFilter(typeof(ValidateUserFilter))]
public class CabinetController : Controller
{
    public IActionResult Index()
    {
        ViewBag.UserName = HttpContext.Session.GetString("UserName");

        return View();
    }
}