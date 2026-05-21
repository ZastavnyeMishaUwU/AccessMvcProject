using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AccessMvcProject.Filters;

public class ValidateUserFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var email = context.HttpContext.Session.GetString("UserEmail");

        if (string.IsNullOrWhiteSpace(email))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}