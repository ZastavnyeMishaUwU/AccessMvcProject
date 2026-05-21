using AccessMvcProject.Data;
using AccessMvcProject.Dtos;
using AccessMvcProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace AccessMvcProject.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginDto());
    }

    [HttpPost]
    public IActionResult Login(LoginDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var user = AppDb.Users.FirstOrDefault(u =>
            u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)
            && u.Password == dto.Password
        );

        if (user is null)
        {
            ViewBag.Error = "Невірний email або пароль";
            return View(dto);
        }

        HttpContext.Session.SetString("UserEmail", user.Email);
        HttpContext.Session.SetString("UserName", user.FirstName);

        return RedirectToAction("Index", "Cabinet");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterDto());
    }

    [HttpPost]
    public IActionResult Register(RegisterDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var exists = AppDb.Users.Any(u =>
            u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)
        );

        if (exists)
        {
            ViewBag.Error = "Користувач з таким email вже існує";
            return View(dto);
        }

        var user = new User
        {
            Id = AppDb.Users.Count + 1,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Password = dto.Password
        };

        AppDb.Users.Add(user);

        return RedirectToAction("Login");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();

        return RedirectToAction("Login");
    }
}