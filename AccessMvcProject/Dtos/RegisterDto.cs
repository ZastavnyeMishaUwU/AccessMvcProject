using System.ComponentModel.DataAnnotations;

namespace AccessMvcProject.Dtos;

public class RegisterDto
{
    [Required(ErrorMessage = "Ім'я обов'язкове")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Прізвище обов'язкове")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email обов'язковий")]
    [EmailAddress(ErrorMessage = "Невірний формат email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Пароль обов'язковий")]
    [MinLength(4, ErrorMessage = "Пароль має бути мінімум 4 символи")]
    public string Password { get; set; } = string.Empty;
}