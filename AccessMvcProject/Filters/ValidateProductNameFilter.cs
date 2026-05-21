using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AccessMvcProject.Filters;

public class ValidateProductNameFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        string? productName = null;

        if (context.HttpContext.Request.HasFormContentType)
        {
            productName = context.HttpContext.Request.Form["ProductName"];
        }
        else
        {
            productName = context.HttpContext.Request.Query["productName"];
        }

        if (string.IsNullOrWhiteSpace(productName))
        {
            context.Result = new RedirectToActionResult(
                "Index",
                "Orders",
                new { error = "Потрібно ввести назву товару" }
            );
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}